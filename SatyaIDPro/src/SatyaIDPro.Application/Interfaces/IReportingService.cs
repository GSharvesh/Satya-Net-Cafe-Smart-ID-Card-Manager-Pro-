using SatyaIDPro.Application.DTOs;

namespace SatyaIDPro.Application.Interfaces;

public interface IReportingService
{
    Task<DashboardStats> GetDashboardStatsAsync(CancellationToken ct = default);
    Task<byte[]> GenerateDailyReportPdfAsync(DateTime date, CancellationToken ct = default);
    Task<byte[]> GenerateMonthlyReportPdfAsync(int year, int month, CancellationToken ct = default);
    Task<byte[]> ExportCustomersCsvAsync(CancellationToken ct = default);
}
