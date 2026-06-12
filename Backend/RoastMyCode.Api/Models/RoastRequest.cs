namespace RoastMyCode.Api.Models;

public sealed class RoastRequest
{
    public string Code { get; init; } = string.Empty;
    public string? Language { get; init; }
}
