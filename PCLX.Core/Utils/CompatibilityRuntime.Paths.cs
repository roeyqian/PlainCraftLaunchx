using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Runtime.InteropServices;
using PCLX.Core.Utils.Exts;
using PCLX.Core.Utils.Compatibility;
using static PCLX.Core.Utils.CompatibilityUtils;
namespace PCLX.Core.Utils;

public static partial class CompatibilityRuntime
{
    [DllImport("kernel32.dll", EntryPoint = "GetShortPathNameW", ExactSpelling = true)]
    private static extern unsafe uint GetShortPathName(char* longPath, char* shortPath, uint length);
    public static void WaitForFileReady(string filePath, int timeoutMs = 2000)
    {
        WaitForFileReady(filePath, timeoutMs, false);
    }
    public static void WaitForFileReady(string filePath, int timeoutMs, bool requireJson)
    {
        filePath = filePath.Contains(@":\") ? filePath : exePath + filePath;
        var start = Environment.TickCount;
        long lastSize = -1;
        while (Environment.TickCount - start < timeoutMs)
        {
            if (File.Exists(filePath))
            {
                try
                {
                    var info = new FileInfo(filePath);
                    var size = info.Length;
                    if (size <= 0)
                        continue;
                    if (!requireJson)
                    {
                        if (size == lastSize)
                            return;
                        lastSize = size;
                    }
                    else
                    {
                        var content = ReadFile(filePath);
                        if (!string.IsNullOrEmpty(content) && content.Trim().StartsWith("{"))
                            return;
                    }
                }
                catch (IOException)
                {
                }
            }
            Thread.Sleep(50);
        }
    }
    public static bool IsUtf8CodePage()
    {
        return Encoding.Default.CodePage == 65001;
    }
    public static unsafe string ShortenPath(string longPath, int shortenThreshold = 247)
    {
        if (longPath.Length <= shortenThreshold) return longPath;
        var buffer = new char[32768];
        fixed (char* source = longPath)
        fixed (char* target = buffer)
        {
            var length = GetShortPathName(source, target, (uint)buffer.Length);
            return length > 0 && length < buffer.Length ? new string(buffer, 0, (int)length) : longPath;
        }
    }
}
