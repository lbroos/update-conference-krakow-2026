using TicketRush.Abstractions.Models;

namespace TicketRush.Abstractions;

public interface IShopGrain : IGrainWithGuidKey
{
    Task<Customer[]> GetCustomers();

    Task UpdateCustomers(Customer customer);
    
    Task<Event[]> GetEvents();
    
    Task UpdateEvents(Event @event);
}