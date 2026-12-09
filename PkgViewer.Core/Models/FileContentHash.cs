using System.Security.Cryptography;

namespace PkgViewer.Core.Models;

/// <summary>Hashes a readable file stream without writing or exporting its contents.</summary>
public static class FileContentHash
{
    public static string ComputeSha256(Stream input, long expectedSize, CancellationToken cancellationToken,
        IProgress<long>? progress = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (expectedSize < 0) throw new ArgumentOutOfRangeException(nameof(expectedSize));
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] buffer = new byte[1024 * 1024];
        long total = 0;
        long lastReport = 0;
        long reportInterval = Math.Max(1, expectedSize / 100);
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int count = input.Read(buffer, 0, buffer.Length);
            if (count == 0) break;
            total += count;
            if (total > expectedSize) throw new IOException("File length exceeds the listed size.");
            hash.AppendData(buffer, 0, count);
            if (total - lastReport >= reportInterval)
            {
                lastReport = total;
                progress?.Report(total);
            }
        }
        cancellationToken.ThrowIfCancellationRequested();
        if (total != expectedSize) throw new IOException($"File length mismatch: read {total:N0} of {expectedSize:N0} bytes.");
        progress?.Report(total);
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }
}
