using Microsoft.EntityFrameworkCore;
using SatyaIDPro.Domain.Entities;

namespace SatyaIDPro.Database;

/// <summary>EF Core DbContext for SATYA ID PRO. Uses SQLite.</summary>
public class SatyaDbContext : DbContext
{
    public SatyaDbContext(DbContextOptions<SatyaDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<AppSettings> Settings => Set<AppSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer
        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.Phone).HasMaxLength(20);
            e.HasIndex(x => x.Phone);
            e.HasIndex(x => x.Name);
        });

        // PrintJob
        modelBuilder.Entity<PrintJob>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Customer)
             .WithMany(c => c.PrintJobs)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => x.DocumentNumber);
            e.HasIndex(x => x.CreatedAt);
        });

        // AppUser
        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).IsRequired().HasMaxLength(100);
            e.HasIndex(x => x.Username).IsUnique();
        });

        // ActivityLog
        modelBuilder.Entity<ActivityLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User)
             .WithMany(u => u.ActivityLogs)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // AppSettings – single row
        modelBuilder.Entity<AppSettings>(e =>
        {
            e.HasKey(x => x.Id);
        });

        // Seed default admin + settings
        modelBuilder.Entity<AppUser>().HasData(new AppUser
        {
            Id = 1,
            Username = "admin",
            PasswordHash = BCryptHash("admin123"),
            Role = Domain.Enums.UserRole.Admin,
            IsActive = true,
            CreatedAt = new DateTime(2024, 1, 1)
        });

        modelBuilder.Entity<AppSettings>().HasData(new AppSettings
        {
            Id = 1,
            Theme = Domain.Enums.AppTheme.Light,
            Language = "en-IN",
            PrintDpi = 300,
            AutoBackup = true,
            OperatorName = "Operator",
            ShopName = "Satya Digital Services"
        });
    }

    /// <summary>Simple BCrypt-compatible hash placeholder (replace with real BCrypt NuGet).</summary>
    private static string BCryptHash(string password)
        => Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(
               System.Text.Encoding.UTF8.GetBytes(password + "satya_salt")));
}
