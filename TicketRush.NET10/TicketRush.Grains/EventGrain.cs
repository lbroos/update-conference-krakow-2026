using Microsoft.Extensions.Logging;
using TicketRush.Abstractions;
using TicketRush.Abstractions.Models;

namespace Grains;

public class EventGrain : Grain, IEventGrain
{
    private readonly ILogger<EventGrain> _logger;
    private readonly IPersistentState<Event> _event;
    private readonly IPersistentState<List<string>> _soldTickets;
    private readonly IGrainFactory _grainFactory;

    public EventGrain(
        [PersistentState("event", "grainState")] IPersistentState<Event> @event,
        [PersistentState("soldTickets", "grainState")] IPersistentState<List<string>> soldTickets,
        IGrainFactory grainFactory,
        ILogger<EventGrain> logger)
    {
        _event = @event;
        _soldTickets = soldTickets;
        _grainFactory = grainFactory;
        _logger = logger;
    }

    public async Task SaveEvent(Event @event)
    {
        _event.State = @event;
        _soldTickets.State = new();
        
        await _event.WriteStateAsync();
        await _soldTickets.WriteStateAsync();
        
        var streamProvider = this.GetStreamProvider("shop");
        var newEventStreamId = StreamId.Create("new_event", Guid.Empty);
        var stream = streamProvider.GetStream<Event>(newEventStreamId);
        await stream.OnNextAsync(@event);
    }

    public Task<int> GetAvailableTickets() => Task.FromResult(_event.State.TotalTickets - _soldTickets.State.Count);

    public Task<decimal> GetPrice() => Task.FromResult(_event.State.Price);

    public async Task<string?> BuyTicket(Guid userId)
    {
        if (_soldTickets.State.Count >= _event.State.TotalTickets) return null;

        var ticketId = $"{_event.State.EventName}_Ticket_{_soldTickets.State.Count + 1}";
        _soldTickets.State.Add(ticketId);

        var ticketGrain = _grainFactory.GetGrain<ITicketGrain>(ticketId);
        await ticketGrain.AssignToUser(userId, await GetPrice());

        await _event.WriteStateAsync();
        await _soldTickets.WriteStateAsync();
        
        return ticketId;
    }

    public Task<List<string>> GetAllSoldTickets() => Task.FromResult(_soldTickets.State);
}