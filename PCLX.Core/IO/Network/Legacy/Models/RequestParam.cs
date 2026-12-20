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
using ModBase = PCLX.Core.Utils.CompatibilityRuntime;
using System.Text;

namespace PCL.Network;

public struct RequestParam
{
    public Encoding? Encoding { get; set; }
    public string? Accept { get; set; }
    public string? FallbackUrl { get; set; }
    public bool UseBrowserUserAgent { get; set; }
    public int Timeout { get; set; }
    public int Retries { get; set; }

    public static RequestParam WithRetry => new()
    {
        Timeout = 30000,
        Retries = 3
    };
}
