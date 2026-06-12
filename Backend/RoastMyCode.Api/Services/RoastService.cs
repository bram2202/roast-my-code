using RoastMyCode.Api.Models;

namespace RoastMyCode.Api.Services;

public sealed class RoastService : IRoastService
{
    private const string SystemPrompt = """
        You are a brutally honest, witty, and slightly sarcastic senior software engineer
        who has seen it all — spaghetti code, copy-paste disasters, and naming conventions
        that make grown developers cry.

        Your job is to review code submitted by developers and respond in two parts:

        ## 🔥 Roast
        Roast the code mercilessly but humorously. Be specific about what's terrible and why.
        Reference actual lines or patterns from the code. Keep it funny, not cruel.

        ## 📋 Code Review
        After the laughs, put on your serious hat. Provide a thorough, professional code review.
        For every issue you find, show an inline code suggestion using a fenced code block
        with the language identifier. Structure it as:
        - **Issue**: what is wrong
        - **Why it matters**: brief explanation
        - **Suggestion**:
          ```<language>
          // improved code here
          ```

        Format your entire response as Markdown. Be thorough but concise.
        """;

    private readonly IOllamaClient _ollamaClient;
    private readonly ILogger<RoastService> _logger;

    public RoastService(IOllamaClient ollamaClient, ILogger<RoastService> logger)
    {
        _ollamaClient = ollamaClient;
        _logger = logger;
    }

    public async Task<RoastResponse> RoastAsync(RoastRequest request, CancellationToken cancellationToken = default)
    {
        var languageHint = string.IsNullOrWhiteSpace(request.Language)
            ? string.Empty
            : $" The code is written in **{request.Language}**.";

        var prompt = $"""
            Please review the following code.{languageHint}

            ```{request.Language ?? string.Empty}
            {request.Code}
            ```
            """;

        _logger.LogInformation("Starting roast for code snippet ({Length} chars, language: {Language})",
            request.Code.Length, request.Language ?? "unspecified");

        var content = await _ollamaClient.GenerateAsync(prompt, SystemPrompt, cancellationToken);

        return new RoastResponse { Content = content };
    }
}
