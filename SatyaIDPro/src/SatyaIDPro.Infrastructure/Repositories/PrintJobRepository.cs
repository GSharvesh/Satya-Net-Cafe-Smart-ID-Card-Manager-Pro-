using Microsoft.EntityFrameworkCore;
using SatyaIDPro.Database;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Infrastructure.Repositories;

/// <summary>PrintJob-specific queries.</summary>
public class PrintJobRepository : BaseRepository<PrintJob>
{
    public PrintJobRepository(SatyaDbContext db) : base(db) { }

    public async Task<IEnumerable<PrintJob>> GetTodayJobsAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;
        return await _db.PrintJobs
            .Include(j => j.Customer)
            .Where(j => j.CreatedAt.Date == today)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<PrintJob>> GetByCustomerAsync(int customerId, CancellationToken ct = default)
        => await _db.PrintJobs
            .Where(j => j.CustomerId == customerId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<PrintJob>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        => await _db.PrintJobs
            .Include(j => j.Customer)
            .Where(j => j.CreatedAt >= from && j.CreatedAt <= to)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(ct);

    public async Task<DocumentType?> GetMostPrintedTypeAsync(CancellationToken ct = default)
    {
        var result = await _db.PrintJobs
            .GroupBy(j => j.DocumentType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .FirstOrDefaultAsync(ct);
        return result?.Type;
    }

    public async Task<int> GetTodayCountAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;
        return await _db.PrintJobs.CountAsync(j => j.CreatedAt.Date == today, ct);
    }
}
