using System;
using System.IO;

namespace PCLX.Core.App;

/// <summary>Resource access supplied by the application that hosts the libraries.</summary>
public static class HostResources
{
    public static Func<string, Stream?>? OpenEmbedded { get; set; }
    public static string ImageRoot { get; set; } = "";
}
