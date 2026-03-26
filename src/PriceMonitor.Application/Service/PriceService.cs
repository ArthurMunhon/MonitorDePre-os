using PriceMonitor.Application.Contracts;


namespace PriceMonitor.Application;

public class PriceService : IPriceService
{
    // Aqui futuramente você injeta:
    // private readonly IPriceRepository _repository;
     private readonly IRedisCacheService _cache;

     public PriceService(IRedisCacheService cache)
    {
        _cache = cache;
    }

    public async Task ProcessPriceUpdate(PriceUpdate message)
    {
        await ValidatePrice(message);

        var cachedPrice = await GetCachePrice(message);

        if (cachedPrice is null)
        {
            cachedPrice = await GetFromDatabase(message);
        }

        var hasChanged = HasPriceChanged(cachedPrice, message.Price);

        if (!hasChanged)
            return;

        await UpdateDatabase(message);
        await UpdateCache(message);
    }

    public async Task<decimal?> GetCachePrice(PriceUpdate message)
    {
        // 🔹 Buscar no Redis usando:
        var key = $"product:{message.ExternalId}";
        // 🔹 Retornar decimal? (null se não existir)
        return await _cache.GetAsync<decimal>(key);
    }

    public Task<decimal?> GetFromDatabase(PriceUpdate message)
    {
        // 🔹 Buscar produto pelo ExternalId
        // 🔹 Retornar preço atual do banco
        // 🔹 Se não existir → retornar null

        return Task.FromResult<decimal?>(null); // placeholder
    }

    public bool HasPriceChanged(decimal? currentPrice, decimal newPrice)
    {
        // 🔹 Se não existe preço anterior → considera que mudou
        if (currentPrice is null)
            return true;

        // 🔹 Compara preços
        return currentPrice != newPrice;
    }

    public async Task UpdateCache(PriceUpdate message)
    {
        // 🔹 Atualizar Redis:
        var key = $"product:{message.ExternalId}";
        // value = message.Price
        await _cache.SetAsync(key, message.Price);
    }

    public Task UpdateDatabase(PriceUpdate message)
    {
        // 🔹 Buscar produto no banco

        // 🔹 Se não existir:
        //    → criar novo produto

        // 🔹 Se existir:
        //    → atualizar preço atual

        // 🔹 SEMPRE:
        //    → salvar histórico de preço (PriceHistory)

        return Task.CompletedTask;
    }

    public Task ValidatePrice(PriceUpdate message)
{
    if (message is null)
        throw new ArgumentNullException(nameof(message));

    if (string.IsNullOrWhiteSpace(message.ExternalId))
        throw new ArgumentException("ExternalId inválido");

    if (message.Price <= 0)
        throw new ArgumentException("Preço inválido");

    return Task.CompletedTask;
}
}