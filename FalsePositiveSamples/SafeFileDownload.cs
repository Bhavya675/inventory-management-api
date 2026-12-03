namespace InventoryManagementApi.FalsePositiveSamples;

// Canonicalizes the requested path and checks containment under a fixed storage root.
public sealed class SafeFileDownload
{
    private readonly string _root =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "uploads"));

    public string ResolveFilePath(string requestedFileName)
    {
        var candidate = Path.GetFullPath(Path.Combine(_root, requestedFileName));
        var rootPrefix = _root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

        if (!candidate.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Invalid file path.");

        return candidate;
    }
}
