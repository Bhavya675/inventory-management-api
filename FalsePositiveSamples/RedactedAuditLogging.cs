using Microsoft.Extensions.Logging;

namespace InventoryManagementApi.FalsePositiveSamples;

// Logs only a numeric identifier and event; no secrets or personal data.
public sealed class RedactedAuditLogging(ILogger<RedactedAuditLogging> logger)
{
    public void RecordPasswordChange(int userId)
    {
        logger.LogInformation("Password change completed for user id {UserId}", userId);
    }
}
