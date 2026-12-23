using PCLX.Core.App.Configuration.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCLX.Core.App.Configuration;
using PCLX.Interface.UI.Theme;

namespace PCLX.Core.Test.App.Configuration;

[TestClass]
public class ConfigRegistrationTest
{
    private static ConfigItem[] CreateCatalog() => (ConfigItem[])typeof(ConfigService)
        .GetMethod("_CreateConfigItems", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, null)!;

    [TestMethod]
    public void CatalogPreservesKeysDefaultsAndStorageSources()
    {
        var items = CreateCatalog();
        Assert.HasCount(225, items);
        Assert.HasCount(items.Length, items.Select(item => item.Key).Distinct().ToArray());
        var byKey = items.ToDictionary(item => item.Key);

        static void Check<T>(Dictionary<string, ConfigItem> catalog, string key, T value, ConfigSource source)
        {
            var item = (ConfigItem<T>)catalog[key];
            Assert.AreEqual(value, item.DefaultValue, key);
            Assert.AreEqual(source, item.Source, key);
        }

        Assert.IsFalse(byKey.ContainsKey("SystemTelemetry"));
        Check(byKey, "LaunchArgumentInfo", "PCLX", ConfigSource.Local);
        Check(byKey, "SystemMaxLog", 13, ConfigSource.Shared);
        Check(byKey, "UiAniFPS", 59, ConfigSource.Shared);
        Check(byKey, "FileVersion", 1, ConfigSource.Shared);
        Check(byKey, "LocalFileVersion", 1, ConfigSource.Local);
        Check(byKey, "Profile", "{\"lastUsed\":-1,\"profiles\":[]}", ConfigSource.SharedEncrypt);
        // Sources inherited from the former group declarations must remain local/instance-specific.
        Check(byKey, "UiLanguage", "auto", ConfigSource.Local);
        Check(byKey, "VersionServerAuthServer", "", ConfigSource.GameInstance);
        Check(byKey, "VersionServerLoginLock", false, ConfigSource.GameInstance);
    }

    [TestMethod]
    public void MutableDefaultsBelongToTheirOwnCatalog()
    {
        var first = CreateCatalog().ToDictionary(item => item.Key);
        var second = CreateCatalog().ToDictionary(item => item.Key);
        var variables = ((ConfigItem<Dictionary<string, string>>)first["CustomVariables"]).DefaultValue;
        variables["test"] = "value";
        Assert.IsFalse(((ConfigItem<Dictionary<string, string>>)second["CustomVariables"]).DefaultValue.ContainsKey("test"));
        Assert.AreNotSame(((ConfigItem<ToneProfileConfig>)first["UiToneProfiles"]).DefaultValue,
            ((ConfigItem<ToneProfileConfig>)second["UiToneProfiles"]).DefaultValue);
    }

    private sealed class TestScope(string key, bool succeeds = true) : IConfigScope
    {
        public int ResetCount { get; private set; }
        public int DefaultCheckCount { get; private set; }
        public object? LastArgument { get; private set; }
        public IEnumerable<string> CheckScope(IReadOnlySet<string> keys) => keys.Contains(key) ? [key] : [];
        public bool Reset(object? argument = null)
        {
            LastArgument = argument;
            ResetCount++;
            return succeeds;
        }
        public bool IsDefault(object? argument = null)
        {
            LastArgument = argument;
            DefaultCheckCount++;
            return succeeds;
        }
    }

    private sealed class TestGroup : ConfigGroup
    {
        public TestGroup(params IConfigScope[] children) { Scopes = children; }
    }

    [TestMethod]
    public void NestedGroupsVisitAllChildrenAndForwardArguments()
    {
        var failed = new TestScope("failed", false);
        var passed = new TestScope("passed");
        var nested = new TestGroup(passed);
        var group = new TestGroup(failed, nested);
        CollectionAssert.AreEqual(new[] { "passed" }, group.CheckScope(new HashSet<string> { "passed", "other" }).ToArray());

        var argument = new object();
        Assert.IsFalse(group.Reset(argument));
        Assert.AreEqual(1, failed.ResetCount);
        Assert.AreEqual(1, passed.ResetCount);
        Assert.IsFalse(group.IsDefault(argument));
        Assert.AreEqual(1, failed.DefaultCheckCount);
        Assert.AreEqual(1, passed.DefaultCheckCount);
        Assert.AreSame(argument, passed.LastArgument);
        Assert.IsTrue(new TestGroup().Reset());
        Assert.IsTrue(new TestGroup().IsDefault());
    }
}
