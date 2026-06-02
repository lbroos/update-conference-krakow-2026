namespace TicketRush.Abstractions.Models;

[GenerateSerializer]
public class Event
{
    [Id(0)]
    public int Id { get; set; }
    
    [Id(1)]
    public string EventName { get; set; }

    [Id(2)]
    public int TotalTickets { get; set; }

    [Id(3)]
    public decimal Price{ get; set; }
}