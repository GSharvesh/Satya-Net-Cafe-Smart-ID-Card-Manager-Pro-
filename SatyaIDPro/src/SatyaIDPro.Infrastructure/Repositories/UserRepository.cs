using Microsoft.EntityFrameworkCore;
using SatyaIDPro.Database;
using SatyaIDPro.Domain.Entities;

namespace SatyaIDPro.Infrastructure.Repositories;

public class UserRepository : BaseRepository<AppUser>
{
    public UserRepository(SatyaDbContext db) : base(db) { }

    public async Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => await _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
}
