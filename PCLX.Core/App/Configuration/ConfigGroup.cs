using System.Collections.Generic;
using System.Linq;

namespace PCLX.Core.App.Configuration;

/// <summary>
/// 配置组的公共作用域操作。子组和配置项在各组的构造器中显式列出。
/// </summary>
public abstract class ConfigGroup : IConfigScope
{
    protected IConfigScope[] Scopes { get; init; } = [];

    public IEnumerable<string> CheckScope(IReadOnlySet<string> keys)
        => Scopes.SelectMany(scope => scope.CheckScope(keys));

    public bool Reset(object? argument = null)
    {
        var result = true;
        // Each scope must be visited even if an earlier reset fails.
        foreach (var scope in Scopes) result &= scope.Reset(argument);
        return result;
    }

    public bool IsDefault(object? argument = null)
    {
        var result = true;
        foreach (var scope in Scopes) result &= scope.IsDefault(argument);
        return result;
    }
}
