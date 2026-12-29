using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using TicketFlow.Api.Health;
using TicketFlow.Api.Models;
using TicketFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TicketCatalogStore>();
builder.Services.AddSingleton<RequestMetricsTracker>();

builder.Services.AddHealthChecks()
    .AddCheck("liveness", () => HealthCheckResult.Healthy("Process is alive."), tags: ["live"])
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

// Differentiated health probes and metrics baseline endpoint (Milestone 1)
static Task WriteHealthJsonResponse(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";
    var payload = new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description
        }),
        timestampUtc = DateTimeOffset.UtcNow
    };
    return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
    ResponseWriter = WriteHealthJsonResponse
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = WriteHealthJsonResponse
});

app.MapGet("/metrics", (RequestMetricsTracker tracker) =>
    Results.Ok(tracker.GetSnapshot(appVersion, appEnv)));

app.Run();
