using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Services.QRCode;
using System.Text.RegularExpressions;

namespace SatyaIDPro.Services;

/// <summary>
/// Document detection service.
/// Converts any PDF/image into a DocumentExtractResult.
/// OCR (Tesseract) is OPTIONAL — the preview always works even without it.
/// </summary>
public class DocumentDetectionService : IDocumentDetectionService
{
    private readonly QRCodeService _qr;
    private readonly PdfConversionService _pdf;
    private readonly ILogger<DocumentDetectionService> _logger;

    // OCR is injected optionally — null means Tesseract not installed
    private readonly OCR.TesseractOcrService? _ocr;

    public DocumentDetectionService(
        QRCodeService qr,
        PdfConversionService pdf,
        ILogger<DocumentDetectionService> logger,
        OCR.TesseractOcrService? ocr = null)
    {
        _qr     = qr;
        _pdf    = pdf;
        _logger = logger;
        _ocr    = ocr;
    }

    public async Task<DocumentExtractResult> ExtractAsync(
        string filePath, DocumentType hint, CancellationToken ct = default)
    {
        byte[] data;
        try { data = await File.ReadAllBytesAsync(filePath, ct); }
        catch (Exception ex)
        {
            return Fail($"Cannot read file: {ex.Message}");
        }
        return await ExtractFromBytesAsync(data,
            Path.GetExtension(filePath).ToLowerInvariant(), hint, ct);
    }

    public async Task<DocumentExtractResult> ExtractFromBytesAsync(
        byte[] data, string extension, DocumentType hint, CancellationToken ct = default)
    {
        var result = new DocumentExtractResult { DocumentType = hint };
        try
        {
            // ── Step 1: Convert to images ─────────────────────────────────
            byte[][] pages;
            if (extension == ".pdf")
            {
                try   { pages = await _pdf.ConvertToImagesAsync(data, ct); }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "PDF conversion failed, using raw bytes");
                    pages = Array.Empty<byte[]>();
                }
            }
            else
            {
                pages = new[] { data };
            }

            // If PDF conversion failed or returned nothing, still store source data
            result.FrontImage = pages.Length > 0 ? pages[0] : (extension == ".pdf" ? null : data);
            if (pages.Length > 1) result.BackImage = pages[1];

            // ── Step 2: QR decode (fast, no OCR needed) ───────────────────
            if (result.FrontImage is not null)
            {
                try
                {
                    result.QrCodeData = _qr.Decode(result.FrontImage);
                    if (!string.IsNullOrEmpty(result.QrCodeData))
                        ParseQrData(result.QrCodeData, hint, result);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "QR decode failed");
                }
            }

            // ── Step 3: OCR (optional) ────────────────────────────────────
            if (_ocr is not null && result.FrontImage is not null)
            {
                try
                {
                    var (eng, hin) = await _ocr.ExtractBilingualAsync(result.FrontImage, ct);
                    ParseOcrText(eng, hin, hint, result);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "OCR failed — skipping text extraction");
                }
            }

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Extraction failed for {Type}", hint);
            // Still mark partial success so the preview shows
            result.IsSuccess   = result.FrontImage != null;
            result.ErrorMessage = ex.Message;
        }
        return result;
    }

    // ── QR Data Parsers ────────────────────────────────────────────────────────

    private static void ParseQrData(string qr, DocumentType hint, DocumentExtractResult r)
    {
        // Aadhaar QR XML format
        if (hint == DocumentType.Aadhaar || qr.Contains("uid=") || qr.Contains("<Signature"))
        {
            r.Name         = XmlAttr(qr, "name");
            r.DateOfBirth  = XmlAttr(qr, "dob");
            r.Gender       = XmlAttr(qr, "gender") switch { "M" => "Male", "F" => "Female", var g => g };
            r.Address      = XmlAttr(qr, "house") + " " + XmlAttr(qr, "street") + " " +
                             XmlAttr(qr, "loc") + " " + XmlAttr(qr, "dist") + " " +
                             XmlAttr(qr, "state") + " " + XmlAttr(qr, "pc");
            r.AadhaarUID   = XmlAttr(qr, "uid");
            r.NameInRegionalLanguage = XmlAttr(qr, "lname");
        }
        // PAN QR
        else if (hint == DocumentType.PAN)
        {
            var pan = Regex.Match(qr, @"[A-Z]{5}[0-9]{4}[A-Z]");
            if (pan.Success) r.PanNumber = pan.Value;
        }
    }

    // ── OCR Text Parsers ───────────────────────────────────────────────────────

    private static void ParseOcrText(string eng, string hin, DocumentType hint, DocumentExtractResult r)
    {
        switch (hint)
        {
            case DocumentType.Aadhaar:     ParseAadhaarOcr(eng, hin, r); break;
            case DocumentType.PAN:         ParsePanOcr(eng, r);          break;
            case DocumentType.VoterID:     ParseVoterOcr(eng, r);        break;
            case DocumentType.DrivingLicence: ParseDLOcr(eng, r);        break;
            default:                       ParseGenericOcr(eng, r);      break;
        }
    }

    private static void ParseAadhaarOcr(string eng, string hin, DocumentExtractResult r)
    {
        if (string.IsNullOrEmpty(r.AadhaarUID))
        {
            var uid = Regex.Match(eng, @"\b(\d{4}\s?\d{4}\s?\d{4})\b");
            if (uid.Success) r.AadhaarUID = uid.Value.Replace(" ", "");
        }
        if (string.IsNullOrEmpty(r.DateOfBirth))
        {
            var dob = Regex.Match(eng, @"\bDOB[:\s]+(\d{2}/\d{2}/\d{4})\b");
            if (!dob.Success) dob = Regex.Match(eng, @"\b(\d{2}/\d{2}/\d{4})\b");
            if (dob.Success) r.DateOfBirth = dob.Groups[1].Value;
        }
        if (string.IsNullOrEmpty(r.Gender))
        {
            if (Regex.IsMatch(eng, @"\bMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Male";
            else if (Regex.IsMatch(eng, @"\bFEMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Female";
        }
        if (string.IsNullOrEmpty(r.Name))
        {
            var lines = eng.Split('\n').Select(l => l.Trim())
                           .Where(l => l.Length > 3 && Regex.IsMatch(l, @"^[A-Za-z ]+$"))
                           .ToArray();
            if (lines.Length > 0) r.Name = lines[0];
        }
        if (string.IsNullOrEmpty(r.NameInRegionalLanguage))
            r.NameInRegionalLanguage = FirstMeaningfulLine(hin);
    }

    private static void ParsePanOcr(string eng, DocumentExtractResult r)
    {
        if (string.IsNullOrEmpty(r.PanNumber))
        {
            var pan = Regex.Match(eng, @"\b([A-Z]{5}[0-9]{4}[A-Z])\b");
            if (pan.Success) r.PanNumber = pan.Value;
        }
        var lines = eng.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 3).ToArray();
        if (string.IsNullOrEmpty(r.Name)       && lines.Length > 0) r.Name       = lines[0];
        if (string.IsNullOrEmpty(r.FatherName) && lines.Length > 1) r.FatherName = lines[1];
        var dob = Regex.Match(eng, @"\b(\d{2}/\d{2}/\d{4})\b");
        if (dob.Success && string.IsNullOrEmpty(r.DateOfBirth)) r.DateOfBirth = dob.Groups[1].Value;
    }

    private static void ParseVoterOcr(string eng, DocumentExtractResult r)
    {
        var epic = Regex.Match(eng, @"\b([A-Z]{3}[0-9]{7})\b");
        if (epic.Success && string.IsNullOrEmpty(r.EpicNumber)) r.EpicNumber = epic.Value;
        var nameM = Regex.Match(eng, @"(?:Name|नाम)[:\s]+([A-Za-z ]{3,50})");
        if (nameM.Success && string.IsNullOrEmpty(r.Name)) r.Name = nameM.Groups[1].Value.Trim();
        if (Regex.IsMatch(eng, @"\bMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Male";
        else if (Regex.IsMatch(eng, @"\bFEMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Female";
    }

    private static void ParseDLOcr(string eng, DocumentExtractResult r)
    {
        var dl = Regex.Match(eng, @"\b([A-Z]{2}[0-9]{2}\s?[0-9]{11})\b");
        if (dl.Success && string.IsNullOrEmpty(r.DlNumber)) r.DlNumber = dl.Value;
    }

    private static void ParseGenericOcr(string eng, DocumentExtractResult r)
    {
        var lines = eng.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 3).ToArray();
        if (string.IsNullOrEmpty(r.Name) && lines.Length > 0) r.Name = lines[0];
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private static string XmlAttr(string xml, string attr)
    {
        var m = Regex.Match(xml, $@"{attr}=""([^""]+)""", RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value.Trim() : string.Empty;
    }

    private static string FirstMeaningfulLine(string text)
        => text.Split('\n').FirstOrDefault(l => l.Trim().Length > 2)?.Trim() ?? string.Empty;

    private static DocumentExtractResult Fail(string msg)
        => new() { IsSuccess = false, ErrorMessage = msg };
}
