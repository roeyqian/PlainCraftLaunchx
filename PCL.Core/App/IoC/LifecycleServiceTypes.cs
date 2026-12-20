using System;
using System.Linq;

namespace PCL.Core.App.IoC;

/// <summary>
/// 显式注册的生命周期服务，按启动状态分组并按优先级降序排列。新增服务时在对应状态的数组中注册。
/// </summary>
public static class LifecycleServiceTypes
{
    /// <summary>
    /// BeforeLoading 状态的生命周期服务类型
    /// </summary>
    public static readonly Type[] BeforeLoading = [
        typeof(PCL.Core.App.Essentials.StartupService), // Priority: 2147483647
        typeof(PCL.Core.App.IoC.Lifecycle), // Priority: 2147483647
        typeof(PCL.Core.App.EventBus.EventBusService), // Priority: 0
        typeof(PCL.Core.App.Essentials.PromoteService), // Priority: -10
        typeof(PCL.Core.App.Essentials.SingleInstanceService), // Priority: -2134567890
        typeof(PCL.Core.App.Essentials.ApplicationService), // Priority: -2147483648
    ];

    /// <summary>
    /// Loaded 状态的生命周期服务类型
    /// </summary>
    public static readonly Type[] Loaded = [
        typeof(PCL.Core.App.Localization.LocalizationService), // Priority: 114514
        typeof(PCL.Core.App.Essentials.RpcService), // Priority: 0
        typeof(PCL.Core.Minecraft.JavaService), // Priority: 0
        typeof(PCL.Core.Minecraft.Profile.ProfileService), // Priority: 0
    ];

    /// <summary>
    /// Loading 状态的生命周期服务类型
    /// </summary>
    public static readonly Type[] Loading = [
        typeof(PCL.Core.Logging.LogService), // Priority: 2147483647
        typeof(PCL.Core.App.Configuration.ConfigService), // Priority: 1919810
        typeof(PCL.Core.IO.Storage.Cache.CacheServiceManager), // Priority: 500
        typeof(PCL.Core.App.Database.DatabaseService), // Priority: 0
        typeof(PCL.Core.IO.Net.NetworkService), // Priority: 0
    ];

    /// <summary>
    /// Running 状态的生命周期服务类型
    /// </summary>
    public static readonly Type[] Running = [
        typeof(PCL.Core.App.Essentials.TelemetryService), // Priority: 0
        typeof(PCL.Core.App.Tools.DependencyCheckService), // Priority: 0
    ];

    /// <summary>
    /// WindowCreating 状态的生命周期服务类型
    /// </summary>
    public static readonly Type[] WindowCreating = [
        typeof(PCL.Core.App.Essentials.MainWindowService), // Priority: 2147483647
        typeof(PCL.Core.UI.Animation.Core.AnimationService), // Priority: 0
        typeof(PCL.Core.UI.Theme.ThemeService), // Priority: 0
    ];

    /// <summary>
    /// 获取指定生命周期状态的所有服务类型
    /// </summary>
    /// <param name="state">生命周期状态</param>
    /// <returns>该状态下的所有服务类型数组</returns>
    public static Type[] GetServiceTypes(LifecycleState state) => state switch
    {
        LifecycleState.BeforeLoading => BeforeLoading,
        LifecycleState.Loaded => Loaded,
        LifecycleState.Loading => Loading,
        LifecycleState.Running => Running,
        LifecycleState.WindowCreating => WindowCreating,
        _ => []
    };

    /// <summary>
    /// 获取所有生命周期服务类型的状态映射
    /// </summary>
    /// <returns>状态到类型数组的字典</returns>
    public static System.Collections.Generic.Dictionary<LifecycleState, Type[]> GetAllServiceTypes() => new()
    {
        [LifecycleState.BeforeLoading] = BeforeLoading,
        [LifecycleState.Loaded] = Loaded,
        [LifecycleState.Loading] = Loading,
        [LifecycleState.Running] = Running,
        [LifecycleState.WindowCreating] = WindowCreating,
    };

    /// <summary>
    /// 获取生命周期服务的统计信息
    /// </summary>
    /// <returns>包含状态数量和总服务数量的统计信息</returns>
    public static (int StateCount, int TotalServices) GetStatistics()
    {
        var states = GetAllServiceTypes();
        return (states.Count, states.Values.Sum(types => types.Length));
    }
}
