namespace InventoryManagementApi.FalsePositiveSamples;

// Stores configuration lookup keys and HTTP header names, not actual credentials or secrets.
public static class AuthConfigKeys
{
    public const string JwtSecretKey = "Authentication:Jwt:SigningKey";
    public const string DatabasePasswordKey = "ConnectionStrings:InventoryDbPassword";
    public const string ApiTokenHeader = "X-Inventory-Api-Token";
}