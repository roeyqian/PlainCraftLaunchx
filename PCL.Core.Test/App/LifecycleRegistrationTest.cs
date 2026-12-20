using System;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.App.Essentials;
using PCL.Core.App.IoC;
using PCL.Core.Logging;

namespace PCL.Core.Test.App;

[TestClass]
public class LifecycleRegistrationTest
{
    [TestMethod]
    public void EveryDeclaredServiceIsRegisteredOnceWithDescendingPriority()
    {
        var declared = typeof(Lifecycle).Assembly.GetTypes()
            .Where(type => type.GetCustomAttribute<LifecycleServiceAttribute>() is not null).ToArray();
        var states = LifecycleServiceTypes.GetAllServiceTypes();
        var registered = states.Values.SelectMany(types => types).ToArray();
        CollectionAssert.AreEquivalent(declared, registered);
        Assert.HasCount(registered.Length, registered.Distinct().ToArray());

        foreach (var (state, types) in states)
        {
            var previousPriority = int.MaxValue;
            foreach (var type in types)
            {
                var registration = type.GetCustomAttribute<LifecycleServiceAttribute>()!;
                Assert.IsTrue(typeof(ILifecycleService).IsAssignableFrom(type), type.FullName);
                Assert.AreEqual(state, registration.StartState, type.FullName);
                Assert.IsTrue(registration.Priority <= previousPriority, type.FullName);
                previousPriority = registration.Priority;
            }
            CollectionAssert.AreEqual(types, LifecycleServiceTypes.GetServiceTypes(state));
        }
        Assert.AreEqual((states.Count, registered.Length), LifecycleServiceTypes.GetStatistics());
        Assert.IsEmpty(LifecycleServiceTypes.GetServiceTypes((LifecycleState)(-1)));
    }

    [TestMethod]
    public void EssentialServiceOrderingRemainsStable()
    {
        Assert.AreEqual(typeof(StartupService), LifecycleServiceTypes.BeforeLoading[0]);
        Assert.AreEqual(typeof(Lifecycle), LifecycleServiceTypes.BeforeLoading[1]);
        Assert.AreEqual(typeof(ApplicationService), LifecycleServiceTypes.BeforeLoading[^1]);
        Assert.AreEqual(typeof(LogService), LifecycleServiceTypes.Loading[0]);
        Assert.AreEqual(typeof(PCL.Core.App.Configuration.ConfigService), LifecycleServiceTypes.Loading[1]);
    }
}
