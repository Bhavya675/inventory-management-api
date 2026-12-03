namespace InventoryManagementApi.FalsePositiveSamples;

// Enforces HTTPS and validates the destination host against a fixed allowlist before sending.
public sealed class AllowlistedWebhookClient(HttpClient httpClient)
{
    private static readonly HashSet<string> AllowedHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "hooks.partner-a.example.com",
        "events.partner-b.example.com"
    };

    public async Task<HttpResponseMessage> NotifyAsync(string webhookUrl, CancellationToken ct)
    {
        if (!Uri.TryCreate(webhookUrl, UriKind.Absolute, out var uri) ||
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
            !AllowedHosts.Contains(uri.Host))
        {
            throw new ArgumentException("Webhook destination is not allowed.", nameof(webhookUrl));
        }

        return await httpClient.GetAsync(uri, ct);
    }
}