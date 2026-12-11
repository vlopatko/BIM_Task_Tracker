using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Tracker.Infrastructure;

namespace Tracker.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer database = new PostgreSqlBuilder("postgres:17-alpine").Build();
    private ServiceProvider services = null!;

    public async Task InitializeAsync()
    {
        await database.StartAsync();
        services = new ServiceCollection()
            .AddInfrastructure(database.GetConnectionString())
            .BuildServiceProvider(validateScopes: true);

        await using var scope = CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackerDbContext>();
        await db.Database.MigrateAsync();
    }

    public AsyncServiceScope CreateScope() => services.CreateAsyncScope();

    public async Task DisposeAsync()
    {
        if (services is not null)
            await services.DisposeAsync();

        await database.DisposeAsync();
    }
}
