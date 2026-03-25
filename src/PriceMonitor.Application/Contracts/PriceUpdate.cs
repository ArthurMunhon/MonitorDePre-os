namespace PriceMonitor.Application.Contracts;

    public record PriceUpdate(
        string ExternalId,
        string ProductName,
        decimal Price,
        DateTime FetchedAt
    );