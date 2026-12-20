using System;
using System.IO;
using PCLX.Core.App;
using PCLX.Core.Utils;

namespace PCLX.App;

public static class ApplicationResources
{
    public static void Register()
    {
        HostResources.OpenEmbedded = typeof(ApplicationResources).Assembly.GetManifestResourceStream;
        HostResources.ImageRoot = "pack://application:,,,/PCLX.Interface;component/Images/";
        CompatibilityRuntime.ResourceLoader = path => System.Windows.Application.GetResourceStream(
            new Uri("pack://application:,,,/PCLX.Interface;component/" + path, UriKind.Absolute))?.Stream
            ?? throw new FileNotFoundException("Application resource not found", path);
    }
}
