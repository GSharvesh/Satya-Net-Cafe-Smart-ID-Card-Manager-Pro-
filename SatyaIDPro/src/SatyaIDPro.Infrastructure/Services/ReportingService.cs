using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;
using System.Text;

namespace SatyaIDPro.Infrastructure.Services;

public class ReportingService : IReportingService
{
    private readonly CustomerRepository _customers;
    private readonly PrintJobRepository _jobs;
    private readonly ILogger<ReportingService> _logger;

    public ReportingService(CustomerRepository customers, PrintJobRepository jobs, ILogger<ReportingService> logger)
    {
        _customers = customers;
        _jobs = jobs;
        _logger = logger;
    }

    public async Task<DashboardStats> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        var todayJobs = (await _jobs.GetTodayJobsAsync(ct)).ToList();
        var pending = await _jobs.CountAsync(j => j.Status == JobStatus.Pending, ct);
        var recent = await _customers.GetRecentAsync(5, ct);
        var mostPrinted = await _jobs.GetMostPrintedTypeAsync(ct);
        var totalCustomers = await _customers.CountAsync(null, ct);
        var totalPrints = await _jobs.CountAsync(null, ct);

        return new DashboardStats
        {
            TodayPrints = todayJobs.Count,
            TodayCustomers = todayJobs.Select(j => j.CustomerId).Distinct().Count(),
            MostPrintedCard = mostPrinted,
            PendingJobs = pending,
            RecentCustomers = recent,
            TotalCustomers = totalCustomers,
            TotalPrints = totalPrints,
            SoftwareVersion = "1.0.0",
            LicenseInfo = "Active",
            DatabaseStatus = "OK"
        };
    }

    public async Task<byte[]> GenerateDailyReportPdfAsync(DateTime date, CancellationToken ct = default)
    {
        var jobs = await _jobs.GetByDateRangeAsync(date.Date, date.Date.AddDays(1), ct);
        return BuildTextReport($"Daily Report – {date:dd MMM yyyy}", jobs.ToList());
    }

    public async Task<byte[]> GenerateMonthlyReportPdfAsync(int year, int month, CancellationToken ct = default)
    {
        var from = new DateTime(year, month, 1);
        var jobs = await _jobs.GetByDateRangeAsync(from, from.AddMonths(1), ct);
        return BuildTextReport($"Monthly Report – {from:MMMM yyyy}", jobs.ToList());
    }

    public async Task<byte[]> ExportCustomersCsvAsync(CancellationToken ct = default)
    {
        var customers = await _customers.GetAllAsync(ct);
        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,Phone,Email,Address,CreatedAt");
        foreach (var c in customers)
            sb.AppendLine($"{c.Id},{Esc(c.Name)},{Esc(c.Phone)},{Esc(c.Email)},{Esc(c.Address)},{c.CreatedAt:yyyy-MM-dd}");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static byte[] BuildTextReport(string title, List<Domain.Entities.PrintJob> jobs)
    {
        var sb = new StringBuilder();
        sb.AppendLine(title);
        sb.AppendLine(new string('=', 60));
        sb.AppendLine($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}");
        sb.AppendLine($"Total Jobs: {jobs.Count}");
        sb.AppendLine();
        foreach (var j in jobs)
            sb.AppendLine($"  [{j.Id}] {j.DocumentType,-15} {j.DocumentNumber,-20} {j.CreatedAt:HH:mm}");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string Esc(string? s) => s is null ? "" : $"\"{s.Replace("\"", "\"\"")}\"";
}
