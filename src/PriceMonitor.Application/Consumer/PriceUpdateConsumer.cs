using MassTransit;
using PriceMonitor.Application.Contracts;
using System;

namespace PriceMonitor.Application;

public class PriceUpdateConsumer : IConsumer<PriceUpdate>
{

    private readonly IPriceService _priceService;
    public PriceUpdateConsumer(IPriceService priceService)
    {
        _priceService = priceService;
    }
    public async Task Consume(ConsumeContext<PriceUpdate> context) 
    {
        var priceUpdate = context.Message;

        Console.WriteLine($"🔥 RECEBIDO: {priceUpdate.Price}");

        await _priceService.ValidatePrice(priceUpdate);
        // Process the price update (e.g., save to database, trigger notifications, etc.) /
    
    }
}
