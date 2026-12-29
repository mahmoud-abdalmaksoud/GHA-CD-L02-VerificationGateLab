using Microsoft.Extensions.Diagnostics.HealthChecks;
using TicketFlow.Api.Services;

namespace TicketFlow.Api.Health;

/// <summary>
/// Milestone 1 (TODO):
/// Implement a genuine Readiness Health Check that distinguishes startup/dependency readiness
/// from process liveness.
///
/// Requirements:
/// 1. Read STARTUP_DELAY_SECONDS (default 0) and compare with TicketCatalogStore.StartedAtUtc.
///    If the app is still warming up / initializing, return HealthCheckResult.Unhealthy("Application is still initializing.").
/// 2. Read SIMULATE_DEP_DOWN (default "false").
///    If "true" (case-insensitive), return HealthCheckResult.Unhealthy("Simulated backing dependency is unavailable.").
/// 3. Verify TicketCatalogStore.GetEvents().Count > 0.
/// 4. Otherwise return HealthCheckResult.Healthy("TicketFlow API is ready to serve traffic.").
/// </summary>
public sealed class ReadinessHealthCheck : IHealthCheck
{
    private readonly TicketCatalogStore _store;
    private readonly IConfiguration _configuration;

    public ReadinessHealthCheck(TicketCatalogStore store, IConfiguration configuration)
    {
        _store = store;
        _configuration = configuration;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (int.TryParse(_configuration["STARTUP_DELAY_SECONDS"], out var startupDelaySeconds) &&
            startupDelaySeconds > 0 &&
            (DateTimeOffset.UtcNow - _store.StartedAtUtc).TotalSeconds < startupDelaySeconds)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Application is still initializing."));
        }

        if (string.Equals(_configuration["SIMULATE_DEP_DOWN"], "true", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Simulated backing dependency is unavailable."));
        }

        if (_store.GetEvents().Count == 0)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Catalog store is empty."));
        }

        return Task.FromResult(HealthCheckResult.Healthy("TicketFlow API is ready to serve traffic."));
    }
}
