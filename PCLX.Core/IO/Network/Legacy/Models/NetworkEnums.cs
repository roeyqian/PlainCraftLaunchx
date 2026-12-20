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
namespace PCL.Network;

public enum NetState
{
    WaitingToCheck = -1,
    WaitingToDownload = 0,
    Connecting = 1,
    Reading = 2,
    Downloading = 3,
    Merging = 4,
    Finished = 5,
    Interrupted = 6
}

public enum NetPreDownloadBehaviour
{
    HintWhileExists,
    ExitWhileExistsOrDownloading,
    IgnoreCheck
}
