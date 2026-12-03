using System.Text.Encodings.Web;

namespace InventoryManagementApi.FalsePositiveSamples;

// Encodes untrusted input before placing it in HTML: not an XSS vulnerability.
public static class SafeHtmlOutput
{
    public static string RenderDisplayName(string displayName)
    {
        var encodedName = HtmlEncoder.Default.Encode(displayName);
        return $"<p>{encodedName}</p>";
    }
}
