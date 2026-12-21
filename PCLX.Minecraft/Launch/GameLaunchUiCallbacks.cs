using System.Windows;
using PCL;
using PCLX.Core.App;
using PCLX.Minecraft.IdentityModel;
using PCLX.Minecraft.IdentityModel.OAuth;
using PCLX.Minecraft.Profile.Authentication;

namespace PCLX.Minecraft.Launch;

/// <summary>
/// UI callbacks supplied by the presentation layer so launch coordination in <see cref="PCL.ModLaunch"/>
/// never references WPF windows, pages, or controls directly.
/// </summary>
public sealed class GameLaunchUiCallbacks
{
    public Func<bool>? IsOnUiThread { get; init; }
    public Action<Action>? RunOnUi { get; init; }
    public Action<Action>? RunOnUiWait { get; init; }
    public Action? OnLaunchPrepared { get; init; }
    public Action<string>? OnLaunchLogAppended { get; init; }
    public Action? OnLaunchStateFinished { get; init; }
    public Action? OnLaunchLogCleared { get; init; }
    public Action? OnLaunchEnterLaunchingView { get; init; }
    public Action? OnLaunchingRefresh { get; init; }
    public Action? OnLoginRefreshed { get; init; }
    public Func<string>? ValidateProfile { get; init; }
    public Func<ModLaunch.McLoginData>? GetLoginData { get; init; }
    public Func<DeviceCodeAuthenticationContext, CancellationToken, Task<AuthorizeResult?>>? ShowDeviceCodeLoginAsync { get; init; }
    public Func<IdentityModelAuthenticationException, bool>? HandleMicrosoftAuthError { get; init; }
    public Func<IReadOnlyList<AuthenticationCandidate>, AuthenticationCandidate?>? SelectAuthProfile { get; init; }
    public Action<string, bool>? SetGpuPreference { get; init; }
    public Func<McInstance, bool, double>? GetRamGb { get; init; }
    public Func<McInstance, bool, double?>? GetInitialRamGb { get; init; }
    public Func<Size>? GetLauncherPixelSize { get; init; }
    public Func<int>? GetDpi { get; init; }
    public Action<ModWatcher.Watcher>? ShowRealTimeLog { get; init; }
    public Action<LauncherVisibility>? OnLaunchEndedUi { get; init; }
    public Action<string>? OpenWebsite { get; init; }
}
