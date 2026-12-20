using System;
using System.Linq;

namespace PCLX.Core.App.IoC;

/// <summary>
/// 显式注册的生命周期服务，按启动状态分组并按优先级降序排列。新增服务时在对应状态的数组中注册。
/// </summary>
public static class LifecycleServiceTypes
{
    private static readonly System.Collections.Generic.List<Type> AdditionalServices = [];
    private static readonly object RegistrationLock = new();

    // Called by the application composition root before lifecycle initialization.
    public static void Register(params Type[] services)
    {
        foreach (var type in services)
        {
            if (!typeof(ILifecycleService).IsAssignableFrom(type) ||
                !System.Reflection.CustomAttributeExtensions.IsDefined(type, typeof(LifecycleServiceAttribute)))
                throw new ArgumentException($"Invalid lifecycle service: {type}", nameof(services));
            lock (RegistrationLock)
                if (!AdditionalServices.Contains(type)) AdditionalServices.Add(type);
        }
    }

    private static Type[] Merge(Type[] defaults, LifecycleState state)
    {
        lock (RegistrationLock)
            return AdditionalServices.Where(type => System.Reflection.CustomAttributeExtensions
            .GetCustomAttribute<LifecycleServiceAttribute>(type)!.StartState == state)
        .Concat(defaults)
        .Distinct()
        .OrderByDescending(type => System.Reflection.CustomAttributeExtensions
            .GetCustomAttribute<LifecycleServiceAttribute>(type)!.Priority)
        .ToArray();
    }

    public static Type[] BeforeLoading => Merge(_BeforeLoading, LifecycleState.BeforeLoading);
    public static Type[] Loaded => Merge(_Loaded, LifecycleState.Loaded);
    public static Type[] Loading => Merge(_Loading, LifecycleState.Loading);
    public static Type[] Running => Merge(_Running, LifecycleState.Running);
    public static Type[] WindowCreating => Merge(_WindowCreating, LifecycleState.WindowCreating);

    /// <summary>
    /// BeforeLoading 状态的生命周期服务类型
    /// </summary>
    private static readonly Type[] _BeforeLoading = [
        typeof(PCLX.Core.App.IoC.Lifecycle), // Priority: 2147483647
        typeof(PCLX.Core.App.EventBus.EventBusService), // Priority: 0
        typeof(PCLX.Core.App.Essentials.ApplicationService), // Priority: -2147483648
    ];

    /// <summary>
    /// Loaded 状态的生命周期服务类型
    /// </summary>
    private static readonly Type[] _Loaded = [
        typeof(PCLX.Core.App.Localization.LocalizationService), // Priority: 114514
    ];

    /// <summary>
    /// Loading 状态的生命周期服务类型
    /// </summary>
    private static readonly Type[] _Loading = [
        typeof(PCLX.Core.Logging.LogService), // Priority: 2147483647
        typeof(PCLX.Core.App.Configuration.ConfigService), // Priority: 1919810
        typeof(PCLX.Core.IO.Storage.Cache.CacheServiceManager), // Priority: 500
        typeof(PCLX.Core.App.Database.DatabaseService), // Priority: 0
        typeof(PCLX.Core.IO.Net.NetworkService), // Priority: 0
    ];

    /// <summary>
    /// Running 状态的生命周期服务类型
    /// </summary>
    private static readonly Type[] _Running = [
        typeof(PCLX.Core.App.Tools.DependencyCheckService), // Priority: 0
    ];

    /// <summary>
    /// WindowCreating 状态的生命周期服务类型
    /// </summary>
    private static readonly Type[] _WindowCreating = [
        typeof(PCLX.Core.App.Essentials.MainWindowService), // Priority: 2147483647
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
