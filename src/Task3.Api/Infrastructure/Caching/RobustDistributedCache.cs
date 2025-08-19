using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Task3.Services.Caching;
using Task3.Services.Logging;

namespace Task3.Infrastructure.Caching
{
    /// <summary>
    /// Redis eriþimi baþarýsýz olduðunda otomatik olarak MemoryDistributedCache'e aktif olur
    /// </summary>
    public sealed class RobustDistributedCache(
        IDistributedCache primary,
        IOptions<MemoryDistributedCacheOptions> memOptions,
        IAppFileLogger fileLogger) : IRobustDistributedCache
    {
        private readonly IDistributedCache _primary = primary;
        private readonly MemoryDistributedCache _fallback = new(memOptions);
        private readonly IAppFileLogger _fileLogger = fileLogger;
        private volatile bool _useFallback;

        private bool ShouldUseFallback() => _useFallback;
        private void SwitchToFallback(Exception ex, string op)
        {
            _useFallback = true;
            var msg = $"Redis cache eriþimi baþarýsýz oldu, Memory cache'a geçiliyor. Operasyon: {op}";
            _fileLogger.LogWarning(msg, ex);
        }

        public async Task<string> GetStringAsync(string key, CancellationToken cancellationToken = default)
        {
            if (!ShouldUseFallback())
            {
                try
                {
                    return await _primary.GetStringAsync(key, cancellationToken);
                }
                catch (Exception ex)
                {
                    SwitchToFallback(ex, "GET");
                }
            }
            return await _fallback.GetStringAsync(key, cancellationToken);
        }

        public async Task SetStringAsync(string key, string value, DistributedCacheEntryOptions options, CancellationToken cancellationToken = default)
        {
            if (!ShouldUseFallback())
            {
                try
                {
                    await _primary.SetStringAsync(key, value, options, cancellationToken);
                    return;
                }
                catch (Exception ex)
                {
                    SwitchToFallback(ex, "SET");
                }
            }
            await _fallback.SetStringAsync(key, value, options, cancellationToken);
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            if (!ShouldUseFallback())
            {
                try
                {
                    await _primary.RemoveAsync(key, cancellationToken);
                    return;
                }
                catch (Exception ex)
                {
                    SwitchToFallback(ex, "DEL");
                }
            }
            await _fallback.RemoveAsync(key, cancellationToken);
        }
    }
}
