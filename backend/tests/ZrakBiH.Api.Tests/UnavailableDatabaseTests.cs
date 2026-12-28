using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace ZrakBiH.Api.Tests;

public sealed class UnavailableDatabaseTests
{
    [Fact]
    public async Task Health_returns_503_when_database_refuses_connections()
    {
        // Nothing listens on port 1.
        await AssertUnhealthyWithinFiveSeconds(port: 1);
    }

    [Fact]
    public async Task Health_returns_503_in_time_when_database_does_not_answer()
    {
        // Accepts connections but never replies.
        using var silentServer = new TcpListener(IPAddress.Loopback, 0);
        silentServer.Start();

        await AssertUnhealthyWithinFiveSeconds(((IPEndPoint)silentServer.LocalEndpoint).Port);
    }

    private static async Task AssertUnhealthyWithinFiveSeconds(int port)
    {
        using var factory = new ApiFactory(
            $"Host=127.0.0.1;Port={port};Database=test;Username=test;Password=test");
        using var client = factory.CreateClient();

        var timer = Stopwatch.StartNew();
        using var response = await client.GetAsync("/health");
        timer.Stop();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(
            """{"status":"unhealthy","database":"down"}""",
            await response.Content.ReadAsStringAsync());
        Assert.True(timer.Elapsed < TimeSpan.FromSeconds(5), $"Took {timer.Elapsed}.");
    }
}
