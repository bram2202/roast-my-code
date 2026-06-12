using System.Text.Json.Serialization;

namespace RoastMyCode.Api.Models;

public sealed class OllamaGenerateResponse
{
    [JsonPropertyName("response")]
    public string Response { get; init; } = string.Empty;

    [JsonPropertyName("done")]
    public bool Done { get; init; }

    [JsonPropertyName("error")]
    public string? Error { get; init; }
}
