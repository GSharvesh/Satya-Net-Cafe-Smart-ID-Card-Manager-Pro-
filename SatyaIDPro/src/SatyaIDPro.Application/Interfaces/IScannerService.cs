using SatyaIDPro.Application.DTOs;

namespace SatyaIDPro.Application.Interfaces;

public interface IScannerService
{
    Task<IEnumerable<string>> GetAvailableScannersAsync();
    Task<byte[]> ScanAsync(string scannerName, ScanOptions options, CancellationToken ct = default);
    Task<bool> IsAvailableAsync(string scannerName, CancellationToken ct = default);
}
