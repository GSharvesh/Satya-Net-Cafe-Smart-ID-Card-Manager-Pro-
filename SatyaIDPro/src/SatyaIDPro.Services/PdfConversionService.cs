using Microsoft.Extensions.Logging;
using PDFtoImage.Compatibility;

namespace SatyaIDPro.Services;

/// <summary>
/// Converts PDF pages to PNG byte arrays using PDFtoImage (Pdfium-based, .NET 8 compatible).
/// Uses the Compatibility API which returns SkiaSharp SKBitmaps.
/// Signature: Conversion.ToImages(stream, password, dpi, width, height, …)
/// </summary>
public class PdfConversionService
{
    private readonly ILogger<PdfConversionService> _logger;

    public PdfConversionService(ILogger<PdfConversionService> logger) => _logger = logger;

    public async Task<byte[][]> ConvertToImagesAsync(byte[] pdfData, CancellationToken ct = default, int dpi = 300)
    {
        return await Task.Run(() =>
        {
            var results = new List<byte[]>();
            try
            {
                using var ms = new MemoryStream(pdfData);
                // ToImages(stream, password, dpi, width, height, withAnnotations, withFormFill, withAspectRatio, rotation, antiAliasing, backgroundColor)
                var bitmaps = Conversion.ToImages(ms, string.Empty, dpi, null, null, false, false, true);
                foreach (var bmp in bitmaps)
                {
                    ct.ThrowIfCancellationRequested();
                    using var imgMs = new MemoryStream();
                    using var encoded = bmp.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
                    encoded.SaveTo(imgMs);
                    results.Add(imgMs.ToArray());
                    bmp.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PDF conversion failed");
            }
            return results.ToArray();
        }, ct);
    }
}
