using Microsoft.Extensions.Caching.Distributed;

namespace Task3.Services.Caching
{
    public interface IRobustDistributedCache
    {
        Task<string> GetStringAsync(string key, CancellationToken cancellationToken = default);

        Task SetStringAsync(string key, string value, DistributedCacheEntryOptions options, CancellationToken cancellationToken = default);

        Task RemoveAsync(string key, CancellationToken cancellationToken = default);
    }
}
