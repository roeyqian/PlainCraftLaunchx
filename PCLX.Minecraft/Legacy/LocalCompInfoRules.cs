using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Nodes;

namespace PCL;

/// <summary>启动器目录下 PCLX/info.json 中的资源项目关联规则。</summary>
internal static class LocalCompInfoRules
{
    internal sealed record Rule(string Keyword, string Url);

    internal static List<Rule> Parse(string json)
    {
        if (JsonNode.Parse(json) is not JsonArray entries)
            throw new FormatException("info.json 的根节点必须是数组。");

        var rules = new List<Rule>();
        foreach (var entry in entries)
        {
            if (entry is not JsonObject obj ||
                obj["keyword"] is not JsonValue keywordValue || !keywordValue.TryGetValue<string>(out var keyword) ||
                string.IsNullOrWhiteSpace(keyword) ||
                obj["url"] is not JsonValue urlValue || !urlValue.TryGetValue<string>(out var url) ||
                string.IsNullOrWhiteSpace(url))
                throw new FormatException("info.json 的每条规则必须包含非空字符串 keyword 和 url。");

            url = url.Trim();
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) ||
                !(IsHostOf(uri.Host, "modrinth.com") || IsHostOf(uri.Host, "curseforge.com")))
                throw new FormatException("info.json 的 url 必须是 Modrinth 或 CurseForge 项目链接。");

            rules.Add(new Rule(keyword, url));
        }

        return rules;
    }

    internal static string? FindUrl(string path, IReadOnlyList<Rule> rules)
    {
        var fileName = Path.GetFileName(path);
        foreach (var rule in rules)
            if (fileName.Contains(rule.Keyword, StringComparison.Ordinal))
                return rule.Url;
        return null;
    }

    private static bool IsHostOf(string host, string domain) =>
        host.Equals(domain, StringComparison.OrdinalIgnoreCase) ||
        host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);
}
