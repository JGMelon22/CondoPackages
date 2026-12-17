namespace CondoPackages.Web.Services.Deliveries;

public static class SignatureImageValidator
{
    public const long MaxSizeBytes = 5 * 1024 * 1024;

    public const string JpegContentType = "image/jpeg";
    public const string PngContentType = "image/png";

    private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static ReadOnlySpan<byte> JpegSignature => [0xFF, 0xD8, 0xFF];

    public static bool IsSizeAllowed(long length)
    {
        return length is > 0 and <= MaxSizeBytes;
    }

    public static string? GetContentType(ReadOnlySpan<byte> header)
    {
        if (header.StartsWith(PngSignature))
            return PngContentType;

        if (header.StartsWith(JpegSignature))
            return JpegContentType;

        return null;
    }

    public static async Task<byte[]?> ReadWithinLimitAsync(
        Stream stream, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        using var memory = new MemoryStream();
        var buffer = new byte[16 * 1024];

        int read;
        while ((read = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            memory.Write(buffer, 0, read);

            if (memory.Length > MaxSizeBytes)
                return null;
        }

        return memory.ToArray();
    }
}
