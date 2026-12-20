using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PCLX.Core.Test;

[TestClass]
public sealed class TestResources
{
    [AssemblyInitialize]
    public static void Initialize(TestContext context) => PCLX.App.ApplicationResources.Register();
}
