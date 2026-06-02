using TicketRush.Abstractions.Models;

namespace TicketRush.Abstractions;

public interface IEventGrain : IGrainWithIntegerKey
{
    Task SaveEvent(Event @event);
    Task<int> GetAvailableTickets();
    Task<decimal> GetPrice();
    Task<string?> BuyTicket(Guid userId);
    Task<List<string>> GetAllSoldTickets();
}