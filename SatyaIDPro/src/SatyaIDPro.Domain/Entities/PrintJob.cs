using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Domain.Entities;

/// <summary>Represents a single card print job.</summary>
public class PrintJob
{
    public int Id { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DocumentType DocumentType { get; set; }
    public string? DocumentNumber { get; set; }   // UID / PAN / EPIC etc.

    public string? ExtractedJson { get; set; }    // JSON blob of all extracted fields
    public string? FrontImagePath { get; set; }
    public string? BackImagePath { get; set; }
    public string? PhotoPath { get; set; }
    public string? OutputPdfPath { get; set; }

    public PrintLayout Layout { get; set; } = PrintLayout.Single;
    public PrintSide Side { get; set; } = PrintSide.Both;

    public JobStatus Status { get; set; } = JobStatus.Pending;
    public int PrintCount { get; set; } = 0;
    public string? OperatorName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PrintedAt { get; set; }
    public string? Remarks { get; set; }
}
