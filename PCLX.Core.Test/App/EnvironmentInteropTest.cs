using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCLX.Core.Utils.OS;

namespace PCLX.Core.Test.App;

[TestClass]
public class EnvironmentInteropTest
{
    [TestMethod]
    public void BuildSecretsResourceUsesTheExpectedFormat()
    {
        using var stream = typeof(EnvironmentInterop).Assembly.GetManifestResourceStream("PCL.BuildSecrets");
        Assert.IsNotNull(stream);
        using var reader = new BinaryReader(stream);
        var count = reader.ReadInt32();
        Assert.IsGreaterThanOrEqualTo(0, count);
        for (var i = 0; i < count; i++)
        {
            var key = reader.ReadString();
            var value = reader.ReadString();
            Assert.AreEqual(value, EnvironmentInterop.GetSecret(key, readEnv: false));
        }
        Assert.AreEqual(stream.Length, stream.Position);
        var sample = Environment.GetEnvironmentVariable("PCLX_TEST_BUILD_SECRET");
        if (Environment.GetEnvironmentVariable("PCLX_WRITE_SECRET") is not null && sample is not null)
            Assert.AreEqual(sample, EnvironmentInterop.GetSecret("TEST_BUILD_SECRET", readEnv: false));
    }

    [TestMethod]
    public void RuntimeFallbackIgnoresUpstreamVariables()
    {
        var key = "TEST_" + Guid.NewGuid().ToString("N");
        var variable = "PCL_" + key;
        try
        {
            Environment.SetEnvironmentVariable(variable, "upstream");
            Assert.IsNull(EnvironmentInterop.GetSecret(key));
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
        }
    }

    [TestMethod]
    public void RuntimeFallbackCanBeDisabledAndCachesSuccessfulReads()
    {
        var key = "TEST_" + Guid.NewGuid().ToString("N");
        var variable = "PCLX_" + key;
        try
        {
            Environment.SetEnvironmentVariable(variable, "test-value");
            Assert.IsNull(EnvironmentInterop.GetSecret(key, readEnv: false));
            Assert.AreEqual("test-value", EnvironmentInterop.GetSecret(key));
            Environment.SetEnvironmentVariable(variable, null);
            Assert.AreEqual("test-value", EnvironmentInterop.GetSecret(key, readEnv: false));
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
        }
    }

    [TestMethod]
    public void DebugOnlyFallbackFollowsTheBuildConfiguration()
    {
        var key = "TEST_" + Guid.NewGuid().ToString("N");
        var variable = "PCLX_" + key;
        try
        {
            Environment.SetEnvironmentVariable(variable, "debug-only");
#if DEBUG
            Assert.AreEqual("debug-only", EnvironmentInterop.GetSecret(key, readEnvDebugOnly: true));
#else
            Assert.IsNull(EnvironmentInterop.GetSecret(key, readEnvDebugOnly: true));
#endif
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
        }
    }
}
