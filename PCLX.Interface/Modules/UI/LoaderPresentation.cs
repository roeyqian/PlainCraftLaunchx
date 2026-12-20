using System.Windows.Shell;

namespace PCL;

public static class LoaderPresentation
{
    public static void Register()
    {
        UpdateManager.OnlineInfoRequested -= AnnouncementService.Load;
        UpdateManager.OnlineInfoRequested += AnnouncementService.Load;
        ModInstanceList.InstanceChanged -= OnInstanceChanged;
        ModInstanceList.InstanceChanged += OnInstanceChanged;
        ModLoader.TaskAdded -= OnTaskAdded;
        ModLoader.TaskAdded += OnTaskAdded;
        ModLoader.TaskRemoved -= OnTaskRemoved;
        ModLoader.TaskRemoved += OnTaskRemoved;
        ModLoader.TaskbarProgressChanged -= OnProgress;
        ModLoader.TaskbarProgressChanged += OnProgress;
        ModLoader.RefreshRequested -= OnRefresh;
        ModLoader.RefreshRequested += OnRefresh;
    }

    private static void OnInstanceChanged() => PageDownloadCompDetail.cachedFolder.Clear();
    private static void OnTaskAdded(ModLoader.LoaderBase loader) => ModMain.frmSpeedLeft?.TaskRemove(loader);
    private static void OnTaskRemoved(ModLoader.LoaderBase loader) => ModMain.frmSpeedLeft?.TaskRefresh(loader);
    private static void OnRefresh() => ModBase.RunInUi(() => ModMain.frmMain?.BtnExtraDownload.ShowRefresh());
    private static void OnProgress(double progress, TaskbarItemProgressState state) => ModBase.RunInUi(() =>
    {
        var window = ModMain.frmMain;
        if (window is null) return;
        window.BtnExtraDownload.Progress = progress;
        window.TaskbarItemInfo.ProgressValue = progress;
        window.TaskbarItemInfo.ProgressState = state;
        window.BtnExtraDownload.ShowRefresh();
    });
}
