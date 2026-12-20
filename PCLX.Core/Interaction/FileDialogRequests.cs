using System;

namespace PCLX.Core.Interaction;

/// <summary>Host-provided file selection; Core never constructs a window.</summary>
public static class FileDialogRequests
{
    public static Func<string?, string, string?, string?, string>? SaveFile { get; set; }

    public static string SelectSaveFile(string? title, string fileName, string? filter, string? directory) =>
        SaveFile?.Invoke(title, fileName, filter, directory) ?? "";
}
