
using StackExchange.Redis;

using MassTransit;
using PriceMonitor.Application;
using System.Xml.Serialization;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PriceUpdateConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {

        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("price-update-queue", e =>
        {
            e.ConfigureConsumer<PriceUpdateConsumer>(context);
        });
    });
});

builder.Services.AddMassTransitHostedService();

builder.Services.AddHostedService<PricePublisherWorker>();
builder.Services.AddScoped<IPriceService, PriceService>();
builder.Services.AddScoped<IRedisCacheService, FakeCacheService>();

var host = builder.Build();
host.Run();
