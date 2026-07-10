using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SatyaIDPro.Database;
using SatyaIDPro.Domain.Interfaces;

namespace SatyaIDPro.Infrastructure.Repositories;

/// <summary>Generic EF Core repository implementation.</summary>
public class BaseRepository<T> : IRepository<T> where T : class
{
    protected readonly SatyaDbContext _db;
    protected readonly DbSet<T> _set;

    public BaseRepository(SatyaDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _set.FindAsync(new object[] { id }, ct);

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        => await _set.ToListAsync(ct);

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => await _set.Where(predicate).ToListAsync(ct);

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        var entry = await _set.AddAsync(entity, ct);
        await _db.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        _set.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);
        if (entity is not null)
        {
            _set.Remove(entity);
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        => predicate is null
            ? await _set.CountAsync(ct)
            : await _set.CountAsync(predicate, ct);
}
