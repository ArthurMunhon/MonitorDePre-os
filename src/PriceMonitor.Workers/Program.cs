using PriceMonitor.Workers;
using StackExchange.Redis;

using MassTransit;
using PriceMonitor.Application;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PriceUpdateConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {

        cfg.ReceiveEndpoint("price-update-queue", e =>
        {
            e.ConfigureConsumer<PriceUpdateConsumer>(context);
        });
    });
});

builder.Services.AddMassTransitHostedService();

builder.Services.AddHostedService<Worker>();
builder.Services.AddScoped<IPriceService, PriceService>();
builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();

var host = builder.Build();
host.Run();
