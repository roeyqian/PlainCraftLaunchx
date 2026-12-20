using PCLX.Core.Logging;
namespace PCLX.Minecraft;

public static class GameLaunchLog
{
    public const string MesaLoaderWindowsVersion = "26.0.4";
    public static void Write(string text) => LogWrapper.Info("Launch", text);
}
