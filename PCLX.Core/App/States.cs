using System.Collections.Generic;
using PCLX.Core.App.Configuration;

namespace PCLX.Core.App;

/// <summary>
/// 全局状态类。
/// </summary>
// ReSharper disable InconsistentNaming
public static class States
{
    /// <summary>
    /// 唯一标识符。
    /// </summary>
    public static string Identifier { get => IdentifierConfig.GetValue(); set => IdentifierConfig.SetValue(value); }
    public static ConfigItem<string> IdentifierConfig { get => field ??= ConfigService.GetConfigItem<string>("Identify"); } = null!;

    /// <summary>
    /// 自定义变量。
    /// </summary>
    public static System.Collections.Generic.Dictionary<string, string> CustomVariables { get => CustomVariablesConfig.GetValue(); set => CustomVariablesConfig.SetValue(value); }
    public static ConfigItem<System.Collections.Generic.Dictionary<string, string>> CustomVariablesConfig { get => field ??= ConfigService.GetConfigItem<System.Collections.Generic.Dictionary<string, string>>("CustomVariables"); } = null!;

    /// <summary>
    /// 提示状态。
    /// </summary>
    public static readonly HintStatesGroup Hint = HintStatesGroup.SINGLE_INSTANCE;

    public sealed class HintStatesGroup : ConfigGroup
    {
        /// <summary>
        /// 过大下载线程警告。
        /// </summary>
        public bool LargeDownloadThread { get => LargeDownloadThreadConfig.GetValue(); set => LargeDownloadThreadConfig.SetValue(value); }
        public ConfigItem<bool> LargeDownloadThreadConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintDownloadThread"); } = null!;

        /// <summary>
        /// 渲染器选择提示。
        /// </summary>
        public bool Renderer { get => RendererConfig.GetValue(); set => RendererConfig.SetValue(value); }
        public ConfigItem<bool> RendererConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintRenderer"); } = null!;

        /// <summary>
        /// 使用调试级别 Log4j2 配置提示。
        /// </summary>
        public bool DebugLog4j2Config { get => DebugLog4j2ConfigConfig.GetValue(); set => DebugLog4j2ConfigConfig.SetValue(value); }
        public ConfigItem<bool> DebugLog4j2ConfigConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintDebugLog4j2Config"); } = null!;

        /// <summary>
        /// 单击 Minecraft 返回游戏版本选择提示。
        /// </summary>
        public bool InstallPageBack { get => InstallPageBackConfig.GetValue(); set => InstallPageBackConfig.SetValue(value); }
        public ConfigItem<bool> InstallPageBackConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintInstallBack"); } = null!;

        /// <summary>
        /// 隐藏实例提示。
        /// </summary>
        public bool HideGameInstance { get => HideGameInstanceConfig.GetValue(); set => HideGameInstanceConfig.SetValue(value); }
        public ConfigItem<bool> HideGameInstanceConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintHide"); } = null!;

        /// <summary>
        /// 手动安装版本提示。
        /// </summary>
        public bool ManualInstall { get => ManualInstallConfig.GetValue(); set => ManualInstallConfig.SetValue(value); }
        public ConfigItem<bool> ManualInstallConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintHandInstall"); } = null!;

        /// <summary>
        /// 清理垃圾提示。
        /// </summary>
        public int CleanJunkFile { get => CleanJunkFileConfig.GetValue(); set => CleanJunkFileConfig.SetValue(value); }
        public ConfigItem<int> CleanJunkFileConfig { get => field ??= ConfigService.GetConfigItem<int>("HintClearRubbish"); } = null!;

        /// <summary>
        /// Mod 更新提示。
        /// </summary>
        public bool UpdateMod { get => UpdateModConfig.GetValue(); set => UpdateModConfig.SetValue(value); }
        public ConfigItem<bool> UpdateModConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintUpdateMod"); } = null!;

        /// <summary>
        /// 执行自定义主页内含命令提示。
        /// </summary>
        public bool HomepageCommand { get => HomepageCommandConfig.GetValue(); set => HomepageCommandConfig.SetValue(value); }
        public ConfigItem<bool> HomepageCommandConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintCustomCommand"); } = null!;

        /// <summary>
        /// 非信任主页警告。
        /// </summary>
        public bool UntrustedHomepage { get => UntrustedHomepageConfig.GetValue(); set => UntrustedHomepageConfig.SetValue(value); }
        public ConfigItem<bool> UntrustedHomepageConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintCustomWarn"); } = null!;

        /// <summary>
        /// 全局设置中在实例独立设置中寻找更多高级启动选项的提示。
        /// </summary>
        public bool MoreInstanceSetup { get => MoreInstanceSetupConfig.GetValue(); set => MoreInstanceSetupConfig.SetValue(value); }
        public ConfigItem<bool> MoreInstanceSetupConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintMoreAdvancedSetup"); } = null!;

        /// <summary>
        /// 进入实例独立设置提示。
        /// </summary>
        public bool IndieSetup { get => IndieSetupConfig.GetValue(); set => IndieSetupConfig.SetValue(value); }
        public ConfigItem<bool> IndieSetupConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintIndieSetup"); } = null!;

        /// <summary>
        /// 选择档案以启动游戏提示。
        /// </summary>
        public bool LaunchWithProfile { get => LaunchWithProfileConfig.GetValue(); set => LaunchWithProfileConfig.SetValue(value); }
        public ConfigItem<bool> LaunchWithProfileConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintProfileSelect"); } = null!;

        /// <summary>
        /// 导出配置提示。
        /// </summary>
        public bool ExportConfig { get => ExportConfigConfig.GetValue(); set => ExportConfigConfig.SetValue(value); }
        public ConfigItem<bool> ExportConfigConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintExportConfig"); } = null!;

        /// <summary>
        /// 实时日志最大行数提示。
        /// </summary>
        public bool MaxGameLog { get => MaxGameLogConfig.GetValue(); set => MaxGameLogConfig.SetValue(value); }
        public ConfigItem<bool> MaxGameLogConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintMaxLog"); } = null!;

        /// <summary>
        /// 非 ASCII 路径警告。 
        /// </summary>
        public bool NonAsciiGamePath { get => NonAsciiGamePathConfig.GetValue(); set => NonAsciiGamePathConfig.SetValue(value); }
        public ConfigItem<bool> NonAsciiGamePathConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintDisableGamePathCheckTip"); } = null!;

        /// <summary>
        /// 启动时的社区版提示。
        /// </summary>
        public bool LauncherMessage { get => LauncherMessageConfig.GetValue(); set => LauncherMessageConfig.SetValue(value); }
        public ConfigItem<bool> LauncherMessageConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiLauncherHint"); } = null!;

        /// <summary>
        /// 投影管理首次使用提示。
        /// </summary>
        public bool SchematicFirstTime { get => SchematicFirstTimeConfig.GetValue(); set => SchematicFirstTimeConfig.SetValue(value); }
        public ConfigItem<bool> SchematicFirstTimeConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiSchematicFirstTimeHintShown"); } = null!;

        /// <summary>
        /// 已显示的公告。
        /// </summary>
        public string ShowedAnnouncements { get => ShowedAnnouncementsConfig.GetValue(); set => ShowedAnnouncementsConfig.SetValue(value); }
        public ConfigItem<string> ShowedAnnouncementsConfig { get => field ??= ConfigService.GetConfigItem<string>("SystemSystemAnnouncement"); } = null!;

        /// <summary>
        /// 数据包更新警告。
        /// </summary>
        public bool FunctionDatapackUpdate { get => FunctionDatapackUpdateConfig.GetValue(); set => FunctionDatapackUpdateConfig.SetValue(value); }
        public ConfigItem<bool> FunctionDatapackUpdateConfig { get => field ??= ConfigService.GetConfigItem<bool>("HintDatapackUpdate"); } = null!;

        public static readonly HintStatesGroup SINGLE_INSTANCE = new();
        private HintStatesGroup()
        {
            Scopes = [
                LargeDownloadThreadConfig,
                RendererConfig,
                DebugLog4j2ConfigConfig,
                InstallPageBackConfig,
                HideGameInstanceConfig,
                ManualInstallConfig,
                CleanJunkFileConfig,
                UpdateModConfig,
                HomepageCommandConfig,
                UntrustedHomepageConfig,
                MoreInstanceSetupConfig,
                IndieSetupConfig,
                LaunchWithProfileConfig,
                ExportConfigConfig,
                MaxGameLogConfig,
                NonAsciiGamePathConfig,
                LauncherMessageConfig,
                SchematicFirstTimeConfig,
                ShowedAnnouncementsConfig,
                FunctionDatapackUpdateConfig
            ];
        }
    }

    /// <summary>
    /// 游戏与启动相关状态。
    /// </summary>
    public static readonly GameStatesGroup Game = GameStatesGroup.SINGLE_INSTANCE;

    public sealed class GameStatesGroup : ConfigGroup
    {
        /// <summary>
        /// Java 列表版本。
        /// </summary>
        public int JavaListVersion { get => JavaListVersionConfig.GetValue(); set => JavaListVersionConfig.SetValue(value); }
        public ConfigItem<int> JavaListVersionConfig { get => field ??= ConfigService.GetConfigItem<int>("CacheJavaListVersion"); } = null!;

        /// <summary>
        /// MC 版本 Drops。
        /// </summary>
        public string Drops { get => DropsConfig.GetValue(); set => DropsConfig.SetValue(value); }
        public ConfigItem<string> DropsConfig { get => field ??= ConfigService.GetConfigItem<string>("CacheDrops"); } = null!;

        /// <summary>
        /// 当前实例。
        /// </summary>
        public string SelectedInstance { get => SelectedInstanceConfig.GetValue(); set => SelectedInstanceConfig.SetValue(value); }
        public ConfigItem<string> SelectedInstanceConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchInstanceSelect"); } = null!;

        /// <summary>
        /// 当前文件夹。
        /// </summary>
        public string SelectedFolder { get => SelectedFolderConfig.GetValue(); set => SelectedFolderConfig.SetValue(value); }
        public ConfigItem<string> SelectedFolderConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchFolderSelect"); } = null!;

        /// <summary>
        /// 所有文件夹。
        /// </summary>
        public string Folders { get => FoldersConfig.GetValue(); set => FoldersConfig.SetValue(value); }
        public ConfigItem<string> FoldersConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchFolders"); } = null!;

        /// <summary>
        /// 已知所有 Java 实例。
        /// </summary>
        public string JavaList { get => JavaListConfig.GetValue(); set => JavaListConfig.SetValue(value); }
        public ConfigItem<string> JavaListConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchArgumentJavaUser"); } = null!;

        /// <summary>
        /// 收藏的社区资源
        /// </summary>
        public string CompFavorites { get => CompFavoritesConfig.GetValue(); set => CompFavoritesConfig.SetValue(value); }
        public ConfigItem<string> CompFavoritesConfig { get => field ??= ConfigService.GetConfigItem<string>("CompFavorites"); } = null!;

        public static readonly GameStatesGroup SINGLE_INSTANCE = new();
        private GameStatesGroup()
        {
            Scopes = [
                JavaListVersionConfig,
                DropsConfig,
                SelectedInstanceConfig,
                SelectedFolderConfig,
                FoldersConfig,
                JavaListConfig,
                CompFavoritesConfig
            ];
        }
    }

    /// <summary>
    /// 用户界面状态。
    /// </summary>
    public static readonly UiStatesGroup UI = UiStatesGroup.SINGLE_INSTANCE;

    public sealed class UiStatesGroup : ConfigGroup
    {
        /// <summary>
        /// 当前自定义主页 URL。
        /// </summary>
        public string SavedHomepageUrl { get => SavedHomepageUrlConfig.GetValue(); set => SavedHomepageUrlConfig.SetValue(value); }
        public ConfigItem<string> SavedHomepageUrlConfig { get => field ??= ConfigService.GetConfigItem<string>("CacheSavedPageUrl"); } = null!;

        /// <summary>
        /// 当前自定义主页版本。
        /// </summary>
        public string SavedHomepageVersion { get => SavedHomepageVersionConfig.GetValue(); set => SavedHomepageVersionConfig.SetValue(value); }
        public ConfigItem<string> SavedHomepageVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("CacheSavedPageVersion"); } = null!;

        /// <summary>
        /// 窗口高度。
        /// </summary>
        public double WindowHeight { get => WindowHeightConfig.GetValue(); set => WindowHeightConfig.SetValue(value); }
        public ConfigItem<double> WindowHeightConfig { get => field ??= ConfigService.GetConfigItem<double>("WindowHeight"); } = null!;

        /// <summary>
        /// 窗口宽度。
        /// </summary>
        public double WindowWidth { get => WindowWidthConfig.GetValue(); set => WindowWidthConfig.SetValue(value); }
        public ConfigItem<double> WindowWidthConfig { get => field ??= ConfigService.GetConfigItem<double>("WindowWidth"); } = null!;

        public static readonly UiStatesGroup SINGLE_INSTANCE = new();
        private UiStatesGroup()
        {
            Scopes = [
                SavedHomepageUrlConfig,
                SavedHomepageVersionConfig,
                WindowHeightConfig,
                WindowWidthConfig
            ];
        }
    }

    /// <summary>
    /// 系统状态。
    /// </summary>
    public static readonly SystemStatesGroup System = SystemStatesGroup.SINGLE_INSTANCE;

    public sealed class SystemStatesGroup : ConfigGroup
    {
        /// <summary>
        /// 识别码。
        /// </summary>
        public string LaunchUuid { get => LaunchUuidConfig.GetValue(); set => LaunchUuidConfig.SetValue(value); }
        public ConfigItem<string> LaunchUuidConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchUuid"); } = null!;

        /// <summary>
        /// 上次导出配置路径。
        /// </summary>
        public string ExportConfigPath { get => ExportConfigPathConfig.GetValue(); set => ExportConfigPathConfig.SetValue(value); }
        public ConfigItem<string> ExportConfigPathConfig { get => field ??= ConfigService.GetConfigItem<string>("CacheExportConfig"); } = null!;

        /// <summary>
        /// 最终用户许可协议。
        /// </summary>
        public bool LauncherEula { get => LauncherEulaConfig.GetValue(); set => LauncherEulaConfig.SetValue(value); }
        public ConfigItem<bool> LauncherEulaConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemEula"); } = null!;

        /// <summary>
        /// 启动器打开次数。
        /// </summary>
        public int StartupCount { get => StartupCountConfig.GetValue(); set => StartupCountConfig.SetValue(value); }
        public ConfigItem<int> StartupCountConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemCount"); } = null!;

        /// <summary>
        /// 游戏启动次数。
        /// </summary>
        public int LaunchCount { get => LaunchCountConfig.GetValue(); set => LaunchCountConfig.SetValue(value); }
        public ConfigItem<int> LaunchCountConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemLaunchCount"); } = null!;

        /// <summary>
        /// 上个版本。
        /// </summary>
        public int LastVersion { get => LastVersionConfig.GetValue(); set => LastVersionConfig.SetValue(value); }
        public ConfigItem<int> LastVersionConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemLastVersionReg"); } = null!;

        /// <summary>
        /// 上个最高 Beta 版本。
        /// </summary>
        public int LastBetaVersion { get => LastBetaVersionConfig.GetValue(); set => LastBetaVersionConfig.SetValue(value); }
        public ConfigItem<int> LastBetaVersionConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemHighestBetaVersionReg"); } = null!;

        /// <summary>
        /// 上个最高 Alpha 版本。
        /// </summary>
        public int LastAlphaVersion { get => LastAlphaVersionConfig.GetValue(); set => LastAlphaVersionConfig.SetValue(value); }
        public ConfigItem<int> LastAlphaVersionConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemHighestAlphaVersionReg"); } = null!;

        /// <summary>
        /// 全局配置版本。
        /// </summary>
        public int SetupVersionGlobal { get => SetupVersionGlobalConfig.GetValue(); set => SetupVersionGlobalConfig.SetValue(value); }
        public ConfigItem<int> SetupVersionGlobalConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemSetupVersionReg"); } = null!;

        /// <summary>
        /// 本地配置版本。
        /// </summary>
        public int SetupVersionLocal { get => SetupVersionLocalConfig.GetValue(); set => SetupVersionLocalConfig.SetValue(value); }
        public ConfigItem<int> SetupVersionLocalConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemSetupVersionIni"); } = null!;

        /// <summary>
        /// 启动器公告。
        /// </summary>
        public int AnnounceSolution { get => AnnounceSolutionConfig.GetValue(); set => AnnounceSolutionConfig.SetValue(value); }
        public ConfigItem<int> AnnounceSolutionConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemSystemActivity"); } = null!;

        public static readonly SystemStatesGroup SINGLE_INSTANCE = new();
        private SystemStatesGroup()
        {
            Scopes = [
                LaunchUuidConfig,
                ExportConfigPathConfig,
                LauncherEulaConfig,
                StartupCountConfig,
                LaunchCountConfig,
                LastVersionConfig,
                LastBetaVersionConfig,
                LastAlphaVersionConfig,
                SetupVersionGlobalConfig,
                SetupVersionLocalConfig,
                AnnounceSolutionConfig
            ];
        }
    }

    /// <summary>
    /// 工具状态。
    /// </summary>
    public static readonly ToolStatesGroup Tool = ToolStatesGroup.SINGLE_INSTANCE;

    public sealed class ToolStatesGroup : ConfigGroup
    {
        /// <summary>
        /// 自定义下载目标目录。
        /// </summary>
        public string DownloadFolder { get => DownloadFolderConfig.GetValue(); set => DownloadFolderConfig.SetValue(value); }
        public ConfigItem<string> DownloadFolderConfig { get => field ??= ConfigService.GetConfigItem<string>("CacheDownloadFolder"); } = null!;

        /// <summary>
        /// 自定义下载 UA。
        /// </summary>
        public string DownloadUserAgent { get => DownloadUserAgentConfig.GetValue(); set => DownloadUserAgentConfig.SetValue(value); }
        public ConfigItem<string> DownloadUserAgentConfig { get => field ??= ConfigService.GetConfigItem<string>("ToolDownloadCustomUserAgent"); } = null!;

        /// <summary>
        /// 最新 MC 正式版
        /// </summary>
        public string LastRelease { get => LastReleaseConfig.GetValue(); set => LastReleaseConfig.SetValue(value); }
        public ConfigItem<string> LastReleaseConfig { get => field ??= ConfigService.GetConfigItem<string>("ToolUpdateReleaseLast"); } = null!;

        /// <summary>
        /// 最新 MC 快照版
        /// </summary>
        public string LastSnapshot { get => LastSnapshotConfig.GetValue(); set => LastSnapshotConfig.SetValue(value); }
        public ConfigItem<string> LastSnapshotConfig { get => field ??= ConfigService.GetConfigItem<string>("ToolUpdateSnapshotLast"); } = null!;

        public static readonly ToolStatesGroup SINGLE_INSTANCE = new();
        private ToolStatesGroup()
        {
            Scopes = [
                DownloadFolderConfig,
                DownloadUserAgentConfig,
                LastReleaseConfig,
                LastSnapshotConfig
            ];
        }
    }

    /// <summary>
    /// 实例独立状态
    /// </summary>
    public static readonly InstanceStatesGroup Instance = InstanceStatesGroup.SINGLE_INSTANCE;

    public sealed class InstanceStatesGroup : ConfigGroup
    {
        public ArgConfig<int> LaunchCount => ACCESSOR_LaunchCount;
        private readonly ArgConfig<int> ACCESSOR_LaunchCount;
        public ConfigItem<int> LaunchCountConfig { get => field ??= ConfigService.GetConfigItem<int>("VersionLaunchCount"); } = null!;

        public ArgConfig<bool> Starred => ACCESSOR_Starred;
        private readonly ArgConfig<bool> ACCESSOR_Starred;
        public ConfigItem<bool> StarredConfig { get => field ??= ConfigService.GetConfigItem<bool>("IsStar"); } = null!;

        public ArgConfig<int> CardType => ACCESSOR_CardType;
        private readonly ArgConfig<int> ACCESSOR_CardType;
        public ConfigItem<int> CardTypeConfig { get => field ??= ConfigService.GetConfigItem<int>("DisplayType"); } = null!;

        public ArgConfig<string> LogoPath => ACCESSOR_LogoPath;
        private readonly ArgConfig<string> ACCESSOR_LogoPath;
        public ConfigItem<string> LogoPathConfig { get => field ??= ConfigService.GetConfigItem<string>("Logo"); } = null!;

        public ArgConfig<bool> IsLogoCustom => ACCESSOR_IsLogoCustom;
        private readonly ArgConfig<bool> ACCESSOR_IsLogoCustom;
        public ConfigItem<bool> IsLogoCustomConfig { get => field ??= ConfigService.GetConfigItem<bool>("LogoCustom"); } = null!;

        public ArgConfig<string> CustomInfo => ACCESSOR_CustomInfo;
        private readonly ArgConfig<string> ACCESSOR_CustomInfo;
        public ConfigItem<string> CustomInfoConfig { get => field ??= ConfigService.GetConfigItem<string>("CustomInfo"); } = null!;

        public ArgConfig<string> Info => ACCESSOR_Info;
        private readonly ArgConfig<string> ACCESSOR_Info;
        public ConfigItem<string> InfoConfig { get => field ??= ConfigService.GetConfigItem<string>("Info"); } = null!;

        public ArgConfig<string> ReleaseTime => ACCESSOR_ReleaseTime;
        private readonly ArgConfig<string> ACCESSOR_ReleaseTime;
        public ConfigItem<string> ReleaseTimeConfig { get => field ??= ConfigService.GetConfigItem<string>("ReleaseTime"); } = null!;

        public ArgConfig<int> State => ACCESSOR_State;
        private readonly ArgConfig<int> ACCESSOR_State;
        public ConfigItem<int> StateConfig { get => field ??= ConfigService.GetConfigItem<int>("State"); } = null!;

        public ArgConfig<string> FabricVersion => ACCESSOR_FabricVersion;
        private readonly ArgConfig<string> ACCESSOR_FabricVersion;
        public ConfigItem<string> FabricVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionFabric"); } = null!;

        public ArgConfig<string> LegacyFabricVersion => ACCESSOR_LegacyFabricVersion;
        private readonly ArgConfig<string> ACCESSOR_LegacyFabricVersion;
        public ConfigItem<string> LegacyFabricVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionLegacyFabric"); } = null!;

        public ArgConfig<string> QuiltVersion => ACCESSOR_QuiltVersion;
        private readonly ArgConfig<string> ACCESSOR_QuiltVersion;
        public ConfigItem<string> QuiltVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionQuilt"); } = null!;

        public ArgConfig<string> LabyModVersion => ACCESSOR_LabyModVersion;
        private readonly ArgConfig<string> ACCESSOR_LabyModVersion;
        public ConfigItem<string> LabyModVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionLabyMod"); } = null!;

        public ArgConfig<string> OptiFineVersion => ACCESSOR_OptiFineVersion;
        private readonly ArgConfig<string> ACCESSOR_OptiFineVersion;
        public ConfigItem<string> OptiFineVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionOptiFine"); } = null!;

        public ArgConfig<bool> HasLiteLoader => ACCESSOR_HasLiteLoader;
        private readonly ArgConfig<bool> ACCESSOR_HasLiteLoader;
        public ConfigItem<bool> HasLiteLoaderConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionLiteLoader"); } = null!;

        public ArgConfig<string> ForgeVersion => ACCESSOR_ForgeVersion;
        private readonly ArgConfig<string> ACCESSOR_ForgeVersion;
        public ConfigItem<string> ForgeVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionForge"); } = null!;

        public ArgConfig<string> NeoForgeVersion => ACCESSOR_NeoForgeVersion;
        private readonly ArgConfig<string> ACCESSOR_NeoForgeVersion;
        public ConfigItem<string> NeoForgeVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionNeoForge"); } = null!;

        public ArgConfig<string> CleanroomVersion => ACCESSOR_CleanroomVersion;
        private readonly ArgConfig<string> ACCESSOR_CleanroomVersion;
        public ConfigItem<string> CleanroomVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionCleanroom"); } = null!;

        public ArgConfig<string> VanillaVersionName => ACCESSOR_VanillaVersionName;
        private readonly ArgConfig<string> ACCESSOR_VanillaVersionName;
        public ConfigItem<string> VanillaVersionNameConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionVanillaName"); } = null!;

        public ArgConfig<string> VanillaVersion => ACCESSOR_VanillaVersion;
        private readonly ArgConfig<string> ACCESSOR_VanillaVersion;
        public ConfigItem<string> VanillaVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionVanilla"); } = null!;

        public ArgConfig<string> ModpackVersion => ACCESSOR_ModpackVersion;
        private readonly ArgConfig<string> ACCESSOR_ModpackVersion;
        public ConfigItem<string> ModpackVersionConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionModpackVersion"); } = null!;

        public ArgConfig<string> ModpackSource => ACCESSOR_ModpackSource;
        private readonly ArgConfig<string> ACCESSOR_ModpackSource;
        public ConfigItem<string> ModpackSourceConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionModpackSource"); } = null!;

        public ArgConfig<string> ModpackId => ACCESSOR_ModpackId;
        private readonly ArgConfig<string> ACCESSOR_ModpackId;
        public ConfigItem<string> ModpackIdConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionModpackId"); } = null!;

        public static readonly InstanceStatesGroup SINGLE_INSTANCE = new();
        private InstanceStatesGroup()
        {
            Scopes = [
                LaunchCountConfig,
                StarredConfig,
                CardTypeConfig,
                LogoPathConfig,
                IsLogoCustomConfig,
                CustomInfoConfig,
                InfoConfig,
                ReleaseTimeConfig,
                StateConfig,
                FabricVersionConfig,
                LegacyFabricVersionConfig,
                QuiltVersionConfig,
                LabyModVersionConfig,
                OptiFineVersionConfig,
                HasLiteLoaderConfig,
                ForgeVersionConfig,
                NeoForgeVersionConfig,
                CleanroomVersionConfig,
                VanillaVersionNameConfig,
                VanillaVersionConfig,
                ModpackVersionConfig,
                ModpackSourceConfig,
                ModpackIdConfig
            ];
            ACCESSOR_LaunchCount = new((arg) => LaunchCountConfig.GetValue(arg), (arg, value) => LaunchCountConfig.SetValue(value, arg));
            ACCESSOR_Starred = new((arg) => StarredConfig.GetValue(arg), (arg, value) => StarredConfig.SetValue(value, arg));
            ACCESSOR_CardType = new((arg) => CardTypeConfig.GetValue(arg), (arg, value) => CardTypeConfig.SetValue(value, arg));
            ACCESSOR_LogoPath = new((arg) => LogoPathConfig.GetValue(arg), (arg, value) => LogoPathConfig.SetValue(value, arg));
            ACCESSOR_IsLogoCustom = new((arg) => IsLogoCustomConfig.GetValue(arg), (arg, value) => IsLogoCustomConfig.SetValue(value, arg));
            ACCESSOR_CustomInfo = new((arg) => CustomInfoConfig.GetValue(arg), (arg, value) => CustomInfoConfig.SetValue(value, arg));
            ACCESSOR_Info = new((arg) => InfoConfig.GetValue(arg), (arg, value) => InfoConfig.SetValue(value, arg));
            ACCESSOR_ReleaseTime = new((arg) => ReleaseTimeConfig.GetValue(arg), (arg, value) => ReleaseTimeConfig.SetValue(value, arg));
            ACCESSOR_State = new((arg) => StateConfig.GetValue(arg), (arg, value) => StateConfig.SetValue(value, arg));
            ACCESSOR_FabricVersion = new((arg) => FabricVersionConfig.GetValue(arg), (arg, value) => FabricVersionConfig.SetValue(value, arg));
            ACCESSOR_LegacyFabricVersion = new((arg) => LegacyFabricVersionConfig.GetValue(arg), (arg, value) => LegacyFabricVersionConfig.SetValue(value, arg));
            ACCESSOR_QuiltVersion = new((arg) => QuiltVersionConfig.GetValue(arg), (arg, value) => QuiltVersionConfig.SetValue(value, arg));
            ACCESSOR_LabyModVersion = new((arg) => LabyModVersionConfig.GetValue(arg), (arg, value) => LabyModVersionConfig.SetValue(value, arg));
            ACCESSOR_OptiFineVersion = new((arg) => OptiFineVersionConfig.GetValue(arg), (arg, value) => OptiFineVersionConfig.SetValue(value, arg));
            ACCESSOR_HasLiteLoader = new((arg) => HasLiteLoaderConfig.GetValue(arg), (arg, value) => HasLiteLoaderConfig.SetValue(value, arg));
            ACCESSOR_ForgeVersion = new((arg) => ForgeVersionConfig.GetValue(arg), (arg, value) => ForgeVersionConfig.SetValue(value, arg));
            ACCESSOR_NeoForgeVersion = new((arg) => NeoForgeVersionConfig.GetValue(arg), (arg, value) => NeoForgeVersionConfig.SetValue(value, arg));
            ACCESSOR_CleanroomVersion = new((arg) => CleanroomVersionConfig.GetValue(arg), (arg, value) => CleanroomVersionConfig.SetValue(value, arg));
            ACCESSOR_VanillaVersionName = new((arg) => VanillaVersionNameConfig.GetValue(arg), (arg, value) => VanillaVersionNameConfig.SetValue(value, arg));
            ACCESSOR_VanillaVersion = new((arg) => VanillaVersionConfig.GetValue(arg), (arg, value) => VanillaVersionConfig.SetValue(value, arg));
            ACCESSOR_ModpackVersion = new((arg) => ModpackVersionConfig.GetValue(arg), (arg, value) => ModpackVersionConfig.SetValue(value, arg));
            ACCESSOR_ModpackSource = new((arg) => ModpackSourceConfig.GetValue(arg), (arg, value) => ModpackSourceConfig.SetValue(value, arg));
            ACCESSOR_ModpackId = new((arg) => ModpackIdConfig.GetValue(arg), (arg, value) => ModpackIdConfig.SetValue(value, arg));
        }
    }
}
