using PkgViewer.Core.Models;
using PS4PKGTool.Utilities.PkgInspection;

namespace PkgViewer.Core.Backends;

/// <summary>
/// Maps a PS4 PKG's raw two-layer listing (Image0/ + Sc0/) to the flattened dump layout the
/// browser and extraction use:
///
///   Image0/X        -> X
///   Sc0/X           -> sce_sys/X
///   Sc0/sce_sys/X   -> sce_sys/X
///
/// On a logical-path collision the Image0 (PFS) copy wins. The returned map lets the caller
/// resolve a logical path back to the real entry so preview/extraction read the right layer.
/// </summary>
public static class Ps4Flatten
{
    public static (List<PackageFileRecord> Files, Dictionary<string, string> LogicalToReal) Build(
        IReadOnlyList<PackageFileRecord> rawEntries)
    {
        ArgumentNullException.ThrowIfNull(rawEntries);

        var byLogical = new Dictionary<string, PackageFileRecord>(StringComparer.OrdinalIgnoreCase);
        var logicalToReal = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (PackageFileRecord entry in rawEntries)
        {
            string real = entry.Path.Replace('\\', '/').TrimStart('/');
            string logical = DumpLayout.MapToLogical(real);
            if (logical.Length == 0) continue; // bare Image0 maps onto the root

            bool image0 = real.StartsWith("Image0/", StringComparison.OrdinalIgnoreCase);
            if (!byLogical.TryGetValue(logical, out PackageFileRecord? existing))
            {
                byLogical[logical] = new PackageFileRecord(logical, entry.IsDirectory, entry.Size);
                logicalToReal[logical] = real;
            }
            else if (image0 && !logicalToReal[logical].StartsWith("Image0/", StringComparison.OrdinalIgnoreCase))
            {
                // Image0 wins a collision with a Sc0 duplicate.
                byLogical[logical] = new PackageFileRecord(logical, entry.IsDirectory, entry.Size);
                logicalToReal[logical] = real;
            }
        }

        return (byLogical.Values.ToList(), logicalToReal);
    }
}
