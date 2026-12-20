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

public static class GameHelperAssets
{
    public static string ExtractJavaWrapper()
    {
        var wrapperPath = Path.Combine(ModBase.pathPure, "JavaWrapper.jar");
        ModBase.Log("[Java] 选定的 Java Wrapper 路径：" + wrapperPath);
        lock (extractJavaWrapperLock) // 避免 OptiFine 和 Forge 安装时同时释放 Java Wrapper 导致冲突
        {
            try
            {
                WriteJavaWrapper(wrapperPath);
            }
            catch (Exception ex)
            {
                if (File.Exists(wrapperPath))
                {
                    // 因为未知原因 Java Wrapper 可能变为只读文件（#4243）
                    ModBase.Log(ex, "Java Wrapper 文件释放失败，但文件已存在，将在删除后尝试重新生成", ModBase.LogLevel.Developer);
                    try
                    {
                        File.Delete(wrapperPath);
                        WriteJavaWrapper(wrapperPath);
                    }
                    catch (Exception ex2)
                    {
                        ModBase.Log(ex2, "Java Wrapper 文件重新释放失败，将尝试更换文件名重新生成", ModBase.LogLevel.Developer);
                        wrapperPath = Path.Combine(ModBase.pathPure, "JavaWrapper2.jar");
                        try
                        {
                            WriteJavaWrapper(wrapperPath);
                        }
                        catch (Exception ex3)
                        {
                            throw new FileNotFoundException("释放 Java Wrapper 最终尝试失败", ex3);
                        }
                    }
                }
                else
                {
                    throw new FileNotFoundException("释放 Java Wrapper 失败", ex);
                }
            }
        }

        return wrapperPath;
    }

    private static void WriteJavaWrapper(string path)
    {
        ModBase.WriteFile(path, ModBase.GetResourceStream("Resources/java-wrapper.jar"));
    }

    public static string ExtractLinkD()
    {
        var linkDPath = Path.Combine(ModBase.pathPure, "linkd.exe");
        lock (extractLinkDLock) // 避免 OptiFine 和 Forge 安装时同时释放 Java Wrapper 导致冲突
        {
            try
            {
                WriteLinkD(linkDPath);
            }
            catch (Exception ex)
            {
                if (File.Exists(linkDPath))
                {
                    ModBase.Log(ex, "linkd 文件释放失败，但文件已存在，将在删除后尝试重新生成", ModBase.LogLevel.Developer);
                    try
                    {
                        File.Delete(linkDPath);
                        WriteLinkD(linkDPath);
                    }
                    catch (Exception ex2)
                    {
                        throw new FileNotFoundException("释放 linkd 失败", ex2);
                    }
                }
                else
                {
                    throw new FileNotFoundException("释放 linkd 失败", ex);
                }
            }
        }

        return linkDPath;
    }

    private static void WriteLinkD(string path)
    {
        ModBase.WriteFile(path, ModBase.GetResourceStream("Resources/linkd.exe"));
    }

    private static readonly object extractJavaWrapperLock = new();

    private static readonly object extractLinkDLock = new();
    public static void CreateSymbolicLink(string linkPath, string targetPath, int flags)
    {
        var cMDProcess = new Process();
        var linkDPath = ExtractLinkD();
        {
            var withBlock = cMDProcess.StartInfo;
            withBlock.FileName = linkDPath;
            withBlock.Arguments = $"\"{linkPath}\" \"{targetPath}\"";
            withBlock.CreateNoWindow = true;
            withBlock.UseShellExecute = false;
        }
        cMDProcess.Start();
        while (!cMDProcess.HasExited)
        {
        }
    }
}
