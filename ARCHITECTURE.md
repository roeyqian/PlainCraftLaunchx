# PCLX 项目架构

```mermaid
graph TD
    App[PCLX.App] --> Interface[PCLX.Interface]
    App --> Minecraft[PCLX.Minecraft]
    App --> Core[PCLX.Core]
    Interface --> Minecraft
    Interface --> Core
    Minecraft --> Core
```

## 职责与入口

| 项目 | 职责 | 主要入口 |
| --- | --- | --- |
| `PCLX.App` | 可执行程序入口、启动与单实例服务、RPC、遥测、服务组装和资源加载 | `Program.cs`、`ServiceComposition.cs`、`ApplicationResources.cs` |
| `PCLX.Interface` | WPF 窗口和页面、控件、动画、主题、视图模型、提示和进度展示、交互适配 | `FormMain.xaml`、`Resources/ApplicationResources.xaml`、`Modules/UI/LoaderPresentation.cs` |
| `PCLX.Minecraft` | 游戏与资源元数据、账号、Java、目录与实例、安装任务、启动参数、Natives、游戏进程、崩溃分析 | `Install/GameInstaller.cs`、`Launch/GameLaunchSession.cs`、`Profile/`、`Legacy/ModInstanceList.cs` |
| `PCLX.Core` | 配置、生命周期机制、日志、数据库与缓存、网络与下载、任务模型、公共工具和交互契约 | `App/IoC/`、`App/Configuration/`、`IO/`、`Interaction/` |

`PCLX.Core.Test` 包含跨层回归测试，并不参与产品的默认解决方案构建。

## 组装与资源

`Program.Main` 先注册 App 提供的资源，再组装服务，最后启动生命周期。Core 的服务目录只直接引用 Core 类型；App 显式注册其他层的服务，注册可重复调用并保持启动优先级。

`HostResources` 提供宿主元数据、许可证文本和图片根路径。游戏辅助资源通过宿主注册的流加载函数读取。基础库不再假定入口程序集就是资源所在程序集，测试也可使用同一资源注册入口。

WPF 页面、图标、字体、着色器和主题字典位于 Interface。跨程序集的资源 URI 显式使用 `PCLX.Interface;component`；语言字典仍由 Core 的本地化服务管理。已有配置键、存储格式和语言资源键保持兼容。

## 业务与展示的边界

- 下载器与加载器属于 Core；加载状态和进度是共享契约。任务栏、下载按钮与页面刷新由 Interface 订阅事件实现。
- 游戏目录、实例列表、Java 选择与下载、版本清单、依赖库和资源检查属于 Minecraft。
- 原版安装任务由 `GameInstaller` 构造；Interface 发起操作并展示加载器状态。
- `GameLaunchSession` 接收界面尺寸、DPI、内存配置和登录结果，负责 JVM 与游戏参数、Natives 解压和进程创建。界面层负责收集交互输入与更新启动视图。
- 提示和文件选择通过 Core 的契约连接到 Interface；Core 和 Minecraft 不引用 Interface 的窗口或控件类型。

## 兼容代码与继续拆分

本轮建立四个实际程序集并迁移主要基础模块和游戏能力。历史 `PCL` 命名空间继续用于部分既有 XAML 和兼容 API；新代码使用 `PCLX.*` 命名空间。

Interface 内仍有尚未继续拆开的历史混合模块，主要是 `ModComp` 的资源展示与操作、`ModLocalComp` 的扫描及页面回调、整合包和附加加载器的安装交互，以及 `ModLaunch` 的启动流程协调。这些文件并非全部已经成为纯展示代码。后续应按操作逐步提取到 Minecraft，以请求、结果、进度和事件连接页面，避免新增业务代码进入这些兼容模块，也不要通过反向项目引用完成迁移。

## 验证

```powershell
dotnet build PCLX.slnx -c Debug
dotnet build PCLX.slnx -c Release -p:Platform=x64
dotnet test PCLX.Core.Test/PCLX.Core.Test.csproj --filter "FullyQualifiedName~ArchitectureTest|FullyQualifiedName~LifecycleRegistrationTest"
```

架构测试验证产品程序集依赖方向、关键类型的归属以及字典、图标、游戏辅助文件和许可证资源的加载。完整测试集还包含依赖本机文件、网络和 SQLite 环境的测试。
