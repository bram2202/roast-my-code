using Microsoft.AspNetCore.Mvc;
using RoastMyCode.Api.Models;
using RoastMyCode.Api.Services;

namespace RoastMyCode.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RoastController : ControllerBase
{
    private readonly IRoastService _roastService;
    private readonly ILogger<RoastController> _logger;

    public RoastController(IRoastService roastService, ILogger<RoastController> logger)
    {
        _roastService = roastService;
        _logger = logger;
    }

    /// <summary>
    /// Submits a code snippet to be roasted and reviewed by the AI.
    /// </summary>
    /// <param name="request">The code snippet and optional language hint.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A markdown-formatted roast and code review.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(RoastResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Post(
        [FromBody] RoastRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
            return BadRequest(new { error = "Code is required." });

        try
        {
            var response = await _roastService.RoastAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to reach Ollama.");
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Failed to reach the AI backend. Is Ollama running?" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while processing roast request.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An unexpected error occurred." });
        }
    }
}
