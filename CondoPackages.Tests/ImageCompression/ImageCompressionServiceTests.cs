using CondoPackages.Web.Services.ImageCompression;
using ImageMagick;

namespace CondoPackages.Tests.ImageCompression;

public class ImageCompressionServiceTests
{
    private readonly ImageCompressionService service = new();

    [Test]
    public void Compress_JpegGrande_PreservaFormatoJpeg()
    {
        var input = CriarImagem(3000, 2000, MagickFormat.Jpeg);

        var output = service.Compress(input);

        Assert.That(output[..2], Is.EqualTo(new byte[] { 0xFF, 0xD8 }));
        using var image = new MagickImage(output);
        Assert.That(image.Width, Is.LessThanOrEqualTo(1920));
        Assert.That(image.Height, Is.LessThanOrEqualTo(1080));
        Assert.That(output.Length, Is.LessThan(input.Length));
    }

    [Test]
    public void Compress_PngGrande_PreservaFormatoPng()
    {
        var input = CriarImagem(3000, 2000, MagickFormat.Png);

        var output = service.Compress(input);

        Assert.That(output[..8], Is.EqualTo(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }));
        using var image = new MagickImage(output);
        Assert.That(image.Width, Is.LessThanOrEqualTo(1920));
        Assert.That(image.Height, Is.LessThanOrEqualTo(1080));
        Assert.That(output.Length, Is.LessThan(input.Length));
    }

    [Test]
    public void Compress_ImagemPequena_NaoAumentaTamanho()
    {
        var input = CriarImagem(500, 300, MagickFormat.Jpeg);

        var output = service.Compress(input);

        using var image = new MagickImage(output);
        Assert.That(image.Width, Is.EqualTo(500));
        Assert.That(image.Height, Is.EqualTo(300));
        Assert.That(output.Length, Is.LessThanOrEqualTo(input.Length * 1.1));
    }

    [Test]
    public void Compress_RespeitaProporcao()
    {
        var input = CriarImagem(3000, 1000, MagickFormat.Jpeg);

        var output = service.Compress(input);

        using var image = new MagickImage(output);
        var proporcao = (double)image.Width / image.Height;
        Assert.That(proporcao, Is.EqualTo(3.0).Within(0.03));
        Assert.That(image.Width, Is.LessThanOrEqualTo(1920));
        Assert.That(image.Height, Is.LessThanOrEqualTo(1080));
    }

    [Test]
    public void Compress_AlturaLimite_ReduzCorretamente()
    {
        var input = CriarImagem(1000, 3000, MagickFormat.Jpeg);

        var output = service.Compress(input);

        using var image = new MagickImage(output);
        var proporcao = (double)image.Width / image.Height;
        Assert.That(proporcao, Is.EqualTo(1.0 / 3).Within(0.01));
        Assert.That(image.Width, Is.LessThanOrEqualTo(1920));
        Assert.That(image.Height, Is.LessThanOrEqualTo(1080));
    }

    [Test]
    public void Compress_BytesInvalidos_LancaExcecao()
    {
        Assert.That(() => service.Compress([1, 2, 3, 4, 5]), Throws.Exception);
    }

    private static byte[] CriarImagem(int largura, int altura, MagickFormat formato)
    {
        using var image = new MagickImage(MagickColors.White, (uint)largura, (uint)altura);
        image.Format = formato;
        image.Quality = 100;
        return image.ToByteArray();
    }
}
