using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Application.DTOs;

public class DashboardStats
{
    public int TodayPrints { get; set; }
    public int TodayCustomers { get; set; }
    public DocumentType? MostPrintedCard { get; set; }
    public int PendingJobs { get; set; }
    public IEnumerable<Customer> RecentCustomers { get; set; } = Enumerable.Empty<Customer>();
    public string PrinterStatus { get; set; } = "Unknown";
    public string ScannerStatus { get; set; } = "Unknown";
    public string DatabaseStatus { get; set; } = "OK";
    public string SoftwareVersion { get; set; } = "1.0.0";
    public string LicenseInfo { get; set; } = "Active";
    public int TotalCustomers { get; set; }
    public int TotalPrints { get; set; }
}
