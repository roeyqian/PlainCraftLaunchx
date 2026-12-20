using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCLX.Core.App.Configuration.Storage;

namespace PCLX.Core.Test.Configuration;

[TestClass]
public class YamlFileProviderTest
{
    public TestContext TestContext { get; set; } = null!;
    private string _directory = null!;

    [TestInitialize]
    public void Setup()
    {
        _directory = Path.Combine(TestContext.TestRunDirectory!, "YamlConfig_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
    }

    [TestCleanup]
    public void Cleanup() => Directory.Delete(_directory, true);

    [TestMethod]
    public void MissingYamlDoesNotImportLegacyFiles()
    {
        var path = Path.Combine(_directory, "config.v1.yml");
        var jsonPath = Path.Combine(_directory, "config.v1.json");
        var iniPath = Path.Combine(_directory, "setup.ini");
        const string json = "{\"OldSetting\":true}";
        const string ini = "OldSetting:true";
        File.WriteAllText(jsonPath, json);
        File.WriteAllText(iniPath, ini);

        var provider = new YamlFileProvider(path);

        Assert.IsFalse(provider.Exists("OldSetting"));
        Assert.IsFalse(File.Exists(path));
        provider.Set("CurrentSetting", true);
        provider.Sync();
        var reloaded = new YamlFileProvider(path);
        Assert.IsTrue(reloaded.Get<bool>("CurrentSetting"));
        Assert.IsFalse(reloaded.Exists("OldSetting"));
        Assert.AreEqual(json, File.ReadAllText(jsonPath));
        Assert.AreEqual(ini, File.ReadAllText(iniPath));
    }

    [TestMethod]
    public void ExistingYamlLoadsCurrentSettings()
    {
        var path = Path.Combine(_directory, "config.v1.yml");
        File.WriteAllText(path, "Enabled: true\nCount: 42\n");
        File.WriteAllText(Path.Combine(_directory, "config.v1.json"), "{\"Count\":7}");

        var provider = new YamlFileProvider(path);

        Assert.IsTrue(provider.Get<bool>("Enabled"));
        Assert.AreEqual(42, provider.Get<int>("Count"));
    }

    [TestMethod]
    public void InvalidYamlDoesNotFallBackToLegacyJson()
    {
        var path = Path.Combine(_directory, "config.v1.yml");
        File.WriteAllText(path, "- invalid-root");
        File.WriteAllText(Path.Combine(_directory, "config.v1.json"), "{\"Enabled\":true}");

        Assert.ThrowsExactly<ConfigFileInitException>(() => new YamlFileProvider(path));
        Assert.AreEqual("- invalid-root", File.ReadAllText(path));
    }
}
