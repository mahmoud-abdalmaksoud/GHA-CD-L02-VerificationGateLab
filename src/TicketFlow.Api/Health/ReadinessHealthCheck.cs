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
        // TODO (Milestone 1): Replace this naive placeholder implementation.
        // Currently it always returns Healthy even if SIMULATE_DEP_DOWN=true or during STARTUP_DELAY_SECONDS!
        _ = _store;
        _ = _configuration;
        return Task.FromResult(HealthCheckResult.Healthy("PLACEHOLDER: Readiness check not yet implemented."));
    }
}
