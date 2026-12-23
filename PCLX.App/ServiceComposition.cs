using System.IO;
using PCLX.Core.App.IoC;
using PCLX.Core.Interaction;

namespace PCLX.App;

public static class ServiceComposition
{
    public static void Register()
    {
        PCL.LoaderPresentation.Register();
        PCL.GameUpdatePresenter.Register();
        PCL.LaunchPresentation.Register();
        ApplicationResources.Register();
        LifecycleServiceTypes.Register(
            typeof(PCLX.App.Services.StartupService),
            typeof(PCLX.App.Services.PromoteService),
            typeof(PCLX.App.Services.SingleInstanceService),
            typeof(PCLX.App.Services.RpcService),

            typeof(PCLX.Minecraft.JavaService),
            typeof(PCLX.Minecraft.Profile.ProfileService),
            typeof(PCLX.Interface.UI.Animation.Core.AnimationService),
            typeof(PCLX.Interface.UI.Theme.ThemeService));
        PCLX.Minecraft.GameWorkspace.InstanceIconRoot = "pack://application:,,,/PCLX.Interface;component/Images/";
        FileDialogRequests.SaveFile = PCLX.Interface.UI.SystemDialogs.SelectSaveFile;
    }
}
