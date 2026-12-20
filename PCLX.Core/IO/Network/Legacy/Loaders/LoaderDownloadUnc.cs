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
using System.IO;
using System.Threading;

namespace PCL.Network.Loaders;

public class LoaderDownloadUnc : ModLoader.LoaderBase
{
    public string unc;
    public string savePath;
    private CancellationTokenSource? _cancellationTokenSource;

    public LoaderDownloadUnc(string name, Tuple<string, string> file)
    {
        base.name = name;
        unc = file.Item1;
        savePath = file.Item2;
    }

    public override void Start(object input = null, bool isForceRestart = false)
    {
        if (input is Tuple<string, string> tuple)
        {
            unc = tuple.Item1;
            savePath = tuple.Item2;
        }

        lock (lockState)
        {
            if (State == PCLX.Core.Utils.LoadState.Loading)
                return;
            State = PCLX.Core.Utils.LoadState.Loading;
        }

        _cancellationTokenSource = new CancellationTokenSource();
        ModBase.RunInNewThread(() => Run(_cancellationTokenSource.Token), $"UNC/{Uuid}");
    }

    private void Run(CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            Directory.CreateDirectory(Path.GetDirectoryName(savePath) ?? throw new IOException("下载路径无效"));
            ModBase.CopyFile(unc, savePath);
            State = PCLX.Core.Utils.LoadState.Finished;
        }
        catch (OperationCanceledException)
        {
            Abort();
        }
        catch (Exception ex)
        {
            Error = ex;
            State = PCLX.Core.Utils.LoadState.Failed;
        }
    }

    public override void Abort()
    {
        if (State >= PCLX.Core.Utils.LoadState.Finished)
            return;
        State = PCLX.Core.Utils.LoadState.Aborted;
        _cancellationTokenSource?.Cancel();
    }
}
