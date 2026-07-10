using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Application.Interfaces;

/// <summary>Detects and extracts all fields from a scanned/imported document image or PDF.</summary>
public interface IDocumentDetectionService
{
    Task<DocumentExtractResult> ExtractAsync(string filePath, DocumentType hint, CancellationToken ct = default);
    Task<DocumentExtractResult> ExtractFromBytesAsync(byte[] data, string extension, DocumentType hint, CancellationToken ct = default);
}
