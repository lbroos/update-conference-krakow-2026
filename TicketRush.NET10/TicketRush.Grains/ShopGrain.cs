using Microsoft.Extensions.Logging;
using Orleans.Concurrency;
using Orleans.Streams;
using TicketRush.Abstractions;
using TicketRush.Abstractions.Models;

namespace Grains;

[ImplicitStreamSubscription("shop")]
public class ShopGrain : Grain, IShopGrain
{
    private IPersistentState<List<Event>> _events;
    private IPersistentState<List<Customer>> _customers;
    private readonly ILogger<ShopGrain> _logger;

    public ShopGrain(
        [PersistentState("events", "grainState")] IPersistentState<List<Event>> events,
        [PersistentState("customers", "grainState")] IPersistentState<List<Customer>> customers,
        ILogger<ShopGrain> logger)
    {
        _events = events;
        _customers = customers;
        _logger = logger;
    }
    
    public override async Task OnActivateAsync(CancellationToken _)
    {
        var streamProvider = this.GetStreamProvider("shop");
        var newCustomerStreamId = StreamId.Create("new_customer", this.GetPrimaryKey());
        var customerStream = streamProvider.GetStream<Customer>(newCustomerStreamId);

        await customerStream.SubscribeAsync(
            async (data, token) =>
            {
                Console.WriteLine($"New customer added to shopGrain {this.GetPrimaryKey()}");
                await UpdateCustomers(data);
            });
        
        var newEventStreamId = StreamId.Create("new_event", this.GetPrimaryKey());
        var eventStream = streamProvider.GetStream<Event>(newEventStreamId);

        await eventStream.SubscribeAsync(
            async (data, token) =>
            {
                await UpdateEvents(data);
            });
    }
    
    public async Task<Customer[]> GetCustomers()
    {
        await _customers.ReadStateAsync();
        return _customers.State.ToArray();
    }

    public async Task UpdateCustomers(Customer customer)
    {
        if (_customers.State.All(x => x.Id != customer.Id))
        {
            _customers.State.Add(customer);
            await _customers.WriteStateAsync();
        }
    }

    public async Task<Event[]> GetEvents()
    {
        await _events.ReadStateAsync();
        return _events.State.ToArray();
    }

    public async Task UpdateEvents(Event @event)
    {
        if (_events.State.All(x => x.Id != @event.Id))
        {
            _events.State.Add(@event);
            await _events.WriteStateAsync();
        }
    }
}