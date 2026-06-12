using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using RoastMyCode.Api.Configuration;
using RoastMyCode.Api.Models;

namespace RoastMyCode.Api.Services;

public sealed class OllamaClient : IOllamaClient
{
    private readonly HttpClient _httpClient;
    private readonly OllamaSettings _settings;
    private readonly ILogger<OllamaClient> _logger;

    public OllamaClient(
        IHttpClientFactory httpClientFactory,
        IOptions<OllamaSettings> settings,
        ILogger<OllamaClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("ollama");
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<string> GenerateAsync(
        string prompt,
        string systemPrompt,
        CancellationToken cancellationToken = default)
    {
        var request = new OllamaGenerateRequest
        {
            Model = _settings.Model,
            Prompt = prompt,
            System = systemPrompt,
            Stream = false
        };

        _logger.LogInformation("Sending request to Ollama. Model: {Model}, BaseUrl: {BaseUrl}",
            _settings.Model, _settings.BaseUrl);

        var response = await _httpClient.PostAsJsonAsync("/api/generate", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var ollamaResponse = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(cancellationToken);

        if (ollamaResponse is null)
            throw new InvalidOperationException("Ollama returned an empty or unparseable response.");

        if (!string.IsNullOrEmpty(ollamaResponse.Error))
            throw new InvalidOperationException($"Ollama error: {ollamaResponse.Error}");

        return ollamaResponse.Response;
    }
}
