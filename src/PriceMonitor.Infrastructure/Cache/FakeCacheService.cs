using System.Text.Json;

public class FakeCacheService : IRedisCacheService
{
    private static readonly Dictionary<string, string> _cache = new();

    public Task<T?> GetAsync<T>(string key)
    {
        if (!_cache.TryGetValue(key, out var value))
            return Task.FromResult<T?>(default);

        return Task.FromResult(JsonSerializer.Deserialize<T>(value));
    }

    public Task SetAsync<T>(string key, T value)
    {
        var json = JsonSerializer.Serialize(value);
        _cache[key] = json;

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }
}