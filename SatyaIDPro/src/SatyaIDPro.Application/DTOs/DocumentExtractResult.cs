using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Application.DTOs;

/// <summary>All data extracted from a scanned / imported document.</summary>
public class DocumentExtractResult
{
    public DocumentType DocumentType { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }

    // Common fields
    public string? Name { get; set; }
    public string? NameInRegionalLanguage { get; set; }
    public string? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public string? FatherName { get; set; }

    // Document-specific identifiers
    public string? AadhaarUID { get; set; }
    public string? AadhaarVID { get; set; }
    public string? PanNumber { get; set; }
    public string? EpicNumber { get; set; }
    public string? DlNumber { get; set; }
    public string? PassportNumber { get; set; }
    public string? AbhaNumber { get; set; }
    public string? EShramNumber { get; set; }

    // Images (as byte arrays ready for display)
    public byte[]? Photo { get; set; }
    public byte[]? Signature { get; set; }
    public byte[]? FrontImage { get; set; }
    public byte[]? BackImage { get; set; }

    // QR / Barcode raw data
    public string? QrCodeData { get; set; }
    public string? BarcodeData { get; set; }

    // File paths for the original import
    public string? SourceFilePath { get; set; }
}
