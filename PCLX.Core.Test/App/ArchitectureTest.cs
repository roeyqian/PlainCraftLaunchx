using System;
using System.Linq;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCLX.Core.App;
using PCLX.Interface.UI.Controls;

namespace PCLX.Core.Test.App;

[TestClass]
public sealed class ArchitectureTest
{
    [TestMethod]
    public void ProductionAssembliesFollowTheDependencyDirection()
    {
        var core = typeof(Basics).Assembly;
        var game = typeof(PCL.McInstance).Assembly;
        var view = typeof(BlurBorder).Assembly;
        var app = typeof(PCLX.App.ServiceComposition).Assembly;
        Assert.AreEqual("PCLX.Core", core.GetName().Name);
        Assert.AreEqual("PCLX.Minecraft", game.GetName().Name);
        Assert.AreEqual("PCLX.Interface", view.GetName().Name);
        Assert.AreEqual("Plain Craft Launchx", app.GetName().Name);
        foreach (var (assembly, allowed) in new[] {
                     (core, Array.Empty<string>()),
                     (game, new[] { "PCLX.Core" }),
                     (view, new[] { "PCLX.Core", "PCLX.Minecraft" }),
                     (app, new[] { "PCLX.Core", "PCLX.Minecraft", "PCLX.Interface" }) })
        {
            var references = assembly.GetReferencedAssemblies().Select(reference => reference.Name!)
                .Where(name => name.StartsWith("PCLX.", StringComparison.Ordinal) || name == "Plain Craft Launchx").ToArray();
            CollectionAssert.AreEquivalent(allowed, references, assembly.FullName);
        }
        Assert.AreEqual(core, typeof(PCL.ModLoader).Assembly);
        Assert.AreEqual(core, typeof(PCL.Network.Requester).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModDownload).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModJava).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModComp).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModCompDependency).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModLocalComp).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModJarInJar).Assembly);
        Assert.AreEqual(game, typeof(PCL.ComponentCatalog).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModLaunch).Assembly);
        Assert.AreEqual(game, typeof(PCL.ModWatcher).Assembly);
        Assert.AreEqual(game, typeof(PCL.McLogFilter).Assembly);
        Assert.AreEqual(game, typeof(PCLX.Minecraft.Launch.GameLaunchSession).Assembly);
        Assert.AreEqual(game, typeof(PCLX.Minecraft.Launch.GameLaunchUiCallbacks).Assembly);
        Assert.AreEqual(game, typeof(PCLX.Minecraft.Install.GameInstaller).Assembly);
        Assert.AreEqual(game, typeof(PCLX.Minecraft.Install.ModpackInstaller).Assembly);
        Assert.AreEqual(game, typeof(PCLX.Minecraft.Install.McInstallRequest).Assembly);
        Assert.AreEqual(view, typeof(PCL.CompPresentation).Assembly);
        Assert.AreEqual(view, typeof(PCL.LaunchPresentation).Assembly);
        Assert.AreEqual(view, typeof(PCL.GameUpdatePresenter).Assembly);
    }

    [STATestMethod]
    public void InterfaceResourcesLoadFromTheirOwnAssembly()
    {
        _ = System.IO.Packaging.PackUriHelper.Create(new Uri("application:///"));
        var resources = (ResourceDictionary)System.Windows.Application.LoadComponent(
            new Uri("/PCLX.Interface;component/Resources/ApplicationResources.xaml", UriKind.Relative));
        Assert.IsNotNull(resources["ColorBrush1"]);
        Assert.IsNotNull(resources["LaunchFontFamily"]);
        using var image = PCLX.Core.Utils.CompatibilityRuntime.GetResourceStream("Images/icon.ico");
        Assert.IsTrue(image.Length > 0);
        using var helper = PCLX.Core.Utils.CompatibilityRuntime.GetResourceStream("Resources/java-wrapper.jar");
        Assert.IsTrue(helper.Length > 0);
        using var notice = HostResources.OpenEmbedded!("PCL.Notices.Apache.txt");
        Assert.IsNotNull(notice);
    }
}
