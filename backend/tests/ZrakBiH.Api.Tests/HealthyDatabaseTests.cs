using System.Net;
using Testcontainers.PostgreSql;

namespace ZrakBiH.Api.Tests;

public sealed class HealthyDatabaseTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:16").Build();

    public Task InitializeAsync() => _database.StartAsync();

    public Task DisposeAsync() => _database.DisposeAsync().AsTask();

    [Fact]
    public async Task Health_returns_200_when_database_is_up()
    {
        using var factory = new ApiFactory(_database.GetConnectionString());
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            """{"status":"healthy","database":"up"}""",
            await response.Content.ReadAsStringAsync());
    }
}
