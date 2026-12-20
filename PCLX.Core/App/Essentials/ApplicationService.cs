using System.Threading.Tasks;
using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using PCLX.Core.App.IoC;

namespace PCLX.Core.App.Essentials;

[LifecycleService(LifecycleState.BeforeLoading, Priority = int.MinValue)]
public sealed class ApplicationService : ILifecycleService
{
    public static Func<Application>? Loading { private get; set; }

    private static void _Start()
    {
        Context.Debug("正在初始化 WPF 应用程序容器");
        var app = Loading!.Invoke();
        app.DispatcherUnhandledException += (_, e) => Lifecycle.OnException(e.Exception);
        app.Startup += (_, _) => Lifecycle.OnLoading();
        Lifecycle.CurrentApplication = app;
        Loading = null;
        Context.Trace("应用程序容器初始化完毕");
    }

    private static void _Stop()
    {
        var app = Lifecycle.CurrentApplication;
        var dispatcher = app.Dispatcher;
        if (Lifecycle.IsForceShutdown)
        {
            Context.Warn("已指定强制关闭，跳过 WPF 标准关闭流程");
            return;
        }
        if (dispatcher is null || dispatcher.HasShutdownFinished) return;
        using var exited = new ManualResetEventSlim();
        dispatcher.BeginInvoke(DispatcherPriority.Send, () =>
        {
            app.Exit += Exited;
            if (dispatcher.HasShutdownStarted) return;
            Context.Debug("发起 WPF 退出流程");
            app.Shutdown();
        });
        try
        {
            Context.Debug("正在等待应用程序容器退出");
            var result = exited.Wait(5000);
            if (result) Context.Trace("应用程序容器已退出");
            else Context.Warn("应用程序容器退出超时，停止等待");
        }
        finally
        {
            dispatcher.BeginInvoke(DispatcherPriority.Send, () => app.Exit -= Exited);
        }
        return;

        void Exited(object? sender, EventArgs e)
        {
            // ReSharper disable once AccessToDisposedClosure
            exited.Set();
        }
    }

    // Lifecycle entry points. Keep startup and shutdown order explicit.
    public string Identifier => "application";
    public string Name => "应用程序";
    public bool SupportAsync => false;

    private static LifecycleContext Context { get => field ?? throw new InvalidOperationException("Not initialized"); set; } = null!;
    public ApplicationService() { Context = Lifecycle.GetContext(this); }

    public Task StopAsync()
    {
        _Stop();
        return Task.CompletedTask;
    }

    public Task StartAsync()
    {
        _Start();
        return Task.CompletedTask;
    }
}
