namespace TicketFlow.Api.Models;

public sealed record EventItem(
    string Id,
    string Title,
    string Venue,
    DateTimeOffset StartsAtUtc,
    decimal PriceUsd,
    int AvailableSeats);

public sealed record ReservationRequest(
    string EventId,
    string CustomerName,
    int Quantity);

public sealed record ReservationReceipt(
    string ConfirmationCode,
    string EventId,
    string EventTitle,
    string CustomerName,
    int Quantity,
    decimal TotalUsd,
    DateTimeOffset ReservedAtUtc);

public sealed record MetricsSnapshot(
    string Version,
    string Environment,
    long TotalRequests,
    long FailedRequests,
    double ErrorRatePercent,
    double P95LatencyMs,
    double WorkingSetMb,
    double UptimeSeconds);
