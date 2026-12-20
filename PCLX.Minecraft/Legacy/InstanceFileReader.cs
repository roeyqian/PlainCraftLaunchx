using System.IO;
using System.Text;
using PCLX.Core.App;
using PCLX.Core.Logging;
using PCLX.Core.Utils;

namespace PCL;

internal static class InstanceFileReader
{
    internal static string ReadFile(string path)
    {
        try
        {
            if (!path.Contains(@":\")) path = Path.Combine(Basics.ExecutableDirectory, path);
            if (File.Exists(path)) return CompatibilityUtils.DecodeBytes(File.ReadAllBytes(path));
            LogWrapper.Info("[System] File does not exist: " + path);
        }
        catch (Exception ex) { LogWrapper.Debug(ex, "Minecraft", "Read instance file: " + path); }
        return "";
    }

    internal static void Log(string message, LogLevel level = LogLevel.Info)
    {
        if (level == LogLevel.Debug) LogWrapper.Debug(message);
        else LogWrapper.Info(message);
    }

    internal static void Log(Exception ex, string message, LogLevel level = LogLevel.Debug, string? userSummary = null)
    {
        if (level == LogLevel.Error) LogWrapper.Error(ex, userSummary ?? message);
        else LogWrapper.Debug(ex, "Minecraft", message);
    }
}
