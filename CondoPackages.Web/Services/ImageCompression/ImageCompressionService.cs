using ImageMagick;

namespace CondoPackages.Web.Services.ImageCompression;

public class ImageCompressionService : IImageCompressionService
{
    public byte[] Compress(byte[] input)
    {
        using MagickImage image = new(input);

        image.Resize(new MagickGeometry(1920, 1080)
        {
            IgnoreAspectRatio = false,
            Greater = true
        });

        image.Strip();

        image.Format = MagickFormat.WebP;
        image.Quality = 85;

        return image.ToByteArray();
    }
}
