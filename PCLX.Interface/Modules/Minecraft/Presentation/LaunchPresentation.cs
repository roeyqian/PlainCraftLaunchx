using System.Windows;
using System.Windows.Media;
using PCLX.Core.App;
using PCLX.Core.App.Localization;
using PCLX.Core.Logging;
using PCLX.Core.Utils;
using PCLX.Minecraft.Launch;
using PCLX.Minecraft.Profile.Authentication;

namespace PCL;

/// <summary>
/// Presentation registration for <see cref="ModLaunch"/> and <see cref="ModWatcher"/>.
/// Connects launch coordination and game process lifecycle events to WPF pages, media, and crash UI.
/// </summary>
public static class LaunchPresentation
{
    private static bool _registered;

    public static void Register()
    {
        if (_registered) return;
        _registered = true;

        ModLaunch.UiCallbacks = new GameLaunchUiCallbacks
        {
            IsOnUiThread = () => ModBase.RunInUi(),
            RunOnUi = action => ModBase.RunInUi(action),
            RunOnUiWait = action => ModBase.RunInUiWait(action),
            OnLaunchPrepared = () =>
            {
                ModMain.frmLaunchLeft.RefreshButtonsUI();
                ModMain.frmLaunchLeft.RefreshPage(false);
                ModMain.frmMain.AprilGiveup();
                ModMain.frmMain.pageStack =
                    ModMain.frmMain.pageStack.Where(p => p.page != FormMain.PageType.InstanceSelect).ToList();
            },
            OnLaunchLogAppended = text => ModBase.RunInUi(() =>
                ModMain.frmLaunchRight.LabLog.Text += "\r\n" + "[" + TimeUtils.GetTimeNow() + "] " + text),
            OnLaunchStateFinished = () => ModMain.frmLaunchLeft.PageChangeToLogin(),
            OnLaunchLogCleared = () => ModMain.frmLaunchRight.LabLog.Text = "",
            OnLaunchEnterLaunchingView = () => ModBase.RunInUiWait(ModMain.frmLaunchLeft.PageChangeToLaunching),
            OnLaunchingRefresh = () => ModMain.frmLaunchLeft.Dispatcher.Invoke(ModMain.frmLaunchLeft.LaunchingRefresh),
            OnLoginRefreshed = () => ModBase.RunInUi(() => ModMain.frmLaunchLeft.RefreshPage(false)),
            ValidateProfile = () =>
            {
                var result = "";
                ModBase.RunInUiWait(() => result = ProfileUi.IsProfileValid());
                return result;
            },
            GetLoginData = () => ProfileUi.GetLoginData(),
            ShowDeviceCodeLoginAsync = ProfileUi.ShowDeviceCodeLoginAsync,
            HandleMicrosoftAuthError = ex =>
                ProfileUi.HandleMicrosoftXstsError(ex) ||
                ProfileUi.HandleMicrosoftNotOwnedError(ex) ||
                ProfileUi.HandleMicrosoftCreateProfileError(ex),
            SelectAuthProfile = candidates =>
            {
                if (candidates.Count == 0) return null;
                if (candidates.Count == 1) return candidates[0];
                AuthenticationCandidate? selected = null;
                ModBase.RunInUiWait(() =>
                {
                    var controls = candidates.Select(item => (IMyRadio)new MyRadioBox { Text = item.Name }).ToList();
                    var index = ModMain.MyMsgBoxSelect(controls, Lang.Text("Minecraft.Launch.Login.Auth.SelectProfile"));
                    if (index is >= 0 and < 100000) selected = candidates[index.Value];
                });
                return selected;
            },
            SetGpuPreference = ModMain.SetGPUPreference,
            GetRamGb = (instance, is32Bit) => PageInstanceSetup.GetRam(instance, is32Bit),
            GetInitialRamGb = (instance, is32Bit) => PageInstanceSetup.GetInitialRam(instance, is32Bit),
            GetLauncherPixelSize = () => ModBase.RunInUiWait(() => new Size(
                ModBase.GetPixelSize(ModMain.frmMain.PanForm.ActualWidth),
                ModBase.GetPixelSize(ModMain.frmMain.PanForm.ActualHeight))),
            GetDpi = () => ModBase.dpi,
            ShowRealTimeLog = watcher =>
            {
                if (ModMain.frmLogLeft is null)
                    ModBase.RunInUiWait(() => ModMain.frmLogLeft = new PageLogLeft());
                if (ModMain.frmLogRight is null)
                    ModBase.RunInUiWait(() =>
                    {
                        ModAnimation.AniControlEnabled += 1;
                        ModMain.frmLogRight = new PageLogRight();
                        ModAnimation.AniControlEnabled -= 1;
                    });
                ModMain.frmLogLeft.Add(watcher);
            },
            OnLaunchEndedUi = visibility =>
            {
                if (Config.Preference.Music.StopInGame)
                    ModBase.RunInUi(() =>
                    {
                        if (ModMusic.MusicPause()) ModBase.Log("[Music] 已根据设置，在启动后暂停音乐播放");
                    });
                else if (Config.Preference.Music.StartInGame)
                    ModBase.RunInUi(() =>
                    {
                        if (ModMusic.MusicResume()) ModBase.Log("[Music] 已根据设置，在启动后开始音乐播放");
                    });
                ModVideoBack.IsGaming = true;
                ModVideoBack.VideoPause();
                switch (visibility)
                {
                    case LauncherVisibility.ExitImmediately:
                        ModLaunch.McLaunchLog("已根据设置，在启动后关闭启动器");
                        ModBase.RunInUi(() => ModMain.frmMain.EndProgram(false));
                        break;
                    case LauncherVisibility.HideAndExit:
                    case LauncherVisibility.HideAndReopen:
                        ModLaunch.McLaunchLog("已根据设置，在启动后隐藏启动器");
                        ModBase.RunInUi(() => ModMain.frmMain.Hidden = true);
                        break;
                    case LauncherVisibility.MinimizeAndReopen:
                        ModLaunch.McLaunchLog("已根据设置，在启动后最小化启动器");
                        ModBase.RunInUi(() => ModMain.frmMain.WindowState = WindowState.Minimized);
                        break;
                }
            },
            OpenWebsite = ModBase.OpenWebsite
        };

        ModWatcher.GameRunningStarted += () => ModMain.frmMain.BtnExtraShutdown.ShowRefresh();
        ModWatcher.GameRunningStopped += triggerLauncherShutdown =>
        {
            ModMain.frmMain.BtnExtraShutdown.ShowRefresh();
            if (Config.Preference.Music.StopInGame)
                ModBase.RunInUi(() =>
                {
                    if (ModMusic.MusicResume()) ModBase.Log("[Music] 已根据设置，在结束后开始音乐播放");
                });
            else if (Config.Preference.Music.StartInGame)
                ModBase.RunInUi(() =>
                {
                    if (ModMusic.MusicPause()) ModBase.Log("[Music] 已根据设置，在结束后暂停音乐播放");
                });
            ModVideoBack.IsGaming = false;
            ModVideoBack.VideoPlay();
            switch (Config.Launch.LauncherVisibility)
            {
                case LauncherVisibility.HideAndExit:
                    if (triggerLauncherShutdown)
                        ModBase.RunInUi(() => ModMain.frmMain.EndProgram(false));
                    else
                        ModBase.RunInUi(() => ModMain.frmMain.Hidden = false);
                    break;
                case LauncherVisibility.HideAndReopen:
                    ModBase.RunInUi(() => ModMain.frmMain.Hidden = false);
                    break;
            }
        };

        ModWatcher.CrashAnalysisHandler = (pid, version, latestLogs, watcherLog) =>
        {
            ModBase.FeedbackInfo();
            ModBase.RunInNewThread(() =>
            {
                try
                {
                    Thread.Sleep(2000);
                    watcherLog(Lang.Text("Watcher.Crash.AnalysisStart"));
                    var analyzer = new CrashAnalyzer(pid);
                    analyzer.Collect(version.PathIndie, latestLogs);
                    analyzer.Prepare();
                    analyzer.Analyze(version);
                    analyzer.Output(
                        false,
                        [
                            version.PathInstance + version.Name + ".json",
                            LogWrapper.CurrentLogger.CurrentLogFiles.Last(),
                            ModBase.exePath + @"PCLX\LatestLaunch.bat"
                        ]);
                }
                catch (Exception ex)
                {
                    ModBase.Log(
                        ex,
                        "崩溃分析失败",
                        ModBase.LogLevel.Feedback,
                        userSummary: Lang.Text("Crash.Analysis.Error.Failed"));
                }
            }, "Crash Analyzer");
        };

        ModWatcher.LogBrushResolver = level =>
        {
            var key = level switch
            {
                ModWatcher.GameLogLevel.Debug => "ColorBrushDebug",
                ModWatcher.GameLogLevel.Info => "ColorBrush1",
                ModWatcher.GameLogLevel.Warn => "ColorBrushWarn",
                ModWatcher.GameLogLevel.Error => "ColorBrushRedLight",
                ModWatcher.GameLogLevel.Fatal => "ColorBrushRedDark",
                _ => "ColorBrush1"
            };
            return (SolidColorBrush)System.Windows.Application.Current.Resources[key];
        };
    }
}
