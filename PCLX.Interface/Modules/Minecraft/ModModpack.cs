using PCLX.Core.App.Localization;
using PCLX.Core.Utils;
using PCLX.Interface.UI;
using PCLX.Minecraft.Install;
using static PCL.ModLoader;

namespace PCL;

/// <summary>
/// UI adapter for modpack installation; delegates archive parsing and installation pipelines to <see cref="ModpackInstaller"/>.
/// </summary>
public static class ModModpack
{
    private static bool _callbacksWired;

    private static void EnsureCallbacksWired()
    {
        if (_callbacksWired) return;
        _callbacksWired = true;
        ModpackInstaller.Callbacks = new ModpackInstallCallbacks
        {
            PromptInstanceName = (prompt, validator) => ModMain.MyMsgBoxInput(prompt, "", "", [validator]),
            SelectTargetFolder = title => SystemDialogs.SelectFolder(title),
            NotifyTaskStarted = () => ModMain.frmMain.BtnExtraDownload.ShowRefresh(),
            NotifyTaskRipple = () => ModMain.frmMain.BtnExtraDownload.Ribble(),
            NavigateToTaskManager = () => ModBase.RunInUi(() => ModMain.frmMain.PageChange(FormMain.PageType.TaskManager)),
            NavigateToInstanceSelect = () => ModBase.RunInUi(() => ModMain.frmMain.PageChange(FormMain.PageType.InstanceSelect)),
            AddGameFolder = (folder, name, showHint) => PageSelectLeft.AddFolder(folder, name, showHint),
            ExitLauncher = () => ModMain.frmMain.EndProgram(false)
        };
    }

    public static void ModpackInstall()
    {
        EnsureCallbacksWired();
        var file = SystemDialogs.SelectFile(Lang.Text("Minecraft.Download.Modpack.FileDialog.Filter"),
            Lang.Text("Minecraft.Download.Modpack.FileDialog.Title"));
        if (string.IsNullOrEmpty(file))
            return;
        ModBase.RunInThread(() =>
        {
            try
            {
                ModpackInstall(file);
            }
            catch (CancelledException)
            {
            }
            catch (Exception ex)
            {
                ModBase.Log(
                    ex,
                    "手动安装整合包失败",
                    ModBase.LogLevel.Msgbox,
                    userSummary: Lang.Text("Minecraft.Download.Modpack.Error.OperationFailed"));
            }
        });
    }

    public static LoaderCombo<string> ModpackInstall(string file, string? instanceName = null, string? logo = null,
        string? resourceId = null, bool isOnlineInstall = false)
    {
        EnsureCallbacksWired();
        return ModpackInstaller.ModpackInstall(file, instanceName, logo, resourceId, isOnlineInstall);
    }
}
