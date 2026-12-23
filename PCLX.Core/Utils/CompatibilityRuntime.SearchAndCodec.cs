using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using PCLX.Core.Utils.Exts;
using PCLX.Core.Utils.Hash;

namespace PCLX.Core.Utils;

public static partial class CompatibilityRuntime
{
    public static string GetStringMD5(string str)
    {
        return Convert.ToHexString(MD5Provider.Instance.ComputeHash(str)).ToLowerInvariant();
    }

    public static double Val(object? str)
    {
        return CompatibilityUtils.Val(str);
    }

    public static string Base64Decode(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";
        var decodedBytes = Convert.FromBase64String(text);
        return Encoding.UTF8.GetString(decodedBytes);
    }

    public static string Base64Encode(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        return Convert.ToBase64String(bytes);
    }

    public static string Base64Encode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes);
    }

    public static string GetFileNameWithoutExtentionFromPath(string filePath)
    {
        return Path.GetFileNameWithoutExtension(filePath);
    }

    public static string pathImage => PCLX.Core.App.HostResources.ImageRoot;

    public static string GetPathFromFullPath(string filePath)
    {
        return CompatibilityUtils.GetPathFromFullPath(filePath);
    }

    public static string GetFolderNameFromPath(string folderPath)
    {
        return CompatibilityUtils.GetFolderNameFromPath(folderPath);
    }

    public static void ExtractFile(string compressFilePath, string destDirectory, Encoding? encode = null,
        Action<double>? progressIncrementHandler = null)
    {
        Directory.CreateDirectory(destDirectory);
        destDirectory = Path.GetFullPath(destDirectory);
        if (!destDirectory.EndsWith(Path.DirectorySeparatorChar.ToString()))
            destDirectory += Path.DirectorySeparatorChar.ToString();
        if (compressFilePath.EndsWithF(".gz", true))
        {
            using var compressedFile = new FileStream(compressFilePath, FileMode.Open, FileAccess.Read);
            using var decompressStream = new GZipStream(compressedFile, CompressionMode.Decompress);
            using var extractFileStream = new FileStream(
                Path.Combine(destDirectory,
                    GetFileNameFromPath(compressFilePath).ToLower().Replace(".tar", "").Replace(".gz", "")),
                FileMode.OpenOrCreate, FileAccess.Write);
            decompressStream.CopyTo(extractFileStream);
        }
        else
        {
            using var archive = ZipFile.Open(compressFilePath, ZipArchiveMode.Read,
                encode ?? Encoding.GetEncoding("GB18030"));
            var totalCount = archive.Entries.Count;
            foreach (var entry in archive.Entries)
            {
                if (progressIncrementHandler is not null)
                    progressIncrementHandler(1d / totalCount);
                var destinationPath = Path.GetFullPath(Path.Combine(destDirectory, entry.FullName));
                if (!destinationPath.StartsWithF(destDirectory))
                    throw new Exception(
                        $"解压文件 {entry.FullName} 错误：解压文件路径 {destinationPath} 不在目标目录 {destDirectory} 内");
                if (destinationPath.EndsWithF(@"\") || destinationPath.EndsWithF("/"))
                    continue;
                Directory.CreateDirectory(CompatibilityUtils.GetPathFromFullPath(destinationPath));
                entry.ExtractToFile(destinationPath, true);
            }
        }
    }

    public static IEnumerable<FileInfo> EnumerateFiles(string directory)
    {
        var info = new DirectoryInfo(ShortenPath(directory));
        if (!info.Exists)
            return new List<FileInfo>();
        return info.EnumerateFiles("*", SearchOption.AllDirectories);
    }

    public static void CopyDirectory(string fromPath, string toPath, Action<double>? progressIncrementHandler = null)
    {
        fromPath = fromPath.Replace("/", @"\");
        if (!fromPath.EndsWithF(@"\"))
            fromPath += @"\";
        toPath = toPath.Replace("/", @"\");
        if (!toPath.EndsWithF(@"\"))
            toPath += @"\";
        var allFiles = EnumerateFiles(fromPath).ToList();
        var fileCount = allFiles.Count;
        foreach (var file in allFiles)
        {
            CopyFile(file.FullName, file.FullName.Replace(fromPath, toPath));
            if (progressIncrementHandler is not null)
                progressIncrementHandler(1d / fileCount);
        }
    }

    public static void MoveDirectory(string sourceDir, string targetDir)
    {
        if (!Directory.Exists(targetDir))
            Directory.CreateDirectory(targetDir);
        foreach (var filePath in Directory.GetFiles(sourceDir))
        {
            var fileName = GetFileNameFromPath(filePath);
            var targetFilePath = Path.Combine(targetDir, fileName);
            if (File.Exists(targetFilePath))
                File.Delete(targetFilePath);
            File.Move(filePath, targetFilePath);
        }

        foreach (var subDir in Directory.GetDirectories(sourceDir))
        {
            var dirName = GetFolderNameFromPath(subDir);
            MoveDirectory(subDir, Path.Combine(targetDir, dirName));
        }

        Directory.Delete(sourceDir, true);
    }

#if DEBUG
    public const string versionBranchName = "Debug";
#elif DEBUGCI
    public const string versionBranchName = "CI";
#else
    public const string versionBranchName = "Publish";
#endif

    public enum ProcessReturnValues
    {
        Aborted = -1,
        Success = 0,
        Fail = 1,
        Exception = 2,
        Timeout = 3,
        TaskDone = 20
    }

    public static string ShellAndGetOutput(string fileName, string arguments = "", int timeout = 1000000,
        string? workingDirectory = null)
    {
        var info = new System.Diagnostics.ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        if (!string.IsNullOrEmpty(workingDirectory)) info.WorkingDirectory = workingDirectory.TrimEnd('\\');
        Log("[System] 执行外部命令并等待返回结果：" + fileName + " " + arguments);
        using var program = new System.Diagnostics.Process { StartInfo = info };
        program.Start();
        var output = program.StandardOutput.ReadToEnd();
        var err = program.StandardError.ReadToEnd();
        if (!program.WaitForExit(timeout))
        {
            try { program.Kill(); } catch { }
            throw new TimeoutException($"执行命令超时：{fileName} {arguments}");
        }
        return string.IsNullOrEmpty(err) ? output : output + Environment.NewLine + err;
    }

    public static void OpenExplorer(string location)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", location)
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Log(ex, "打开资源管理器失败：" + location);
        }
    }

    public static void ShellOnly(string fileName, string arguments = "")
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(fileName, arguments)
        {
            UseShellExecute = true
        });
    }

    public static string RequestTaskTempFolder(bool requireNonSpace = false)
    {
        string resultFolder;
        do
        {
            try
            {
                resultFolder = $@"{pathTemp}TaskTemp\{GetUuid()}-{RandomUtils.NextInt(0, 1000000)}\";
                if (requireNonSpace && resultFolder.Contains(" "))
                    break;
                Directory.CreateDirectory(resultFolder);
                CompatibilityUtils.CheckPermissionWithException(resultFolder);
                return resultFolder;
            }
            catch
            {
            }
        } while (false);

        resultFolder = Path.Combine(OS.SystemPaths.DriveLetter, "ProgramData", "PCLX", "TaskTemp",
            $"{GetUuid()}-{RandomUtils.NextInt(0, 1000000)}") + @"\";
        Directory.CreateDirectory(resultFolder);
        try { CompatibilityUtils.CheckPermissionWithException(resultFolder); } catch { }
        return resultFolder;
    }

    public class SearchEntry<T>
    {
        public bool absoluteRight;
        public T item = default!;
        public List<SearchSource> searchSource = new();
        public double similarity;
    }

    public class SearchSource
    {
        public string[] aliases;
        public double weight;

        public SearchSource(string[] aliases, double weight = 1)
        {
            this.aliases = aliases;
            this.weight = weight;
        }

        public SearchSource(string text, double weight = 1)
        {
            aliases = new[] { text };
            this.weight = weight;
        }
    }

    private static double SearchSimilarity(string source, string query)
    {
        var qp = 0;
        var lenSum = 0d;
        source = source.ToLower().Replace(" ", "");
        query = query.ToLower().Replace(" ", "");
        var sourceLength = source.Length;
        var queryLength = query.Length;
        while (qp < queryLength)
        {
            var sp = 0;
            var lenMax = 0;
            var spMax = 0;
            while (sp < source.Length)
            {
                var len = 0;
                while (qp + len < queryLength && sp + len < source.Length && source[sp + len] == query[qp + len])
                    len += 1;
                if (len > lenMax)
                {
                    lenMax = len;
                    spMax = sp;
                }

                sp += Math.Max(1, len);
            }

            if (lenMax > 0)
            {
                source = source.Substring(0, spMax) +
                         (source.Length > spMax + lenMax
                             ? source.Substring(spMax + lenMax)
                             : string.Empty);
                var incWeight = Math.Pow(1.4d, 3 + lenMax) - 3.6d;
                incWeight *= 1d + 0.3d * Math.Max(0, 3 - Math.Abs(qp - spMax));
                lenSum += incWeight;
            }

            qp += Math.Max(1, lenMax);
        }

        return lenSum / queryLength * (3d / Math.Pow(sourceLength + 15, 0.5d)) *
               (queryLength <= 2 ? 3 - queryLength : 1);
    }

    private static double SearchSimilarityWeighted(List<SearchSource> source, string query)
    {
        var totalWeight = 0d;
        var sum = 0d;
        foreach (var pair in source)
        {
            if (pair.aliases.Any())
                sum += pair.aliases.Max(a => SearchSimilarity(a, query)) * pair.weight;
            totalWeight += pair.weight;
        }

        return sum / totalWeight;
    }

    public static List<SearchEntry<T>> Search<T>(List<SearchEntry<T>> entries, string query, int maxBlurCount = 5,
        double minBlurSimilarity = 0.1d)
    {
        var resultList = new List<SearchEntry<T>>();
        if (entries is null || !entries.Any()) return resultList;

        var queryParts = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (queryParts.Length == 0)
        {
            resultList.AddRange(entries);
            return resultList;
        }

        var queryPartsLower = queryParts.Select(q => q.ToLower()).ToArray();

        foreach (var entry in entries)
        {
            entry.similarity = SearchSimilarityWeighted(entry.searchSource, query);
            var processedSources = entry.searchSource.Select(s =>
            {
                for (var i = 0; i < s.aliases.Length; i++)
                    s.aliases[i] = s.aliases[i].Replace(" ", "").ToLower();
                return s.aliases;
            }).ToList();

            var isAbsoluteRight = true;
            foreach (var qp in queryPartsLower)
            {
                var found = false;
                foreach (var ps in processedSources)
                    if (ps.Any(p => p.Contains(qp)))
                    {
                        found = true;
                        break;
                    }

                if (!found)
                {
                    isAbsoluteRight = false;
                    break;
                }
            }

            entry.absoluteRight = isAbsoluteRight;
        }

        var sortedEntries = entries.OrderByDescending(e => e.absoluteRight).ThenByDescending(e => e.similarity)
            .ToList();

        var blurCount = 0;
        foreach (var entry in sortedEntries)
            if (entry.absoluteRight)
            {
                resultList.Add(entry);
            }
            else
            {
                if (entry.similarity < minBlurSimilarity || blurCount >= maxBlurCount) break;
                resultList.Add(entry);
                blurCount += 1;
            }

        return resultList;
    }
}
