using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json.Nodes;
using PCLX.Core.Utils;
using PCLX.Core.Utils.Exts;
using PCLX.Core.Utils.Compatibility;
using PCLX.Core.App.Tasks;
using System.Text;
using System.Windows.Threading;
using PCLX.Core.App;
using PCLX.Core.Interaction;
using PCLX.Core.Logging;
using PCLX.Core.Utils.Hash;
using PCLX.Core.Utils.Codecs;
using static PCLX.Core.Utils.CompatibilityUtils;

namespace PCLX.Core.Utils;

public static partial class CompatibilityRuntime
{
    public static Func<string, Stream>? ResourceLoader { get; set; }
    public static Stream GetResourceStream(string path) => ResourceLoader?.Invoke(path)
        ?? throw new InvalidOperationException($"No resource loader registered for {path}");
    public static string pathTemp => Paths.Temp + Path.DirectorySeparatorChar;
    public static string pathPure { get => field ??= GetPureAsciiDirectory(); set; }
    private static string GetPureAsciiDirectory()
    {
        if (exePath.IsASCII()) return Path.Combine(exePath, "PCLX") + Path.DirectorySeparatorChar;
        var appdata = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PCLX") + Path.DirectorySeparatorChar;
        if (appdata.IsASCII()) return appdata;
        if (pathTemp.IsASCII()) return pathTemp;
        return Path.Combine(PCLX.Core.Utils.OS.SystemPaths.DriveLetter, "ProgramData", "PCLX");
    }
    private static int _uuid;
    public static int GetUuid() => Interlocked.Increment(ref _uuid);
    public static bool modeDebug => Config.Debug.Enabled;
    public static string exePath => Basics.ExecutableDirectory + Path.DirectorySeparatorChar;
    public static string upstreamVersion => Basics.Metadata.Version.UpstreamVersion;
    public static string versionStandardCode => Basics.Metadata.Version.StandardVersion;
#if DEBUG
    public const string versionBranchCode = "100";
#elif DEBUGCI
    public const string versionBranchCode = "50";
#else
    public const string versionBranchCode = "0";
#endif
    public enum LogLevel { Normal, Developer, Debug, Hint, Msgbox, Feedback, Critical }
    public static void Log(string text, LogLevel level = LogLevel.Normal, string? title = null, string? userSummary = null)
    {
        if (level == LogLevel.Normal) LogWrapper.Info(text);
        else LogWrapper.Debug(text);
        if (level == LogLevel.Hint) HintWrapper.Show(userSummary ?? text, HintTheme.Error);
        else if (level is LogLevel.Msgbox or LogLevel.Feedback or LogLevel.Critical)
            MsgBoxWrapper.Show(userSummary ?? text, title, MsgBoxTheme.Error);
    }
    public static void Log(Exception ex, string desc, LogLevel level = LogLevel.Debug, string? title = null, string? userSummary = null)
    {
        if (ex is ThreadInterruptedException) return;
        LogWrapper.Debug(ex, "Launcher", desc);
        if (level is LogLevel.Hint or LogLevel.Msgbox or LogLevel.Feedback or LogLevel.Critical)
            Log(desc + "\n" + ex.Message, level, title, userSummary);
    }
    public static JsonNode GetJson(string text) => CompatibilityUtils.GetJson(text);
    public static string GetFileNameFromPath(string path) => CompatibilityUtils.GetFileNameFromPath(path);
    public static string GetStringFromEnum(Enum value) => CompatibilityUtils.GetStringFromEnum(value);
    public static void CopyFile(string fromPath, string toPath)
    {
        try
        {
            // 还原文件路径
            if (!fromPath.Contains(@":\"))
                fromPath = exePath + fromPath;
            if (!toPath.Contains(@":\"))
                toPath = exePath + toPath;
            // 如果复制同一个文件则跳过
            if ((fromPath ?? "") == (toPath ?? ""))
                return;
            // 确保目录存在
            Directory.CreateDirectory(GetPathFromFullPath(toPath));
            // 复制文件
            File.Copy(fromPath, toPath, true);
        }
        catch (Exception ex)
        {
            throw new Exception("复制文件出错：" + fromPath + " → " + toPath, ex);
        }
    }

    public static byte[] ReadFileBytes(string filePath, Encoding encoding = null)
    {
        try
        {
            // 还原文件路径
            if (!filePath.Contains(@":\"))
                filePath = exePath + filePath;
            if (File.Exists(filePath))
                using (var readStream =
                       new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (var ms = new MemoryStream())
                    {
                        readStream.CopyTo(ms);
                        return ms.ToArray();
                    }
                }

            Log("[System] 欲读取的文件不存在，已返回空内容：" + filePath);
            return Array.Empty<byte>();
        }
        catch (Exception ex)
        {
            Log(ex, "读取文件出错：" + filePath);
            return Array.Empty<byte>();
        }
    }

    public static string ReadFile(string filePath, Encoding encoding = null)
    {
        string readFileRet = default;
        var fileBytes = ReadFileBytes(filePath);
        readFileRet = encoding is null ? DecodeBytes(fileBytes) : encoding.GetString(fileBytes);
        return readFileRet;
    }

    public static string ReadFile(Stream stream, Encoding encoding = null)
    {
        try
        {
            var readedContent = new MemoryStream();
            stream.CopyTo(readedContent);
            var bts = readedContent.ToArray();
            return (encoding ?? EncodingDetector.DetectEncoding(bts)).GetString(bts);
        }
        catch (Exception ex)
        {
            Log(ex, "读取流出错");
            return "";
        }
    }

    public static string GetFileMD5(string filePath)
    {
        var retry = false;
        Re: ;

        try
        {
            // 获取 MD5
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                return (string)GetHexString(MD5Provider.Instance.ComputeHash(fs));
            }
        }
        catch (Exception ex)
        {
            if (retry || ex is FileNotFoundException)
            {
                Log(ex, "获取文件 MD5 失败：" + filePath);
                return "";
            }

            retry = true;
            Log(ex, "获取文件 MD5 可重试失败：" + filePath, LogLevel.Normal);
            Thread.Sleep(RandomUtils.NextInt(200, 500));
            goto Re;
        }
    }

    public static string GetFileSHA256(string filePath)
    {
        var retry = false;
        Re: ;

        try
        {
            // '检测该文件是否在下载中，若在下载则放弃检测
            // If IgnoreOnDownloading AndAlso NetManage.Files.ContainsKey(FilePath) AndAlso NetManage.Files(FilePath).State <= NetState.Merge Then Return ""
            // 获取 SHA256
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                return (string)GetHexString(SHA256Provider.Instance.ComputeHash(fs));
            }
        }
        catch (Exception ex)
        {
            if (retry || ex is FileNotFoundException)
            {
                Log(ex, "获取文件 SHA256 失败：" + filePath);
                return "";
            }

            retry = true;
            Log(ex, "获取文件 SHA256 可重试失败：" + filePath, LogLevel.Normal);
            Thread.Sleep(RandomUtils.NextInt(200, 500));
            goto Re;
        }
    }

    public static string GetFileSHA1(string filePath)
    {
        var retry = false;
        Re: ;

        try
        {
            // 获取 SHA1
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                return (string)GetHexString(SHA1Provider.Instance.ComputeHash(fs));
            }
        }
        catch (Exception ex)
        {
            if (retry || ex is FileNotFoundException)
            {
                Log(ex, "获取文件 SHA1 失败：" + filePath);
                return "";
            }

            retry = true;
            Log(ex, "获取文件 SHA1 可重试失败：" + filePath, LogLevel.Normal);
            Thread.Sleep(RandomUtils.NextInt(200, 500));
            goto Re;
        }
    }

    public static object GetHexString(Memory<byte> bytes)
    {
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var c in bytes.Span)
            sb.Append(c.ToString("x2"));

        return sb.ToString();
    }

    public static Thread RunInNewThread(Action action, string name = null,
        ThreadPriority priority = ThreadPriority.Normal)
    {
        var th = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (ThreadInterruptedException ex)
            {
                Log(name + "：线程已中止");
            }
            catch (Exception ex)
            {
                Log(ex, name + "：线程执行失败", LogLevel.Feedback);
            }
        }) { Name = name ?? "Runtime New Invoke " + GetUuid() + "#", Priority = priority };
        th.Start();
        return th;
    }

    public static Output RunInUiWait<Output>(Func<Output> action)
    {
        if (RunInUi()) return action();

        return System.Windows.Application.Current.Dispatcher.Invoke(action);
    }

    public static void RunInUiWait(Action action)
    {
        if (System.Windows.Application.Current is null)
            return;
        if (RunInUi())
            action();
        else
            System.Windows.Application.Current.Dispatcher.Invoke(action);
    }

    public static void RunInUi(Action action, bool forceWaitUntilLoaded = false)
    {
        if (System.Windows.Application.Current is null)
            return;
        if (RunInUi())
            action();
        else
            System.Windows.Application.Current.Dispatcher.InvokeAsync(action,
                forceWaitUntilLoaded ? DispatcherPriority.Loaded : DispatcherPriority.Normal);
    }

    public static bool RunInUi()
    {
        return System.Windows.Application.Current?.Dispatcher.CheckAccess() == true;
    }

    public static void RunInThread(Action action)
    {
        if (RunInUi())
            RunInNewThread(action, "Runtime Invoke " + GetUuid() + "#");
        else
            action();
    }

    public static double MathClamp(double value, double min, double max)
    {
        return Math.Max(min, Math.Min(max, value));
    }
}
