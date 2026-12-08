using Microsoft.Extensions.DependencyInjection.Extensions;
using SmartNova.Application.Ports;
using SmartNova.Infrastructure.Security;

namespace SmartNova.Api.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>The infrastructure registers the company scope as a singleton (one company per process, right for a desktop client).</summary>
    public static IServiceCollection UseCompanyScopePerRequest(this IServiceCollection services)
    {
        services.RemoveAll<DefaultCompanyScopeProvider>();
        services.RemoveAll<ICompanyScopeProvider>();
        services.RemoveAll<ICompanyScopeSelector>();
        services.AddScoped<DefaultCompanyScopeProvider>();
        services.AddScoped<ICompanyScopeProvider>(sp => sp.GetRequiredService<DefaultCompanyScopeProvider>());
        services.AddScoped<ICompanyScopeSelector>(sp => sp.GetRequiredService<DefaultCompanyScopeProvider>());
        return services;
    }
}
