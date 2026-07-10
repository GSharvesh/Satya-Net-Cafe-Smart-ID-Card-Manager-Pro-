using Microsoft.EntityFrameworkCore;
using SatyaIDPro.Database;
using SatyaIDPro.Domain.Entities;

namespace SatyaIDPro.Infrastructure.Repositories;

/// <summary>Customer-specific query helpers on top of the generic repository.</summary>
public class CustomerRepository : BaseRepository<Customer>
{
    public CustomerRepository(SatyaDbContext db) : base(db) { }

    /// <summary>Full-text search by name, phone, or any document number in linked jobs.</summary>
    public async Task<IEnumerable<Customer>> SearchAsync(string query, CancellationToken ct = default)
    {
        var q = query.Trim().ToLower();
        return await _db.Customers
            .Include(c => c.PrintJobs)
            .Where(c =>
                c.Name.ToLower().Contains(q) ||
                c.Phone.Contains(q) ||
                c.PrintJobs.Any(j => j.DocumentNumber != null && j.DocumentNumber.Contains(q)))
            .OrderByDescending(c => c.UpdatedAt)
            .Take(200)
            .ToListAsync(ct);
    }

    /// <summary>Recent customers, ordered by last activity.</summary>
    public async Task<IEnumerable<Customer>> GetRecentAsync(int count = 10, CancellationToken ct = default)
        => await _db.Customers
            .Include(c => c.PrintJobs)
            .OrderByDescending(c => c.UpdatedAt)
            .Take(count)
            .ToListAsync(ct);
}
