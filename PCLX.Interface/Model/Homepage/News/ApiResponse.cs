using System.Text.Json.Serialization;

namespace PCLX.Interface.Model.Tools.News;

public class ApiResponse
{
    [JsonPropertyName("result")]
    public required Result Result { get; set; }
}
