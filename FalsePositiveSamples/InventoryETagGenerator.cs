using System.Security.Cryptography;
using System.Text;

namespace InventoryManagementApi.FalsePositiveSamples;

// Uses MD5 solely for a non-cryptographic HTTP ETag; not used for passwords, signatures, or security.
public static class InventoryETagGenerator
{
    public static string ComputeETag(string serializedPayload)
    {
        var hashBytes = MD5.HashData(Encoding.UTF8.GetBytes(serializedPayload));
        return $"\"{Convert.ToHexString(hashBytes)}\"";
    }
}