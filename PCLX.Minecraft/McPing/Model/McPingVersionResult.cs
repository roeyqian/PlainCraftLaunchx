using System.Text.Json.Serialization;

namespace PCLX.Minecraft.McPing.Model;

public record McPingVersionResult(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("protocol")] int Protocol);