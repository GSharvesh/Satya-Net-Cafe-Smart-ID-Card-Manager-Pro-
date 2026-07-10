using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Services.OCR;
using SatyaIDPro.Services.QRCode;
using System.Text.RegularExpressions;

namespace SatyaIDPro.Services;

/// <summary>
/// Core document intelligence service.
/// Converts a PDF/image into a fully populated DocumentExtractResult
/// using OCR + QR decoding + regex field extraction.
/// </summary>
public class DocumentDetectionService : IDocumentDetectionService
{
    private readonly TesseractOcrService _ocr;
    private readonly QRCodeService _qr;
    private readonly PdfConversionService _pdf;
    private readonly ILogger<DocumentDetectionService> _logger;

    public DocumentDetectionService(
        TesseractOcrService ocr,
        QRCodeService qr,
        PdfConversionService pdf,
        ILogger<DocumentDetectionService> logger)
    {
        _ocr = ocr;
        _qr = qr;
        _pdf = pdf;
        _logger = logger;
    }

    public async Task<DocumentExtractResult> ExtractAsync(string filePath, DocumentType hint, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        byte[] data = await File.ReadAllBytesAsync(filePath, ct);
        return await ExtractFromBytesAsync(data, ext, hint, ct);
    }

    public async Task<DocumentExtractResult> ExtractFromBytesAsync(byte[] data, string extension, DocumentType hint, CancellationToken ct = default)
    {
        var result = new DocumentExtractResult { DocumentType = hint };

        try
        {
            // Convert PDF to image pages if needed
            byte[][] pages;
            if (extension == ".pdf")
                pages = await _pdf.ConvertToImagesAsync(data, ct);
            else
                pages = new[] { data };

            if (pages.Length == 0)
            {
                result.ErrorMessage = "No pages found in document.";
                return result;
            }

            // Use first page for OCR + QR, second for back side
            result.FrontImage = pages[0];
            if (pages.Length > 1) result.BackImage = pages[1];

            // QR decode
            result.QrCodeData = _qr.Decode(pages[0]);

            // OCR
            var (engText, hinText) = await _ocr.ExtractBilingualAsync(pages[0], ct);

            // Parse fields based on document type
            switch (hint)
            {
                case DocumentType.Aadhaar:
                    ParseAadhaar(engText, hinText, result);
                    break;
                case DocumentType.PAN:
                    ParsePan(engText, result);
                    break;
                case DocumentType.VoterID:
                    ParseVoter(engText, result);
                    break;
                case DocumentType.DrivingLicence:
                    ParseDL(engText, result);
                    break;
                case DocumentType.Passport:
                    ParsePassport(engText, result);
                    break;
                default:
                    ParseGeneric(engText, result);
                    break;
            }

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Extraction failed for {Type}", hint);
            result.ErrorMessage = ex.Message;
            result.IsSuccess = false;
        }

        return result;
    }

    // ── Field parsers ──────────────────────────────────────────────────────────

    private static void ParseAadhaar(string eng, string hin, DocumentExtractResult r)
    {
        // UID: 12 digit number (may be split with spaces)
        var uid = Regex.Match(eng, @"\b(\d{4}\s?\d{4}\s?\d{4})\b");
        if (uid.Success) r.AadhaarUID = uid.Value.Replace(" ", "");

        // VID: 16 digits
        var vid = Regex.Match(eng, @"\b(\d{4}\s?\d{4}\s?\d{4}\s?\d{4})\b");
        if (vid.Success && vid.Value.Replace(" ", "").Length == 16)
            r.AadhaarVID = vid.Value.Replace(" ", "");

        // DOB
        var dob = Regex.Match(eng, @"\bDOB[:\s]+(\d{2}/\d{2}/\d{4})\b");
        if (dob.Success) r.DateOfBirth = dob.Groups[1].Value;

        // Gender
        if (Regex.IsMatch(eng, @"\bMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Male";
        else if (Regex.IsMatch(eng, @"\bFEMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Female";

        // Name: line before UID usually
        var nameMatch = Regex.Match(eng, @"^([A-Z][a-zA-Z ]{2,40})\r?\n", RegexOptions.Multiline);
        if (nameMatch.Success) r.Name = nameMatch.Groups[1].Value.Trim();

        // Address: everything after "Address:" or "S/O" area
        var addrMatch = Regex.Match(eng, @"(?:Address|Addr)[:\s]+([\s\S]{10,200})(?=\d{4}\s?\d{4}\s?\d{4}|$)");
        if (addrMatch.Success) r.Address = addrMatch.Groups[1].Value.Trim();

        r.NameInRegionalLanguage = ExtractFirstLine(hin);
    }

    private static void ParsePan(string eng, DocumentExtractResult r)
    {
        var pan = Regex.Match(eng, @"\b([A-Z]{5}[0-9]{4}[A-Z])\b");
        if (pan.Success) r.PanNumber = pan.Value;

        var dob = Regex.Match(eng, @"\b(\d{2}/\d{2}/\d{4})\b");
        if (dob.Success) r.DateOfBirth = dob.Groups[1].Value;

        var lines = eng.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 3).ToArray();
        if (lines.Length > 0) r.Name = lines[0];
        if (lines.Length > 1) r.FatherName = lines[1];
    }

    private static void ParseVoter(string eng, DocumentExtractResult r)
    {
        var epic = Regex.Match(eng, @"\b([A-Z]{3}[0-9]{7})\b");
        if (epic.Success) r.EpicNumber = epic.Value;

        var dob = Regex.Match(eng, @"\b(\d{2}/\d{2}/\d{4})\b");
        if (dob.Success) r.DateOfBirth = dob.Groups[1].Value;

        if (Regex.IsMatch(eng, @"\bMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Male";
        else if (Regex.IsMatch(eng, @"\bFEMALE\b", RegexOptions.IgnoreCase)) r.Gender = "Female";

        var nameMatch = Regex.Match(eng, @"Name[:\s]+([A-Za-z ]{3,50})");
        if (nameMatch.Success) r.Name = nameMatch.Groups[1].Value.Trim();
    }

    private static void ParseDL(string eng, DocumentExtractResult r)
    {
        var dl = Regex.Match(eng, @"\b([A-Z]{2}[0-9]{2}\s?[0-9]{11})\b");
        if (dl.Success) r.DlNumber = dl.Value;
        var dob = Regex.Match(eng, @"\b(\d{2}-\d{2}-\d{4})\b");
        if (dob.Success) r.DateOfBirth = dob.Groups[1].Value;
    }

    private static void ParsePassport(string eng, DocumentExtractResult r)
    {
        // MRZ line
        var mrz = Regex.Match(eng, @"P<IND([A-Z<]{39})");
        if (mrz.Success) r.PassportNumber = mrz.Groups[1].Value[..9].Replace("<", "");
        var num = Regex.Match(eng, @"\b([A-Z][0-9]{7})\b");
        if (num.Success) r.PassportNumber = num.Value;
    }

    private static void ParseGeneric(string eng, DocumentExtractResult r)
    {
        var lines = eng.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 3).ToArray();
        if (lines.Length > 0) r.Name = lines[0];
    }

    private static string ExtractFirstLine(string text)
        => text.Split('\n').FirstOrDefault(l => l.Trim().Length > 2)?.Trim() ?? string.Empty;
}
