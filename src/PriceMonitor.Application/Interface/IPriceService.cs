using PriceMonitor.Application.Contracts;

public interface IPriceService
{
    Task ProcessPriceUpdate(PriceUpdate message);

    Task ValidatePrice(PriceUpdate message);

    Task<decimal?> GetCachePrice(PriceUpdate message);

    Task<decimal?> GetFromDatabase(PriceUpdate message);

    bool HasPriceChanged(decimal? currentPrice, decimal newPrice);

    Task UpdateDatabase(PriceUpdate message);

    Task UpdateCache(PriceUpdate message);
}