using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Database;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Interfaces;
using SatyaIDPro.Infrastructure.Repositories;
using SatyaIDPro.Infrastructure.Services;

namespace SatyaIDPro.Infrastructure;

/// <summary>Infrastructure layer DI registration.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string dbPath)
    {
        services.AddDbContext<SatyaDbContext>(opts =>
            opts.UseSqlite($"Data Source={dbPath}"));

        // Generic repository
        services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));

        // Specialized repositories
        services.AddScoped<CustomerRepository>();
        services.AddScoped<PrintJobRepository>();
        services.AddScoped<UserRepository>();

        // Application services implemented in Infrastructure
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IReportingService, ReportingService>();
        services.AddScoped<IBackupService>(sp =>
            new BackupService(dbPath,
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<BackupService>>()));

        return services;
    }
}
