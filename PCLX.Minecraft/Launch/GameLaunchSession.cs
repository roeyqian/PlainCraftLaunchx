using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Windows;
using PCLX.Core.App;
using PCLX.Core.App.Localization;
using PCLX.Core.Interaction;
using PCLX.Core.Utils;
using PCLX.Core.Utils.OS;
using PCL.Network;
using PCL.Network.Loaders;
using PCLX.Minecraft.Launch.Utils;
using System.Globalization;
using ModBase = PCLX.Core.Utils.CompatibilityRuntime;
using PCL;
namespace PCLX.Minecraft.Launch;

/// <summary>A launch operation with presentation inputs captured before business processing.</summary>
public sealed class GameLaunchSession
{
    public required JavaEntry Java { get; init; }
    public required GameLaunchIdentity Identity { get; init; }
    public string AuthBaseUrl { get; init; } = "";
    public List<string> ExtraArgs { get; init; } = [];
    public string? WorldName { get; init; }
    public string? ServerIp { get; init; }
    public double Dpi { get; init; } = 96;
    public Size LauncherSize { get; init; } = new(854, 480);
    public double MaxRamGb { get; init; }
    public double LegacyMaxRamGb { get; init; }
    public double? InitialRamGb { get; init; }
    public double? LegacyInitialRamGb { get; init; }
    public string Arguments { get; private set; } = "";
    public Process? Process { get; private set; }
    private static void McLaunchLog(string text) => GameLaunchLog.Write(text);
    private void SecretLaunchJvmArgs(ref List<string> dataList)
    {
        var dataJvmCustom = Config.Instance.JvmArgs[ModInstanceList.McMcInstanceSelected?.PathInstance];
        dataList.Insert(0,
            string.IsNullOrEmpty(dataJvmCustom)
                ? Config.Launch.JvmArgs
                : dataJvmCustom); // 可变 JVM 参数
        switch (Config.Launch.PreferredIpStack)
        {
            case JvmPreferredIpStack.PreferV4:
            {
                dataList.Add("-Djava.net.preferIPv4Stack=true");
                dataList.Add("-Djava.net.preferIPv4Addresses=true");
                break;
            }
            case JvmPreferredIpStack.PreferV6:
            {
                dataList.Add("-Djava.net.preferIPv6Stack=true");
                dataList.Add("-Djava.net.preferIPv6Addresses=true");
                break;
            }
        }

        double availableGb = KernelInterop.GetAvailablePhysicalMemoryBytes() / 1073741824.0;
        McLaunchLog($"当前剩余内存：{availableGb.ToString("N1", CultureInfo.InvariantCulture)}G");
        double totalRamMb = MaxRamGb * 1024d;
        var maxHeapArg = Math.Floor(totalRamMb).ToString(CultureInfo.InvariantCulture);
        dataList.Add("-Xmn" + Math.Floor(totalRamMb * 0.15).ToString(CultureInfo.InvariantCulture) + "m");
        dataList.Add("-Xmx" + maxHeapArg + "m");
        // 若 dataList 中已存在 -Xms（例如用户自定义参数已设）则跳过，避免重复/冲突。
        if (!dataList.Any(d => d.Contains("-Xms", StringComparison.OrdinalIgnoreCase)))
        {
            if (Config.Launch.LockMemory)
            {
                // #3282: 固定堆大小时追加 -Xms 使其等于 -Xmx（复用同一数值以保持一致），隐式禁用内存归还降低延迟抖动、利于 ZGC。
                dataList.Add("-Xms" + maxHeapArg + "m");
            }
            else
            {
                // #3511: 支持自定义初始堆大小（-Xms），可低于最大堆。
                var initialRam = InitialRamGb;
                if (initialRam.HasValue)
                    dataList.Add("-Xms" + Math.Floor(initialRam.Value * 1024d).ToString(CultureInfo.InvariantCulture) + "m");
            }
        }
        if (!dataList.Any(d => d.Contains("-Dlog4j2.formatMsgNoLookups=true")))
            dataList.Add("-Dlog4j2.formatMsgNoLookups=true");
    }

    private string McLaunchArgumentsJvmOld(McInstance instance)
    {
        // 存储以空格为间隔的启动参数列表
        var dataList = new List<string>();

        // 输出固定参数
        dataList.Add("-XX:HeapDumpPath=MojangTricksIntelDriversForPerformance_javaw.exe_minecraft.exe.heapdump");
        var argumentJvm = Config.Instance.JvmArgs[ModInstanceList.McMcInstanceSelected?.PathInstance];
        if (string.IsNullOrEmpty(argumentJvm))
            argumentJvm = Config.Launch.JvmArgs;
        if (!argumentJvm.Contains("-Dlog4j2.formatMsgNoLookups=true"))
            argumentJvm += " -Dlog4j2.formatMsgNoLookups=true";
        argumentJvm = argumentJvm.Replace(" -XX:MaxDirectMemorySize=256M", ""); // #3511 的清理
        dataList.Insert(0, argumentJvm); // 可变 JVM 参数
        dataList.Add("-Xmn" +
                     Math.Floor(LegacyMaxRamGb * 1024d * 0.15d) + "m");
        var maxHeapArg = Math.Floor(LegacyMaxRamGb * 1024d);
        dataList.Add("-Xmx" + maxHeapArg + "m");
        // 若 dataList 中已存在 -Xms（例如用户自定义参数已设）则跳过，避免重复/冲突。
        if (!dataList.Any(d => d.Contains("-Xms", StringComparison.OrdinalIgnoreCase)))
        {
            if (Config.Launch.LockMemory)
            {
                // #3282: 固定堆大小时追加 -Xms 使其等于 -Xmx（复用同一数值以保持一致），隐式禁用内存归还降低延迟抖动、利于 ZGC。
                dataList.Add("-Xms" + maxHeapArg + "m");
            }
            else
            {
                // #3511: 支持自定义初始堆大小（-Xms），可低于最大堆。
                var initialRam = LegacyInitialRamGb;
                if (initialRam.HasValue)
                    dataList.Add("-Xms" + Math.Floor(initialRam.Value * 1024d).ToString(CultureInfo.InvariantCulture) + "m");
            }
        }
        dataList.Add("\"-Djava.library.path=" + GetNativesFolder() + "\"");
        dataList.Add("-cp ${classpath}"); // 把支持库添加进启动参数表

        // Authlib-Injector
        if (Identity.Type == "Auth")
        {
            if (Java.Installation.MajorVersion >= 6)
                dataList.Add("-Djavax.net.ssl.trustStoreType=WINDOWS-ROOT"); // 信任系统根证书（Meloong-Git/#5252）
            var server = AuthBaseUrl.Replace("/authserver", "");
            try
            {
                var response = Requester.FetchString(server);
                dataList.Insert(0,
                    "-javaagent:\"" + Path.Combine(ModBase.pathPure, "authlib-injector.jar") + "\"=" + server +
                    " -Dauthlibinjector.side=client" + " -Dauthlibinjector.yggdrasil.prefetched=" +
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(response)));
            }
            catch (WebException ex)
            {
                throw new Exception(
                    Lang.Text("Minecraft.Launch.Error.CannotConnectAuthServerWithDetail", server ?? null) + ex.InnerException, ex);
            }
            catch (Exception ex)
            {
                throw new Exception(Lang.Text("Minecraft.Launch.Error.CannotConnectAuthServer", server ?? null), ex);
            }
        }

        if (Config.Instance.UseDebugLof4j2Config[instance.PathIndie])
        {
            if (ModInstanceList.McMcInstanceSelected.releaseTime.Year >= 2017)
                dataList.Insert(0, "-Dlog4j.configurationFile=\"" + LaunchEnvUtils.ExtractDebugLog4j2Config() + "\"");
            else
                dataList.Insert(0,
                    "-Dlog4j.configurationFile=\"" + LaunchEnvUtils.ExtractLegacyDebugLog4j2Config() + "\"");
        }

        // 渲染器
        var renderer = 0;
        var instanceRenderer = Config.Instance.Renderer[ModInstanceList.McMcInstanceSelected?.PathInstance];
        if (instanceRenderer != 0)
            renderer = instanceRenderer - 1;
        else
            renderer = Config.Launch.Renderer;
        var mesaLoaderWindowsTargetFile =
            Path.Combine(ModBase.pathPure, "mesa-loader-windows", GameLaunchLog.MesaLoaderWindowsVersion, "Loader.jar");

        if (renderer != 0)
            dataList.Insert(0,
                "-javaagent:\"" + mesaLoaderWindowsTargetFile + "\"=" +
                (renderer == 1 ? "llvmpipe" : renderer == 2 ? "d3d12" : "zink"));

        // 设置代理
        if (Config.Instance.UseProxy[instance.PathIndie] && Config.Network.HttpProxy.Type.Equals(2) &&
            !string.IsNullOrWhiteSpace(Config.Network.HttpProxy.CustomAddress))
            try
            {
                var proxyAddress = new Uri(Config.Network.HttpProxy.CustomAddress);
                dataList.Add(
                    $"-D{(proxyAddress.Scheme.StartsWithF("https:") ? "https" : "http")}.proxyHost={proxyAddress.AbsoluteUri}");
                dataList.Add(
                    $"-D{(proxyAddress.Scheme.StartsWithF("https:") ? "https" : "http")}.proxyPort={proxyAddress.Port}");
            }
            catch (Exception ex)
            {
                ModBase.Log(
                    ex,
                    Lang.Text("Minecraft.Launch.Error.Proxy"),
                    ModBase.LogLevel.Hint,
                    userSummary: Lang.Text("Minecraft.Launch.Error.Proxy"));
            }

        // 添加 LegacyFix 相关参数
        if (McLaunchNeedsLegacyFix(instance))
        {
            var legacyFixPath = Path.Combine(ModBase.pathPure, "legacyfix.jar");
            dataList.Add("-javaagent:\"" + legacyFixPath + "\"");

            // Beta 1.6 以前版本需要添加的参数
            if (instance.releaseTime < new DateTime(2011, 5, 25))
            {
                dataList.Add("-Djava.util.Arrays.useLegacyMergeSort=true");
            }
        }

        // 添加 Java Wrapper 作为主 Jar
        if (ModBase.IsUtf8CodePage() && !Config.Launch.DisableJlw &&
            !Config.Instance.DisableJlw[ModInstanceList.McMcInstanceSelected?.PathInstance])
        {
            if (Java.Installation.MajorVersion >= 9)
                dataList.Add("--add-exports cpw.mods.bootstraplauncher/cpw.mods.bootstraplauncher=ALL-UNNAMED");
            dataList.Add("-Doolloo.jlw.tmpdir=\"" + ModBase.pathPure.TrimEnd('\\') + "\"");
            dataList.Add("-jar \"" + GameHelperAssets.ExtractJavaWrapper() + "\"");
        }

        // 添加 MainClass
        if (instance.JsonObject["mainClass"] is null) throw new Exception(Lang.Text("Minecraft.Launch.Error.MissingMainClass"));

        dataList.Add((string)instance.JsonObject["mainClass"]);

        return dataList.Join(" ");
    }

    private string McLaunchArgumentsJvmNew(McInstance instance)
    {
        var dataList = new List<string>();

        // 获取 Json 中的 DataList
        var currentInstance = instance;
        while (true)
        {
            if (currentInstance.JsonObject["arguments"] is not null &&
                currentInstance.JsonObject["arguments"]["jvm"] is not null)
                foreach (var subJson in currentInstance.JsonObject["arguments"]["jvm"].AsArray())
                    if (subJson.GetValueKind() == JsonValueKind.String)
                    {
                        // 字符串类型
                        dataList.Add(subJson.ToString());
                    }
                    // 非字符串类型
                    else if (ModLibrary.McJsonRuleCheck(subJson["rules"]))
                    {
                        // 满足准则
                        if (subJson["value"].GetValueKind() == JsonValueKind.String)
                            dataList.Add(subJson["value"].ToString());
                        else
                            foreach (var value in subJson["value"].AsArray())
                                dataList.Add(value.ToString());
                    }

            if (string.IsNullOrEmpty(currentInstance.InheritInstanceName))
                break;

            currentInstance = new McInstance(currentInstance.InheritInstanceName);
        }

        // 内存、Log4j 防御参数等
        SecretLaunchJvmArgs(ref dataList);

        // Authlib-Injector
        if (Identity.Type == "Auth")
        {
            if (Java.Installation.MajorVersion >= 6)
                dataList.Add("-Djavax.net.ssl.trustStoreType=WINDOWS-ROOT"); // 信任系统根证书（Meloong-Git/#5252）
            var server = AuthBaseUrl.Replace("/authserver", "");
            try
            {
                var response = ModNet.NetGetCodeByRequestRetry(server, Encoding.UTF8)?.ToString();
                dataList.Insert(0,
                    "-javaagent:\"" + Path.Combine(ModBase.pathPure, "authlib-injector.jar") + "\"=" + server +
                    " -Dauthlibinjector.side=client" + " -Dauthlibinjector.yggdrasil.prefetched=" +
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(response)));
            }
            catch (Exception ex)
            {
                throw new Exception(Lang.Text("Minecraft.Launch.Error.CannotConnectAuthServer", server ?? null), ex);
            }
        }
        
        // LWJGL Unsafe Agent
        if (McLaunchUsesLwjglUnsafeAgent(ModInstanceList.McMcInstanceSelected))
        {
            ModBase.Log($"获取到的 LWJGL 版本：{McLaunchGetLwjglVersion(ModInstanceList.McMcInstanceSelected)}");
            dataList.Insert(0, $"-javaagent:\"{ModBase.pathPure}lwjgl-unsafe-agent.jar\"");
        }

        if (Config.Instance.UseDebugLof4j2Config[instance.PathIndie])
        {
            if (ModInstanceList.McMcInstanceSelected.releaseTime.Year >= 2017)
                dataList.Insert(0, "-Dlog4j.configurationFile=\"" + LaunchEnvUtils.ExtractDebugLog4j2Config() + "\"");
            else
                dataList.Insert(0,
                    "-Dlog4j.configurationFile=\"" + LaunchEnvUtils.ExtractLegacyDebugLog4j2Config() + "\"");
        }

        // 渲染器
        var renderer = 0;
        var instanceRenderer = Config.Instance.Renderer[ModInstanceList.McMcInstanceSelected?.PathInstance];
        if (instanceRenderer != 0)
            renderer = instanceRenderer - 1;
        else
            renderer = Config.Launch.Renderer;
        var mesaLoaderWindowsTargetFile =
            Path.Combine(ModBase.pathPure, "mesa-loader-windows", GameLaunchLog.MesaLoaderWindowsVersion, "Loader.jar");

        if (renderer != 0)
            dataList.Insert(0,
                "-javaagent:\"" + mesaLoaderWindowsTargetFile + "\"=" +
                (renderer == 1 ? "llvmpipe" : renderer == 2 ? "d3d12" : "zink"));

        // 设置代理
        if (Config.Instance.UseProxy[instance.PathIndie] && Config.Network.HttpProxy.Type.Equals(2) &&
            !string.IsNullOrWhiteSpace(Config.Network.HttpProxy.CustomAddress))
            try
            {
                var proxyAddress = new Uri(Config.Network.HttpProxy.CustomAddress);
                dataList.Add(
                    $"-D{(proxyAddress.Scheme.StartsWithF("https:") ? "https" : "http")}.proxyHost={proxyAddress.AbsoluteUri}");
                dataList.Add(
                    $"-D{(proxyAddress.Scheme.StartsWithF("https:") ? "https" : "http")}.proxyPort={proxyAddress.Port}");
            }
            catch (Exception ex)
            {
                ModBase.Log(
                    ex,
                    Lang.Text("Minecraft.Launch.Error.Proxy"),
                    ModBase.LogLevel.Hint,
                    userSummary: Lang.Text("Minecraft.Launch.Error.Proxy"));
            }

        // 添加 Java Wrapper 作为主 Jar
        if (ModBase.IsUtf8CodePage() && !Config.Launch.DisableJlw &&
            !Config.Instance.DisableJlw[ModInstanceList.McMcInstanceSelected?.PathInstance])
        {
            if (Java.Installation.MajorVersion >= 9)
                dataList.Add("--add-exports cpw.mods.bootstraplauncher/cpw.mods.bootstraplauncher=ALL-UNNAMED");
            dataList.Add("-Doolloo.jlw.tmpdir=\"" + ModBase.pathPure.TrimEnd('\\') + "\"");
            dataList.Add("-jar \"" + GameHelperAssets.ExtractJavaWrapper() + "\"");
        }


        // 将 "-XXX" 与后面 "XXX" 合并到一起
        // 如果不合并，会导致 Forge 1.17 启动无效，它有两个 --add-exports，进一步导致其中一个在后面被去重
        var deDuplicateDataList = new List<string>();
        for (int i = 0, loopTo = dataList.Count - 1; i <= loopTo; i++)
        {
            var currentEntry = dataList[i];
            if (dataList[i].StartsWithF("-"))
                while (i < dataList.Count - 1)
                {
                    if (dataList[i + 1].StartsWithF("-")) break;

                    i += 1;
                    currentEntry += " " + dataList[i];
                }

            deDuplicateDataList.Add(currentEntry.Trim().Replace("McEmu= ", "McEmu="));
        }

        // #3511 的清理
        deDuplicateDataList.Remove("-XX:MaxDirectMemorySize=256M");

        // 去重
        var result = deDuplicateDataList.Distinct().ToList().Join(" ");

        // 添加 MainClass
        if (instance.JsonObject["mainClass"] is null) throw new Exception(Lang.Text("Minecraft.Launch.Error.MissingMainClass"));

        result += " " + instance.JsonObject["mainClass"];

        return result;
    }

    private string McLaunchArgumentsGameOld(McInstance version)
    {
        var dataList = new List<string>();

        // 本地化 Minecraft 启动信息
        var basicString = version.JsonObject["minecraftArguments"].ToString();
        if (!basicString.Contains("--height") && 
            version.releaseTime >= new DateTime(2013, 6, 17)) // 2013-06-17 => 13w25a
            basicString += " --height ${resolution_height} --width ${resolution_width}";
        dataList.Add(basicString);

        var result = dataList.Join(" ");

        // 特别改变 OptiFineTweaker
        if ((version.Info.HasForge || version.Info.HasLiteLoader) && version.Info.HasOptiFine)
        {
            // 把 OptiFineForgeTweaker 放在最后，不然会导致崩溃！
            if (result.Contains("--tweakClass optifine.OptiFineForgeTweaker"))
            {
                ModBase.Log("[Launch] 发现正确的 OptiFineForge TweakClass，目前参数：" + result);
                result = result.Replace(" --tweakClass optifine.OptiFineForgeTweaker", "")
                             .Replace("--tweakClass optifine.OptiFineForgeTweaker ", "") +
                         " --tweakClass optifine.OptiFineForgeTweaker";
            }

            if (result.Contains("--tweakClass optifine.OptiFineTweaker"))
            {
                ModBase.Log("[Launch] 发现错误的 OptiFineForge TweakClass，目前参数：" + result);
                result = result.Replace(" --tweakClass optifine.OptiFineTweaker", "")
                             .Replace("--tweakClass optifine.OptiFineTweaker ", "") +
                         " --tweakClass optifine.OptiFineForgeTweaker";
                try
                {
                    ModBase.WriteFile(Path.Combine(version.PathInstance, version.Name + ".json"),
                        ModBase.ReadFile(Path.Combine(version.PathInstance, version.Name + ".json"))
                            .Replace("optifine.OptiFineTweaker", "optifine.OptiFineForgeTweaker"));
                }
                catch (Exception ex)
                {
                    ModBase.Log(ex, "替换 OptiFineForge TweakClass 失败");
                }
            }
        }

        return result;
    }

    private string McLaunchArgumentsGameNew(McInstance instance)
    {
        string ArgumentssGameNewRet = default;
        var dataList = new List<string>();

        // 获取 Json 中的 DataList
        var currentInstance = instance;
        while (true)
        {
            if (currentInstance.JsonObject["arguments"] is not null &&
                currentInstance.JsonObject["arguments"]["game"] is not null)
                foreach (var subJson in currentInstance.JsonObject["arguments"]["game"].AsArray())
                    if (subJson.GetValueKind() == JsonValueKind.String)
                    {
                        // 字符串类型
                        dataList.Add(subJson.ToString());
                    }
                    // 非字符串类型
                    else if (ModLibrary.McJsonRuleCheck(subJson["rules"]))
                    {
                        // 满足准则
                        if (subJson["value"].GetValueKind() == JsonValueKind.String)
                            dataList.Add(subJson["value"].ToString());
                        else
                            foreach (var value in subJson["value"].AsArray())
                                dataList.Add(value.ToString());
                    }

            if (string.IsNullOrEmpty(currentInstance.InheritInstanceName))
                break;

            currentInstance = new McInstance(currentInstance.InheritInstanceName);
        }

        // 将 "-XXX" 与后面 "XXX" 合并到一起
        // 如果不进行合并 Impact 会启动无效，它有两个 --tweakclass
        var deDuplicateDataList = new List<string>();
        for (int i = 0, loopTo = dataList.Count - 1; i <= loopTo; i++)
        {
            var currentEntry = dataList[i];
            if (dataList[i].StartsWithF("-"))
                while (i < dataList.Count - 1)
                {
                    if (dataList[i + 1].StartsWithF("-")) break;

                    i += 1;
                    currentEntry += " " + dataList[i];
                }

            deDuplicateDataList.Add(currentEntry);
        }

        // 去重
        ArgumentssGameNewRet = deDuplicateDataList.Distinct().ToList().Join(" ");

        // 特别改变 OptiFineTweaker
        if ((instance.Info.HasForge || instance.Info.HasLiteLoader) && instance.Info.HasOptiFine)
        {
            // 把 OptiFineForgeTweaker 放在最后，不然会导致崩溃！
            if (ArgumentssGameNewRet.Contains("--tweakClass optifine.OptiFineForgeTweaker"))
            {
                ModBase.Log("[Launch] 发现正确的 OptiFineForge TweakClass，目前参数：" + ArgumentssGameNewRet);
                ArgumentssGameNewRet =
                    ArgumentssGameNewRet.Replace(" --tweakClass optifine.OptiFineForgeTweaker", "")
                        .Replace("--tweakClass optifine.OptiFineForgeTweaker ", "") +
                    " --tweakClass optifine.OptiFineForgeTweaker";
            }

            if (ArgumentssGameNewRet.Contains("--tweakClass optifine.OptiFineTweaker"))
            {
                ModBase.Log("[Launch] 发现错误的 OptiFineForge TweakClass，目前参数：" + ArgumentssGameNewRet);
                ArgumentssGameNewRet =
                    ArgumentssGameNewRet.Replace(" --tweakClass optifine.OptiFineTweaker", "")
                        .Replace("--tweakClass optifine.OptiFineTweaker ", "") +
                    " --tweakClass optifine.OptiFineForgeTweaker";
                try
                {
                    ModBase.WriteFile(Path.Combine(instance.PathInstance, instance.Name + ".json"),
                        ModBase.ReadFile(Path.Combine(instance.PathInstance, instance.Name + ".json"))
                            .Replace("optifine.OptiFineTweaker", "optifine.OptiFineForgeTweaker"));
                }
                catch (Exception ex)
                {
                    ModBase.Log(ex, "替换 OptiFineForge TweakClass 失败");
                }
            }
        }

        return ArgumentssGameNewRet;
    }

    private Dictionary<string, string> McLaunchArgumentsReplace(McInstance instance,
        ref ModLoader.LoaderTask<string, List<ModLibrary.McLibToken>> loader)
    {
        var gameArguments = new Dictionary<string, string>();

        // 基础参数
        gameArguments.Add("${classpath_separator}", ";");
        gameArguments.Add("${natives_directory}", ModBase.ShortenPath(GetNativesFolder()));
        gameArguments.Add("${library_directory}", ModBase.ShortenPath(ModFolder.mcFolderSelected + "libraries"));
        gameArguments.Add("${libraries_directory}", ModBase.ShortenPath(ModFolder.mcFolderSelected + "libraries"));
        gameArguments.Add("${launcher_name}", "PCL");
        gameArguments.Add("${launcher_version}", Basics.VersionCode.ToString());
        gameArguments.Add("${version_name}", instance.Name);
        var argumentInfo = Config.Instance.TypeInfo[ModInstanceList.McMcInstanceSelected?.PathInstance];
        gameArguments.Add("${version_type}",
            string.IsNullOrEmpty(argumentInfo)
                ? Config.Launch.TypeInfo
                : argumentInfo);
        gameArguments.Add("${game_directory}",
            ModBase.ShortenPath(ModInstanceList.McMcInstanceSelected.PathIndie[..^1]));
        gameArguments.Add("${assets_root}", ModBase.ShortenPath(ModFolder.mcFolderSelected + "assets"));
        gameArguments.Add("${user_properties}", "{}");
        gameArguments.Add("${auth_player_name}", Identity.Name);
        gameArguments.Add("${auth_uuid}", Identity.Uuid);
        gameArguments.Add("${auth_access_token}", Identity.AccessToken);
        gameArguments.Add("${access_token}", Identity.AccessToken);
        gameArguments.Add("${auth_session}", Identity.AccessToken);
        gameArguments.Add("${user_type}", "msa"); // #1221

        // 窗口尺寸参数
        Size gameSize;
        switch (Config.Launch.GameWindowMode)
        {
            case GameWindowSizeMode.Launcher: // 与启动器尺寸一致
            {
                gameSize = LauncherSize;
                gameSize.Height -= 29.5d * Dpi / 96d;
                break;
            }
            case GameWindowSizeMode.Custom: // 自定义
            {
                gameSize = new Size(Math.Max(100, (double)Config.Launch.GameWindowWidth),
                    Math.Max(100, (double)Config.Launch.GameWindowHeight));
                break;
            }

            default:
            {
                gameSize = new Size(854d, 480d);
                break;
            }
        }

        if (ModInstanceList.McMcInstanceSelected.Info.Drop <= 120 && Java.Installation.MajorVersion <= 8 &&
            Java.Installation.Version.Revision >= 200 &&
            Java.Installation.Version.Revision <= 321 &&
            !ModInstanceList.McMcInstanceSelected.Info.HasOptiFine && !ModInstanceList.McMcInstanceSelected.Info.HasForge)
        {
            // 修复 #3463：1.12.2-，JRE 8u200~321 下窗口大小为设置大小的 DPI% 倍
            McLaunchLog($"已应用窗口大小过大修复（{Java.Installation.Version.Revision}）");
            gameSize.Width /= Dpi / 96d;
            gameSize.Height /= Dpi / 96d;
        }

        gameArguments.Add("${resolution_width}", Math.Round(gameSize.Width).ToString(CultureInfo.InvariantCulture));
        gameArguments.Add("${resolution_height}", Math.Round(gameSize.Height).ToString(CultureInfo.InvariantCulture));

        // Assets 相关参数
        gameArguments.Add("${game_assets}",
            ModBase.ShortenPath(ModFolder.mcFolderSelected +
                                @"assets\virtual\legacy")); // 1.5.2 的 pre-1.6 资源索引应与 legacy 合并
        gameArguments.Add("${assets_index_name}", ModAssets.McAssetsGetIndexName(instance));

        // 支持库参数
        var libList = ModLibrary.McLibListGet(instance, true);
        loader.output = libList;
        var cpStrings = new List<string>();
        string optiFineCp = null;

        // LegacyFix 释放
        if (McLaunchNeedsLegacyFix(instance))
        {
            var legacyFixPath = Path.Combine(ModBase.pathPure, "legacyfix.jar");
            try
            {
                ModBase.WriteFile(legacyFixPath, ModBase.GetResourceStream("Resources/legacyfix.jar"));
            }
            catch (Exception ex)
            {
                ModBase.Log(ex, "LegacyFix 释放失败");
            }
        }

        // LWJGL Unsafe Agent 释放
        if (McLaunchUsesLwjglUnsafeAgent(instance))
        {
            string agentPath = Path.Combine(ModBase.pathPure, "lwjgl-unsafe-agent.jar");
            try
            {
                ModBase.WriteFile(agentPath, ModBase.GetResourceStream("Resources/lwjgl-unsafe-agent.jar"));
                cpStrings.Add(agentPath);
            }
            catch (Exception ex)
            {
                ModBase.Log(ex, "LWJGL Unsafe Agent 释放失败");
            }
        }

        foreach (var library in libList)
        {
            if (library.IsNatives)
                continue;
            if (ModInstanceList.McMcInstanceSelected.Info.HasCleanroom 
                && library.OriginalName is not null 
                && (library.OriginalName.Contains("org.lwjgl.lwjgl:lwjgl:2.9.4") 
                    || library.OriginalName.Contains("net.java.dev.jna:platform:3.4.0")
                    || library.OriginalName.Contains("com.ibm.icu:icu4j-core-mojang:51.2")))
                continue;
            if (library.Name is not null && library.Name == "optifine:OptiFine")
                optiFineCp = library.LocalPath;
            else
                cpStrings.Add(library.LocalPath);
        }

        foreach (var library in Config.Instance.ClasspathHead[instance.PathInstance].Split(";")) // 自定义 Classpath 头部
        {
            if (string.IsNullOrWhiteSpace(library))
                continue;
            cpStrings.Insert(0, library);
        }

        if (optiFineCp is not null)
            cpStrings.Insert(cpStrings.Count - 2, optiFineCp); // OptiFine 的总是需要放到倒数第二位
        gameArguments.Add("${classpath}", cpStrings.Select(c => ModBase.ShortenPath(c)).Join(";"));

        return gameArguments;
    }

    public void McLaunchNatives(ModLoader.LoaderTask<List<ModLibrary.McLibToken>, int> loader)
    {
        // 创建文件夹
        var target = GetNativesFolder() + @"\";
        Directory.CreateDirectory(target);

        // 解压文件
        McLaunchLog("正在解压 Natives 文件");
        var existFiles = new List<string>();
        foreach (var native in loader.input)
        {
            if (!native.IsNatives)
                continue;
            ZipArchive zip;
            try
            {
                zip = new ZipArchive(new FileStream(native.LocalPath, FileMode.Open));
            }
            catch (InvalidDataException ex)
            {
                ModBase.Log(ex, "打开 Natives 文件失败（" + native.LocalPath + "）");
                File.Delete(native.LocalPath);
                throw new Exception(Lang.Text("Minecraft.Launch.Error.NativesCorrupted", native.LocalPath));
            }

            foreach (var entry in zip.Entries)
            {
                var fileName = entry.FullName;
                if (fileName.EndsWithF(".dll", true))
                {
                    // 实际解压文件的步骤
                    var filePath = target + fileName;
                    existFiles.Add(filePath);
                    var originalFile = new FileInfo(filePath);
                    if (originalFile.Exists)
                    {
                        if (originalFile.Length == entry.Length)
                        {
                            if (ModBase.modeDebug)
                                McLaunchLog("无需解压：" + filePath);
                            continue;
                        }

                        // 删除原文件
                        try
                        {
                            File.Delete(filePath);
                        }
                        catch (UnauthorizedAccessException ex)
                        {
                            McLaunchLog("删除原 dll 访问被拒绝，这通常代表有一个 MC 正在运行，跳过解压：" + filePath);
                            McLaunchLog("实际的错误信息：" + ex);
                            break;
                        }
                    }

                    // 解压新文件
                    ModBase.WriteFile(filePath, entry.Open());
                    McLaunchLog("已解压：" + filePath);
                }
            }

            if (zip is not null)
                zip.Dispose();
        }

        // 删除多余文件
        foreach (var fileName in Directory.GetFiles(target))
        {
            if (existFiles.Contains(fileName))
                continue;
            try
            {
                McLaunchLog("删除：" + fileName);
                File.Delete(fileName);
            }
            catch (UnauthorizedAccessException ex)
            {
                McLaunchLog("删除多余文件访问被拒绝，跳过删除步骤");
                McLaunchLog("实际的错误信息：" + ex);
                return;
            }
        }
    }

    public static string GetNativesFolder()
    {
        var result = Path.Combine(ModInstanceList.McMcInstanceSelected.PathInstance, ModInstanceList.McMcInstanceSelected.Name + "-natives");
        if (SystemInfo.IsGBKEncoding || result.IsASCII())
            return result;
        result = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "bin", "natives");
        if (result.IsASCII())
            return result;
        return Path.Combine(SystemPaths.DriveLetter, "ProgramData", "PCL", "natives");
    }

    public void McLaunchRun(ModLoader.LoaderTask<int, Process> loader)
    {
        var noJavaw = Config.Launch.NoJavaw &&
                      Java.Installation.JavawExePath is not null;

        // 启动信息
        var gameProcess = new Process();
        var startInfo = new ProcessStartInfo(noJavaw
            ? Java.Installation.JavaExePath
            : Java.Installation.JavawExePath);

        // 设置环境变量
        var paths = new List<string>(startInfo.EnvironmentVariables["Path"].Split(";"));
        paths.Add(ModBase.ShortenPath(Java.Installation.JavaFolder));
        startInfo.EnvironmentVariables["Path"] = paths.Distinct().ToList().Join(";");
        startInfo.EnvironmentVariables["appdata"] = ModBase.ShortenPath(ModFolder.mcFolderSelected);

        // 设置其他参数
        startInfo.WorkingDirectory = ModBase.ShortenPath(ModInstanceList.McMcInstanceSelected.PathIndie);
        startInfo.UseShellExecute = false;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        startInfo.CreateNoWindow = noJavaw;
        startInfo.Arguments = Arguments;
        gameProcess.StartInfo = startInfo;

        // 开始进程
        gameProcess.Start();
        McLaunchLog("已启动游戏进程：" + startInfo.FileName);
        if (loader.IsAborted)
        {
            McLaunchLog("由于取消启动，已强制结束游戏进程"); // #1631
            gameProcess.Kill();
            return;
        }

        loader.output = gameProcess;
        Process = gameProcess;
        // 进程优先级处理
        try
        {
            gameProcess.PriorityBoostEnabled = true;
            switch (Config.Launch.ProcessPriority)
            {
                case GameProcessPriority.RealTime: // 实时
                {
                    gameProcess.PriorityClass = ProcessPriorityClass.RealTime;
                    break;
                }
                case GameProcessPriority.High: // 极高
                {
                    gameProcess.PriorityClass = ProcessPriorityClass.High;
                    break;
                }
                case GameProcessPriority.AboveNormal: // 高
                {
                    gameProcess.PriorityClass = ProcessPriorityClass.AboveNormal;
                    break;
                }
                case GameProcessPriority.BelowNormal: // 低
                {
                    gameProcess.PriorityClass = ProcessPriorityClass.BelowNormal;
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            ModBase.Log(
                ex,
                Lang.Text("Minecraft.Launch.Error.PrioritySet"),
                ModBase.LogLevel.Feedback,
                userSummary: Lang.Text("Minecraft.Launch.Error.PrioritySet"));
        }
    }

    private bool McLaunchNeedsLegacyFix(McInstance mc)
    {
        if (Config.Launch.DisableLF || Config.Instance.DisableLF[mc.PathInstance])
        {
            ModBase.Log("[Launch] LegacyFix 已被禁用");
            return false;
        }
        if (mc.releaseTime < new DateTime(2013, 6, 25) && mc.releaseTime.Year > 2000)
        {
            return true;
        }
        return false;
    }

    private string McLaunchGetLwjglVersion(McInstance mc)
    {
        foreach (ModLibrary.McLibToken library in ModLibrary.McLibListGet(mc, false))
        {
            if (string.IsNullOrWhiteSpace(library.OriginalName))
                continue;

            string[] parts = library.OriginalName.Split(':');
            if (parts.Length >= 3 &&
                parts[0].Equals("org.lwjgl", StringComparison.OrdinalIgnoreCase) &&
                parts[1].Equals("lwjgl", StringComparison.OrdinalIgnoreCase))
            {
                return parts[2];
            }
        }

        return null;
    }

    private bool McLaunchUsesLwjglUnsafeAgent(McInstance mc)
    {
        if (McLaunchGetLwjglVersion(mc) == "3.4.1")
        {
            bool globalDisabled = Config.Launch.DisableLwjglUnsafeAgent;
            bool instanceDisabled = Config.Instance.DisableLwjglUnsafeAgent[mc.PathInstance];

            return !globalDisabled && !instanceDisabled;
        }
        else
        {
            return false;
        }
    }

    public void McLaunchArgumentMain(ModLoader.LoaderTask<string, List<ModLibrary.McLibToken>> loader)
    {
        McLaunchLog("开始获取 Minecraft 启动参数");
        // 获取基准字符串与参数信息
        string arguments;
        if (ModInstanceList.McMcInstanceSelected.JsonObject["arguments"] is not null &&
            ModInstanceList.McMcInstanceSelected.JsonObject["arguments"]["jvm"] is not null)
        {
            McLaunchLog("获取新版 JVM 参数");
            arguments = McLaunchArgumentsJvmNew(ModInstanceList.McMcInstanceSelected);
            McLaunchLog("新版 JVM 参数获取成功：");
            McLaunchLog(arguments);
        }
        else
        {
            McLaunchLog("获取旧版 JVM 参数");
            arguments = McLaunchArgumentsJvmOld(ModInstanceList.McMcInstanceSelected);
            McLaunchLog("旧版 JVM 参数获取成功：");
            McLaunchLog(arguments);
        }

        if (!string.IsNullOrEmpty(
                (string)ModInstanceList.McMcInstanceSelected.JsonObject["minecraftArguments"])) // 有的实例 JSON 中是空字符串
        {
            McLaunchLog("获取旧版 Game 参数");
            arguments += " " + McLaunchArgumentsGameOld(ModInstanceList.McMcInstanceSelected);
            McLaunchLog("旧版 Game 参数获取成功");
        }

        if (ModInstanceList.McMcInstanceSelected.JsonObject["arguments"] is not null &&
            ModInstanceList.McMcInstanceSelected.JsonObject["arguments"]["game"] is not null)
        {
            McLaunchLog("获取新版 Game 参数");
            arguments += " " + McLaunchArgumentsGameNew(ModInstanceList.McMcInstanceSelected);
            McLaunchLog("新版 Game 参数获取成功");
        }

        // 编码参数（#4700、#5892、#5909）
        if (Java.Installation.MajorVersion > 8)
        {
            if (!arguments.Contains("-Dstdout.encoding="))
                arguments = "-Dstdout.encoding=UTF-8 " + arguments;
            if (!arguments.Contains("-Dstderr.encoding="))
                arguments = "-Dstderr.encoding=UTF-8 " + arguments;
        }

        if (Java.Installation.MajorVersion >= 18)
            if (!arguments.Contains("-Dfile.encoding="))
                arguments = "-Dfile.encoding=COMPAT " + arguments;
        // MJSB
        arguments = arguments.Replace(" -Dos.name=Windows 10", " -Dos.name=\"Windows 10\"");
        // 全屏
        if (Config.Launch.GameWindowMode == 0)
            arguments += " --fullscreen";
        // 由 Option 传入的额外参数
        foreach (var arg in ExtraArgs)
            arguments += " " + arg.Trim();
        // 自定义参数
        var argumentGame = Config.Instance.GameArgs[ModInstanceList.McMcInstanceSelected?.PathInstance];
        arguments = arguments + " " + (string.IsNullOrEmpty(argumentGame) ? Config.Launch.GameArgs : argumentGame);
        // 替换参数
        var replaceArguments = McLaunchArgumentsReplace(ModInstanceList.McMcInstanceSelected, ref loader);
        if (string.IsNullOrWhiteSpace(replaceArguments["${version_type}"]))
        {
            // 若自定义信息为空，则去掉该部分
            arguments = arguments.Replace(" --versionType ${version_type}", "");
            replaceArguments["${version_type}"] = "\"\"";
        }

        var finalArguments = "";
        foreach (var argumentRaw in arguments.Split(" "))
        {
            var argument = argumentRaw;
            foreach (var entry in replaceArguments)
                argument = argument.Replace(entry.Key, entry.Value);
            if ((argument.Contains(" ") || argument.Contains(@":\")) && !argument.EndsWithF("\""))
                argument = $"\"{argument}\"";
            finalArguments += argument + " ";
        }

        finalArguments = finalArguments.TrimEnd();
        // 进存档
        var worldName = WorldName;
        if (worldName is not null) finalArguments += $" --quickPlaySingleplayer \"{worldName}\"";
        // 进服
        var server = string.IsNullOrEmpty(ServerIp)
            ? Config.Instance.ServerToEnter[ModInstanceList.McMcInstanceSelected?.PathInstance]
            : ServerIp;
        if (string.IsNullOrWhiteSpace(worldName) && !string.IsNullOrWhiteSpace(server))
        {
            if (ModInstanceList.McMcInstanceSelected.releaseTime > new DateTime(2023, 4, 4))
            {
                // QuickPlay
                finalArguments += $" --quickPlayMultiplayer \"{server}\"";
            }
            else
            {
                // 老版本
                if (server.Contains(":"))
                    // 包含端口号
                    finalArguments += " --server " + server.Split(":")[0] + " --port " + server.Split(":")[1];
                else
                    // 不包含端口号
                    finalArguments += " --server " + server + " --port 25565";
                if (ModInstanceList.McMcInstanceSelected.Info.HasOptiFine)
                    HintWrapper.Show(Lang.Text("Minecraft.Launch.Error.OptiFineAutoJoinWarning"), HintTheme.Error);
            }
        }

        // 输出
        McLaunchLog("Minecraft 启动参数：");
        McLaunchLog(finalArguments);
        Arguments = finalArguments;
    }
}

public sealed record GameLaunchIdentity(string Name, string Uuid, string AccessToken, string Type);
