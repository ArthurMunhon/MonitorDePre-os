using MassTransit;
using PriceMonitor.Application.Contracts;

public class PricePublisherWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public PricePublisherWorker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();

            var publishEndpoint = scope.ServiceProvider
                .GetRequiredService<IPublishEndpoint>();

            var message = new PriceUpdate(
                "1",
                "Mouse Gamer",
                Random.Shared.Next(100, 200),
                DateTime.UtcNow
            );

            await publishEndpoint.Publish(message);

            Console.WriteLine($"Preço enviado: {message.Price}");

            await Task.Delay(5000, stoppingToken);
        }
    }
}