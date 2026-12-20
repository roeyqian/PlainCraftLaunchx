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
namespace PCLX.Core.App.Tasks;

    public enum MyLoadingState
    {
        Unloaded = -1,
        Run = 0,
        Stop = 1,
        Error = 2
    }

public interface ILoadingTrigger
{
    delegate void LoadingStateChangedEventHandler(MyLoadingState newState, MyLoadingState oldState);

    delegate void ProgressChangedEventHandler(double newProgress, double oldProgress);

    bool IsLoader { get; }

    double Progress { get; }
    Exception? Error { get; }

    MyLoadingState LoadingState { get; set; }
    event LoadingStateChangedEventHandler? LoadingStateChanged;
    event ProgressChangedEventHandler? ProgressChanged;
}

public class MyLoadingStateSimulator : ILoadingTrigger
{
    private MyLoadingState _LoadingState { get; set; } = MyLoadingState.Unloaded;

    public MyLoadingState LoadingState
    {
        get => _LoadingState;
        set
        {
            if (_LoadingState == value)
                return;
            var oldState = _LoadingState;
            _LoadingState = value;
            LoadingStateChanged?.Invoke(value, oldState);
        }
    }

    public bool IsLoader { get; } = false;

    public double Progress => 0;
    public Exception? Error => null;

    public event ILoadingTrigger.LoadingStateChangedEventHandler? LoadingStateChanged;
    public event ILoadingTrigger.ProgressChangedEventHandler? ProgressChanged;
}
