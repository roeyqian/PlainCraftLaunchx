using System.Text.Json.Serialization;

namespace PCLX.Minecraft.McPing.Model;

public record McPingPlayerSampleResult(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("id")] string Id);