using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Domain.Entities;

namespace SatyaIDPro.Application.Interfaces;

public interface IPrintService
{
    Task<IEnumerable<string>> GetAvailablePrintersAsync();
    Task<bool> PrintJobAsync(PrintJob job, PrintOptions options, CancellationToken ct = default);
    Task<byte[]> RenderPreviewAsync(PrintJob job, PrintOptions options, CancellationToken ct = default);
    Task<bool> TestPrintAsync(string printerName, CancellationToken ct = default);
}
