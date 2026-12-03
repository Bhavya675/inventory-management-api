namespace InventoryManagementApi.FalsePositiveSamples;

// Explicit trusted origins; this is not wildcard CORS.
public static class RestrictedCorsPolicy
{
    public const string PolicyName = "TrustedFrontend";

    public static void AddRestrictedCors(this IServiceCollection services)
    {
        services.AddCors(options => options.AddPolicy(PolicyName, policy =>
            policy.WithOrigins("https://app.example.com", "https://admin.example.com")
                  .WithMethods("GET", "POST", "PUT", "DELETE")
                  .WithHeaders("Content-Type", "Authorization")));
    }
}
