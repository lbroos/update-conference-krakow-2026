using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Orleans.Configuration;
using Simulations;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddKeyedAzureTableClient("clustering");
builder.AddKeyedAzureBlobClient("grainState");
builder.AddKeyedAzureBlobClient("PubSubStore");

builder.UseOrleansClient(client =>
{
    client.Configure<GatewayOptions>(o => { o.GatewayListRefreshPeriod = TimeSpan.FromSeconds(30); });
    client.AddMemoryStreams("shop");
});

builder.Services.AddHostedService<NewEventSimulator>();
builder.Services.AddHostedService<NewCustomerSimulator>();
builder.Services.AddHostedService<SellingTicketsSimulator>();

var app = builder.Build();

app.MapDefaultEndpoints();
app.Run();