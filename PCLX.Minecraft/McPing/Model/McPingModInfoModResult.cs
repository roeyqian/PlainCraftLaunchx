using System.Text.Json.Serialization;

namespace PCLX.Minecraft.McPing.Model;

public record McPingModInfoModResult(
    [property: JsonPropertyName("modid")] string Id,
    [property: JsonPropertyName("version")] string Version);