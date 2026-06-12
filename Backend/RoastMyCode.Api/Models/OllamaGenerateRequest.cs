using System.Text.Json.Serialization;

namespace RoastMyCode.Api.Models;

public sealed class OllamaGenerateRequest
{
    [JsonPropertyName("model")]
    public string Model { get; init; } = string.Empty;

    [JsonPropertyName("prompt")]
    public string Prompt { get; init; } = string.Empty;

    [JsonPropertyName("stream")]
    public bool Stream { get; init; } = false;

    [JsonPropertyName("system")]
    public string System { get; init; } = string.Empty;
}
