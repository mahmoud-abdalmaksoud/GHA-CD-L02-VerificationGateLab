using System.Collections.Concurrent;
using TicketFlow.Api.Models;

namespace TicketFlow.Api.Services;

public sealed class TicketCatalogStore
{
    private readonly ConcurrentDictionary<string, EventItem> _events = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentQueue<ReservationReceipt> _reservations = new();
    private readonly DateTimeOffset _startedAtUtc = DateTimeOffset.UtcNow;

    public TicketCatalogStore()
    {
        SeedDefaults();
    }

    public DateTimeOffset StartedAtUtc => _startedAtUtc;

    public IReadOnlyCollection<EventItem> GetEvents() =>
        _events.Values.OrderBy(e => e.StartsAtUtc).ToArray();

    public EventItem? GetEventById(string id) =>
        _events.TryGetValue(id, out var item) ? item : null;

    public (ReservationReceipt? Receipt, string? Error) CreateReservation(ReservationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
            return (null, "CustomerName is required.");

        if (request.Quantity is < 1 or > 10)
            return (null, "Quantity must be between 1 and 10.");

        if (!_events.TryGetValue(request.EventId, out var current))
            return (null, $"Event '{request.EventId}' was not found.");

        if (current.AvailableSeats < request.Quantity)
            return (null, "Not enough seats available.");

        var updated = current with { AvailableSeats = current.AvailableSeats - request.Quantity };
        _events[current.Id] = updated;

        var receipt = new ReservationReceipt(
            ConfirmationCode: $"TF-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            EventId: current.Id,
            EventTitle: current.Title,
            CustomerName: request.CustomerName.Trim(),
            Quantity: request.Quantity,
            TotalUsd: current.PriceUsd * request.Quantity,
            ReservedAtUtc: DateTimeOffset.UtcNow);

        _reservations.Enqueue(receipt);
        return (receipt, null);
    }

    public IReadOnlyCollection<ReservationReceipt> GetRecentReservations() =>
        _reservations.Reverse().Take(20).ToArray();

    private void SeedDefaults()
    {
        var items = new[]
        {
            new EventItem("evt-devops-summit", "DevOps & Continuous Delivery Summit", "Cairo Tech Arena", DateTimeOffset.UtcNow.AddDays(14), 79.00m, 120),
            new EventItem("evt-dotnet-conf", ".NET 10 Architecture Live", "Alexandria Hall", DateTimeOffset.UtcNow.AddDays(28), 59.00m, 85),
            new EventItem("evt-angular-day", "Modern Angular & Playwright Day", "Giza Innovation Hub", DateTimeOffset.UtcNow.AddDays(42), 45.00m, 60)
        };

        foreach (var item in items)
            _events[item.Id] = item;
    }
}
