using Bogus;
using Grains;
using Microsoft.Extensions.Hosting;
using TicketRush.Abstractions.Models;

namespace Simulations;

public class NewEventSimulator : BackgroundService
{
    private readonly IClusterClient _clusterClient;

    public NewEventSimulator(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var shopGrain = _clusterClient.GetGrain<IShopGrain>(Guid.Empty);
        var events = await shopGrain.GetEvents();
        int lastEventId = events.OrderByDescending(e => e.Id).FirstOrDefault()?.Id ?? 0;

        for (int i = 0; i < 10; i++)
        {
            lastEventId++;

            var id = lastEventId;
            decimal price = new Random().Next(10, 1000);
            int totalTickets = new Random().Next(100, 1500);
            var faker = new Faker<Event>()
                .RuleFor(p => p.Id, f => id)
                .RuleFor(p => p.EventName, f => f.Name.FullName())
                .RuleFor(p => p.Price, f => price)
                .RuleFor(p => p.TotalTickets, f => totalTickets);

            try
            {
                var fakeEvent = faker.Generate();

                Console.WriteLine($"Creating Event {fakeEvent.EventName} - price {fakeEvent.Price} - number of tickets {fakeEvent.TotalTickets}");
                var eventGrain = _clusterClient.GetGrain<IEventGrain>(fakeEvent.Id);
                await eventGrain.SaveEvent(fakeEvent);
            }
            catch
            {
                // just keep going
            }

            await Task.Delay(Random.Shared.Next(500, 2000), stoppingToken);
        }
    }
}