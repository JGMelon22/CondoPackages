namespace CondoPackages.Web.Services.Deliveries;

public interface ISignatureImageValidator
{
    bool IsSizeAllowed(long length);

    string? GetContentType(ReadOnlySpan<byte> header);

    Task<byte[]?> ReadWithinLimitAsync(Stream stream, CancellationToken cancellationToken = default);
}
