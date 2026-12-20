using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Nodes;
using PCLX.Core.Utils.Exts;
using PCLX.Core.Utils.Compatibility;
using ModBase = PCLX.Core.Utils.CompatibilityRuntime;
namespace PCL;

public enum UpdateChannel
{
    stable,
    beta
}

public enum UpdateArch
{
    x64,
    arm64
}