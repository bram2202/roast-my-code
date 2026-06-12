using RoastMyCode.Api.Models;

namespace RoastMyCode.Api.Services;

public interface IOllamaClient
{
    /// <summary>
    /// Sends a prompt to Ollama and returns the generated text response.
    /// </summary>
    /// <exception cref="HttpRequestException">Thrown when the Ollama host is unreachable.</exception>
    Task<string> GenerateAsync(string prompt, string systemPrompt, CancellationToken cancellationToken = default);
}
