using Microsoft.Data.SqlClient;

namespace InventoryManagementApi.FalsePositiveSamples;

// Interpolated sort column is mapped from a fixed allowlist; user input never enters the SQL string.
public sealed class SafeDynamicSortQuery(SqlConnection connection)
{
    public SqlCommand BuildListCommand(string? sortBy, int categoryId)
    {
        var orderByColumn = sortBy?.ToLowerInvariant() switch
        {
            "name" => "Name",
            "price" => "UnitPrice",
            "stock" => "QuantityInStock",
            _ => "Id"
        };

        var command = connection.CreateCommand();
        command.CommandText = $"SELECT Id, Name, UnitPrice FROM InventoryItems WHERE CategoryId = @CategoryId ORDER BY {orderByColumn}";
        command.Parameters.AddWithValue("@CategoryId", categoryId);
        return command;
    }
}