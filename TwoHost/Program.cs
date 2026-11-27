using TwoHost;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

ServiceCollectionHostedServiceExtensions.AddHostedService(builder.Services, (s) => new Hosts());

builder.Services.Configure<HostOptions>(x =>
{

    x.ServicesStartConcurrently = true;
    x.ServicesStopConcurrently = true;
});


var app =  builder.Build();
app.Run();
