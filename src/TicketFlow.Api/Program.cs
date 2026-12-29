using System.Diagnostics;
using TicketFlow.Api.Health;
using TicketFlow.Api.Models;
using TicketFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TicketCatalogStore>();
builder.Services.AddSingleton<RequestMetricsTracker>();

// TODO (Milestone 1):
// Register differentiated health checks with tags:
// - "live": fast process self-check (no external dependencies)
// - "ready": ReadinessHealthCheck tagged with "ready"
builder.Services.AddHealthChecks()
    .AddCheck<ReadinessHealthCheck>("readiness", tags: ["ready"]);

var app = builder.Build();

var appVersion = Environment.GetEnvironmentVariable("APP_VERSION") ?? "0.1.0-local";
var appEnv = Environment.GetEnvironmentVariable("TICKETFLOW_ENV") ?? app.Environment.EnvironmentName;
var gitSha = Environment.GetEnvironmentVariable("GIT_SHA") ?? "local-dev";

// Request latency/error metrics & optional controlled latency simulation middleware
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;
    var isApiRequest = path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase);

    var sw = Stopwatch.StartNew();
    if (isApiRequest &&
        int.TryParse(Environment.GetEnvironmentVariable("SIMULATE_LATENCY_MS"), out var delayMs) &&
        delayMs > 0)
    {
        await Task.Delay(delayMs, context.RequestAborted);
    }

    await next();
    sw.Stop();

    if (isApiRequest)
    {
        var tracker = context.RequestServices.GetRequiredService<RequestMetricsTracker>();
        tracker.Record(sw.Elapsed.TotalMilliseconds, context.Response.StatusCode);
    }
});

// Core TicketFlow API endpoints
app.MapGet("/api/version", () => Results.Ok(new
{
    service = "TicketFlow.Api",
    version = appVersion,
    environment = appEnv,
    gitSha,
    utcTime = DateTimeOffset.UtcNow
}));

app.MapGet("/api/events", (TicketCatalogStore store) => Results.Ok(store.GetEvents()));

app.MapGet("/api/events/{id}", (string id, TicketCatalogStore store) =>
{
    var item = store.GetEventById(id);
    return item is null ? Results.NotFound(new { error = $"Event '{id}' not found." }) : Results.Ok(item);
});

app.MapPost("/api/reservations", (ReservationRequest request, TicketCatalogStore store) =>
{
    var (receipt, error) = store.CreateReservation(request);
    return error is not null ? Results.BadRequest(new { error }) : Results.Created($"/api/reservations/{receipt!.ConfirmationCode}", receipt);
});

app.MapGet("/api/reservations", (TicketCatalogStore store) => Results.Ok(store.GetRecentReservations()));

// Starter naive health endpoint (intentionally incomplete for Lesson 02 Milestone 1!)
// TODO (Milestone 1):
// 1. Expose /health/live  (Predicate = check => check.Tags.Contains("live")) returning JSON { status, checks, timestampUtc }
// 2. Expose /health/ready (Predicate = check => check.Tags.Contains("ready")) returning JSON { status, checks, timestampUtc } with HTTP 503 when Unhealthy
// 3. Expose /metrics      returning RequestMetricsTracker.GetSnapshot(appVersion, appEnv) as JSON
app.MapGet("/health/ready", () => Results.Ok(new
{
    status = "Healthy",
    warning = "TODO (Milestone 1): Naive endpoint - always returns 200 Healthy!"
}));

app.Run();
