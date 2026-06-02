using Orleans.Configuration;
using Orleans.Dashboard;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.AddKeyedAzureTableServiceClient("clustering");
builder.AddKeyedAzureBlobServiceClient("grainState");
builder.AddKeyedAzureBlobServiceClient("PubSubStore");
builder.UseOrleans(silo =>
{
    silo.Configure<ClusterMembershipOptions>(o =>
    {
        o.IAmAliveTablePublishTimeout = TimeSpan.FromSeconds(1);
        o.NumMissedTableIAmAliveLimit = 1;
    });

    silo.AddMemoryStreams("shop");

    // Orleans Dashboard - live monitoring of cluster, silos, grain activations
    // Browse to http://localhost:8080 once the silo is running
    silo.AddDashboard();
});

var app = builder.Build();
app.MapOrleansDashboard(routePrefix: "/dashboard");
app.Run();
