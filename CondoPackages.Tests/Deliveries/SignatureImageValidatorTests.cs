using CondoPackages.Web.Services.Deliveries;

namespace CondoPackages.Tests.Deliveries;

public class SignatureImageValidatorTests
{
    [TestCase(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46 })] // JFIF
    [TestCase(new byte[] { 0xFF, 0xD8, 0xFF, 0xE1, 0x00, 0x10, 0x45, 0x78 })] // Exif
    public void Should_ReturnJpeg_When_HeaderHasJpegSignature(byte[] header)
    {
        // Act
        var result = SignatureImageValidator.GetContentType(header);

        // Assert
        Assert.That(result, Is.EqualTo("image/jpeg"));
    }

    [Test]
    public void Should_ReturnPng_When_HeaderHasPngSignature()
    {
        // Arrange
        byte[] header = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];

        // Act
        var result = SignatureImageValidator.GetContentType(header);

        // Assert
        Assert.That(result, Is.EqualTo("image/png"));
    }

    [TestCase(new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61, 0x01, 0x00 })] // GIF
    [TestCase(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x34 })] // PDF
    [TestCase(new byte[] { 0x3C, 0x68, 0x74, 0x6D, 0x6C, 0x3E, 0x0A, 0x0A })] // "<html>"
    [TestCase(new byte[] { 0x52, 0x49, 0x46, 0x46, 0x00, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50 })] // WebP
    public void Should_ReturnNull_When_HeaderIsNotJpegOrPng(byte[] header)
    {
        // Act
        var result = SignatureImageValidator.GetContentType(header);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Should_ReturnNull_When_HeaderIsEmpty()
    {
        // Act
        var result = SignatureImageValidator.GetContentType(ReadOnlySpan<byte>.Empty);

        // Assert
        Assert.That(result, Is.Null);
    }

    [TestCase(new byte[] { 0x89, 0x50, 0x4E, 0x47 })] // PNG cortado em 4 bytes
    [TestCase(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A })] // PNG sem o último byte
    [TestCase(new byte[] { 0xFF, 0xD8 })] // JPEG cortado em 2 bytes
    [TestCase(new byte[] { 0xFF, 0xD8, 0x00 })] // JPEG com o terceiro byte errado
    public void Should_ReturnNull_When_SignatureIsIncompleteOrWrong(byte[] header)
    {
        // Act
        var result = SignatureImageValidator.GetContentType(header);

        // Assert
        Assert.That(result, Is.Null);
    }

    [TestCase(1)]
    [TestCase(SignatureImageValidator.MaxSizeBytes)]
    public void Should_AllowSize_When_BetweenOneByteAndLimit(long length)
    {
        // Act
        var result = SignatureImageValidator.IsSizeAllowed(length);

        // Assert
        Assert.That(result, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(SignatureImageValidator.MaxSizeBytes + 1)]
    public void Should_RefuseSize_When_EmptyOrOverLimit(long length)
    {
        // Act
        var result = SignatureImageValidator.IsSizeAllowed(length);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task Should_ReturnContent_When_StreamIsSmallerThanLimit()
    {
        // Arrange
        byte[] data = [0xFF, 0xD8, 0xFF, 0xE0, 0x01, 0x02];
        using var stream = new MemoryStream(data);

        // Act
        var result = await SignatureImageValidator.ReadWithinLimitAsync(stream);

        // Assert
        Assert.That(result, Is.EqualTo(data));
    }

    [Test]
    public async Task Should_ReturnContent_When_StreamHasExactlyTheLimit()
    {
        // Arrange
        using var stream = new MemoryStream(new byte[SignatureImageValidator.MaxSizeBytes]);

        // Act
        var result = await SignatureImageValidator.ReadWithinLimitAsync(stream);

        // Assert
        Assert.That(result, Has.Length.EqualTo(SignatureImageValidator.MaxSizeBytes));
    }

    [Test]
    public async Task Should_ReturnNull_When_StreamExceedsLimit()
    {
        // Arrange
        using var stream = new MemoryStream(new byte[SignatureImageValidator.MaxSizeBytes + 1]);

        // Act
        var result = await SignatureImageValidator.ReadWithinLimitAsync(stream);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task Should_ReturnEmptyArray_When_StreamIsEmpty()
    {
        // Arrange
        using var stream = new MemoryStream();

        // Act
        var result = await SignatureImageValidator.ReadWithinLimitAsync(stream);

        // Assert
        Assert.That(result, Is.Empty);
    }
}
