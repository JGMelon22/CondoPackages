namespace CondoPackages.Web.Services.ImageCompression;

public interface IImageCompressionService
{
    byte[] Compress(byte[] input);
}
