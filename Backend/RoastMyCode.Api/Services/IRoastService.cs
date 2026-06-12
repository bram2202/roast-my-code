using RoastMyCode.Api.Models;

namespace RoastMyCode.Api.Services;

public interface IRoastService
{
    /// <summary>
    /// Sends the provided code to the AI and returns a markdown-formatted roast + code review.
    /// </summary>
    Task<RoastResponse> RoastAsync(RoastRequest request, CancellationToken cancellationToken = default);
}
