namespace SmartNova.Infrastructure;

public static class DatabaseInitializer
{
    /// <summary>Creates the schema from the model (in memory or SQL Server).</summary>
    public static async Task InitializeSmartNovaDatabaseAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default
    )
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SmartNovaDbContext>();
        await context.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);
    }
}
