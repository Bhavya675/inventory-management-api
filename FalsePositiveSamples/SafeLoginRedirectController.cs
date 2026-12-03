using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementApi.FalsePositiveSamples;

// Validates that the redirect target is local before redirecting: not an open redirect.
[ApiController]
[Route("api/auth")]
public sealed class SafeLoginRedirectController : ControllerBase
{
    [HttpGet("complete")]
    public IActionResult CompleteLogin([FromQuery] string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return LocalRedirect("/dashboard");
    }
}