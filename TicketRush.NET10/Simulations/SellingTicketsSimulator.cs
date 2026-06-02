using Microsoft.Extensions.Hosting;
using TicketRush.Abstractions.Models;

namespace Simulations;

public class SellingTicketsSimulator : BackgroundService
{
    private readonly IClusterClient _clusterClient;
    private Customer[] _customers = [];
    private Event[] _events = [];

    public SellingTicketsSimulator(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (true)
        {
            try
            {
                var shopGrain = _clusterClient.GetGrain<IShopGrain>(Guid.Empty);
                
                _customers = await shopGrain.GetCustomers();
                _events = await shopGrain.GetEvents();

                if (_customers.Length > 0 && _events.Length > 0)
                {
                    var tasks = new List<Task>();
                    for (int i = 0; i < 100; i++)
                    {
                       tasks.Add(SellTicket());
                    }
                   
                    await Task.WhenAll(tasks);
                } 
            }
            catch
            {
                // just keep going
            }
        }
    }

    private async Task SellTicket()
    {
        var randomEvent = _events[Random.Shared.Next(0, _events.Length)];
        var randomCustomer = _customers[Random.Shared.Next(0, _customers.Length)];
                    
        var userGrain = _clusterClient.GetGrain<IUserGrain>(randomCustomer.Id);
        var eventGrain = _clusterClient.GetGrain<IEventGrain>(randomEvent.Id);

        var ticketPrice = await eventGrain.GetPrice();
        if (await userGrain.GetBalance() < ticketPrice)
        {
            var amount = Random.Shared.Next((int)ticketPrice, (int)ticketPrice * 2);
            await userGrain.AddFunds(amount);
            Console.WriteLine($"Added {amount} to the balance of customer {randomCustomer.Name}. New balance: {await userGrain.GetBalance()}");
        }
                    
        await userGrain.BuyTicket(randomEvent.Id);
        Console.WriteLine($"Customer {randomCustomer.Name} bought a ticket for {randomEvent.EventName}");
    }
}