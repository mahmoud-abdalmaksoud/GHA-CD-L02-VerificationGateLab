using TicketFlow.Api.Models;
using TicketFlow.Api.Services;
using Xunit;

namespace TicketFlow.UnitTests;

public sealed class TicketCatalogStoreTests
{
    [Fact]
    public void GetEvents_ReturnsSeededEvents()
    {
        var store = new TicketCatalogStore();

        var events = store.GetEvents();

        Assert.NotEmpty(events);
        Assert.Contains(events, e => e.Id == "evt-devops-summit");
    }

    [Fact]
    public void CreateReservation_ValidRequest_DecrementsSeatsAndReturnsConfirmation()
    {
        var store = new TicketCatalogStore();
        var initialSeats = store.GetEventById("evt-devops-summit")!.AvailableSeats;

        var (receipt, error) = store.CreateReservation(
            new ReservationRequest("evt-devops-summit", "Ahmed Engineer", 2));

        Assert.Null(error);
        Assert.NotNull(receipt);
        Assert.StartsWith("TF-", receipt!.ConfirmationCode);
        Assert.Equal(initialSeats - 2, store.GetEventById("evt-devops-summit")!.AvailableSeats);
    }

    [Fact]
    public void CreateReservation_InvalidQuantity_ReturnsError()
    {
        var store = new TicketCatalogStore();

        var (receipt, error) = store.CreateReservation(
            new ReservationRequest("evt-devops-summit", "Ahmed", 0));

        Assert.Null(receipt);
        Assert.NotNull(error);
    }
}
