using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SatyaIDPro.Database;

/// <summary>Design-time factory used by EF Core tools (dotnet ef migrations).</summary>
public class SatyaDbContextFactory : IDesignTimeDbContextFactory<SatyaDbContext>
{
    public SatyaDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SatyaDbContext>();
        optionsBuilder.UseSqlite("Data Source=SatyaIDPro_design.db");
        return new SatyaDbContext(optionsBuilder.Options);
    }
}
