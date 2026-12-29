using System.Collections.Concurrent;
using System.Diagnostics;
using TicketFlow.Api.Models;

namespace TicketFlow.Api.Services;

public sealed class RequestMetricsTracker
{
    private const int MaxSamples = 500;
    private readonly ConcurrentQueue<double> _latenciesMs = new();
    private readonly DateTimeOffset _startedAtUtc = DateTimeOffset.UtcNow;
    private long _totalRequests;
    private long _failedRequests;

    public void Record(double durationMs, int statusCode)
    {
        Interlocked.Increment(ref _totalRequests);
        if (statusCode >= 500)
            Interlocked.Increment(ref _failedRequests);

        _latenciesMs.Enqueue(durationMs);
        while (_latenciesMs.Count > MaxSamples && _latenciesMs.TryDequeue(out _)) { }
    }

    public MetricsSnapshot GetSnapshot(string version, string environment)
    {
        var total = Interlocked.Read(ref _totalRequests);
        var failed = Interlocked.Read(ref _failedRequests);
        var samples = _latenciesMs.ToArray();
        Array.Sort(samples);

        double p95 = 0;
        if (samples.Length > 0)
        {
            var idx = (int)Math.Ceiling(samples.Length * 0.95) - 1;
            idx = Math.Clamp(idx, 0, samples.Length - 1);
            p95 = Math.Round(samples[idx], 2);
        }

        var errorRate = total == 0 ? 0.0 : Math.Round((double)failed / total * 100.0, 2);
        var workingSetMb = Math.Round(Process.GetCurrentProcess().WorkingSet64 / (1024.0 * 1024.0), 2);
        var uptimeSeconds = Math.Round((DateTimeOffset.UtcNow - _startedAtUtc).TotalSeconds, 1);

        return new MetricsSnapshot(
            Version: version,
            Environment: environment,
            TotalRequests: total,
            FailedRequests: failed,
            ErrorRatePercent: errorRate,
            P95LatencyMs: p95,
            WorkingSetMb: workingSetMb,
            UptimeSeconds: uptimeSeconds);
    }
}
