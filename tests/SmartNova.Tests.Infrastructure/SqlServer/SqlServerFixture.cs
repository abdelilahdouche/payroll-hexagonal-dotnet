using Testcontainers.MsSql;

namespace SmartNova.Tests.Infrastructure.SqlServer;

/// <summary>One SQL Server container for all the tests of the collection (starting it takes several seconds). Each test uses its own company, so they do not see each other.</summary>
public sealed class SqlServerFixture : IAsyncLifetime
{
    private MsSqlContainer? _container;

    public string ConnectionString =>
        _container?.GetConnectionString()
        ?? throw new InvalidOperationException("The SQL Server container is not started.");

    public async Task InitializeAsync()
    {
        // No Docker: the tests are skipped by DockerFact, there is nothing to start
        if (!DockerFactAttribute.IsAvailable)
            return;

        _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
        await _container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
            await _container.DisposeAsync();
    }
}
