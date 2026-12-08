namespace SmartNova.Api.Extensions;

public static class HostEnvironmentExtensions
{
    /// <summary>Without a connection string the infrastructure falls back to an in-memory database.</summary>
    public static void EnsureDatabaseIsConfigured(this IHostEnvironment environment, IConfiguration configuration)
    {
        if (
            !environment.IsDevelopment()
            && !environment.IsEnvironment("Testing")
            && string.IsNullOrWhiteSpace(configuration.GetConnectionString("SmartNova"))
        )
            throw new InvalidOperationException("ConnectionStrings:SmartNova is required outside development.");
    }
}
