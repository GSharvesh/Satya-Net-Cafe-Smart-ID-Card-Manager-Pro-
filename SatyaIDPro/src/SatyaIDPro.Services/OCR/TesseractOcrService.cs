using Microsoft.Extensions.Logging;
using Tesseract;

namespace SatyaIDPro.Services.OCR;

/// <summary>Wraps Tesseract OCR for extracting text from document images.</summary>
public class TesseractOcrService
{
    private readonly string _tessDataPath;
    private readonly ILogger<TesseractOcrService> _logger;

    public TesseractOcrService(string tessDataPath, ILogger<TesseractOcrService> logger)
    {
        _tessDataPath = tessDataPath;
        _logger = logger;
    }

    /// <summary>Extract all text from image bytes. Returns empty string on failure.</summary>
    public async Task<string> ExtractTextAsync(byte[] imageBytes, string language = "eng", CancellationToken ct = default)
    {
        return await Task.Run(() =>
        {
            try
            {
                using var engine = new TesseractEngine(_tessDataPath, language, EngineMode.Default);
                using var ms = new MemoryStream(imageBytes);
                using var pix = Pix.LoadFromMemory(ms.ToArray());
                using var page = engine.Process(pix);
                return page.GetText() ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "OCR failed for language {Lang}", language);
                return string.Empty;
            }
        }, ct);
    }

    /// <summary>Try both English and Hindi for Aadhaar cards.</summary>
    public async Task<(string English, string Regional)> ExtractBilingualAsync(byte[] imageBytes, CancellationToken ct = default)
    {
        var eng = await ExtractTextAsync(imageBytes, "eng", ct);
        var hin = await ExtractTextAsync(imageBytes, "hin", ct);
        return (eng, hin);
    }
}
