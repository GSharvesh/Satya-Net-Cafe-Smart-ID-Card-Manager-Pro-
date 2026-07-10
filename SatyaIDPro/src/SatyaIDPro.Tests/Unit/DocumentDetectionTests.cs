using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Services;
using SatyaIDPro.Services.OCR;
using SatyaIDPro.Services.QRCode;
using Xunit;

namespace SatyaIDPro.Tests.Unit;

public class DocumentDetectionTests
{
    private readonly Mock<TesseractOcrService> _ocrMock;
    private readonly QRCodeService _qr = new();

    [Fact]
    public async Task AadhaarParsing_ValidText_ExtractsUID()
    {
        // Arrange
        var text = "Rajesh Kumar\nDOB: 01/01/1990\nMALE\n1234 5678 9012\nS/O Suresh Kumar\nAddress: 123 Main St, Hyderabad";
        var ocrMock = new Mock<TesseractOcrService>("", NullLogger<TesseractOcrService>.Instance);
        ocrMock.Setup(x => x.ExtractBilingualAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((text, "राजेश कुमार"));

        var pdfMock = new Mock<PdfConversionService>(NullLogger<PdfConversionService>.Instance);
        pdfMock.Setup(x => x.ConvertToImagesAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>(), It.IsAny<int>()))
               .ReturnsAsync(new[] { new byte[] { 1, 2, 3 } });

        var svc = new DocumentDetectionService(ocrMock.Object, _qr, pdfMock.Object,
            NullLogger<DocumentDetectionService>.Instance);

        // Act
        var result = await svc.ExtractFromBytesAsync(new byte[] { 1, 2, 3 }, ".jpg", DocumentType.Aadhaar);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.AadhaarUID.Should().Be("123456789012");
        result.DateOfBirth.Should().Be("01/01/1990");
        result.Gender.Should().Be("Male");
    }

    [Fact]
    public async Task PanParsing_ValidText_ExtractsPanNumber()
    {
        var ocrMock = new Mock<TesseractOcrService>("", NullLogger<TesseractOcrService>.Instance);
        ocrMock.Setup(x => x.ExtractBilingualAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync(("ABCDE1234F\nRAJESH KUMAR\nSURESH KUMAR\n01/01/1990", string.Empty));

        var pdfMock = new Mock<PdfConversionService>(NullLogger<PdfConversionService>.Instance);
        pdfMock.Setup(x => x.ConvertToImagesAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>(), It.IsAny<int>()))
               .ReturnsAsync(new[] { new byte[] { 1 } });

        var svc = new DocumentDetectionService(ocrMock.Object, _qr, pdfMock.Object,
            NullLogger<DocumentDetectionService>.Instance);

        var result = await svc.ExtractFromBytesAsync(new byte[] { 1 }, ".jpg", DocumentType.PAN);
        result.PanNumber.Should().Be("ABCDE1234F");
    }

    [Fact]
    public async Task VoterIdParsing_ExtractsEpicNumber()
    {
        var ocrMock = new Mock<TesseractOcrService>("", NullLogger<TesseractOcrService>.Instance);
        ocrMock.Setup(x => x.ExtractBilingualAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync(("ABC1234567\nName: Rajesh Kumar\nDOB: 01/01/1990\nMALE", string.Empty));

        var pdfMock = new Mock<PdfConversionService>(NullLogger<PdfConversionService>.Instance);
        pdfMock.Setup(x => x.ConvertToImagesAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>(), It.IsAny<int>()))
               .ReturnsAsync(new[] { new byte[] { 1 } });

        var svc = new DocumentDetectionService(ocrMock.Object, _qr, pdfMock.Object,
            NullLogger<DocumentDetectionService>.Instance);

        var result = await svc.ExtractFromBytesAsync(new byte[] { 1 }, ".jpg", DocumentType.VoterID);
        result.EpicNumber.Should().Be("ABC1234567");
    }
}
