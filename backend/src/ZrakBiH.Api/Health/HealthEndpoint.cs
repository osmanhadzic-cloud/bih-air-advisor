using ZrakBiH.Api.Data;

namespace ZrakBiH.Api.Health;

public record HealthResponse(string Status, string Database);

public static class HealthEndpoint
{
    // Leaves room to answer within the 5 seconds the spec allows.
    private static readonly TimeSpan DatabaseTimeout = TimeSpan.FromSeconds(3);

    public static void MapHealth(this IEndpointRouteBuilder app) => app.MapGet("/health", CheckAsync);

    private static async Task<IResult> CheckAsync(AppDbContext db, CancellationToken requestAborted)
    {
        return await CanConnectAsync(db, requestAborted)
            ? Results.Ok(new HealthResponse("healthy", "up"))
            : Results.Json(
                new HealthResponse("unhealthy", "down"),
                statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<bool> CanConnectAsync(AppDbContext db, CancellationToken requestAborted)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(requestAborted);
        timeout.CancelAfter(DatabaseTimeout);

        try
        {
            return await db.Database.CanConnectAsync(timeout.Token);
        }
        catch (OperationCanceledException) when (!requestAborted.IsCancellationRequested)
        {
            return false;
        }
    }
}
