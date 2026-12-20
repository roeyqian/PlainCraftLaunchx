using System.Text.Json.Serialization;

namespace PCLX.Minecraft.Profile.Authentication.Utils.Models;

public class MojangIdentityToken
{
    [JsonPropertyName("identityToken")]
    public required string IdentityToken { get; set; }
}