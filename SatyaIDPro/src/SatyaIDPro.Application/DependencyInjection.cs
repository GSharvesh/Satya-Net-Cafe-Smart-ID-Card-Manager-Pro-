using Microsoft.Extensions.DependencyInjection;

namespace SatyaIDPro.Application;

/// <summary>Application layer DI — only registers things that live in Application.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // All concrete service implementations live in Infrastructure to avoid circular deps.
        // Interfaces are defined here; registrations happen in Infrastructure.DependencyInjection.
        return services;
    }
}
