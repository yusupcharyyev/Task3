using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using Task3.Dtos.Products;
using Task3.Services.Caching;
using Task3.Services.Logging;

namespace Task3.Services.Products
{
    public class CachingProductServiceDecorator(
        IProductService inner,
        IRobustDistributedCache cache,
        IAppFileLogger fileLogger) : IProductService
    {
        private readonly IProductService _inner = inner;
        private readonly IRobustDistributedCache _cache = cache;
        private readonly IAppFileLogger _fileLogger = fileLogger;

        private const string AllProductsKey = "products:all";

        public async Task<ProductDto> CreateAsync(ProductDto input)
        {
            var created = await _inner.CreateAsync(input);

            await _cache.RemoveAsync(AllProductsKey);

            _fileLogger.LogInfo("Ürün oluþturuldu, cache temizlendi.");

            return created;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ok = await _inner.DeleteAsync(id);
            if (ok)
            {
                await _cache.RemoveAsync(AllProductsKey);
                _fileLogger.LogInfo("Ürün silindi, cache temizlendi.");
            }
            return ok;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var cached = await _cache.GetStringAsync(AllProductsKey);
            if (!string.IsNullOrWhiteSpace(cached))
            {
                var data = JsonSerializer.Deserialize<List<ProductDto>>(cached)!;
                return data;
            }

            var list = await _inner.GetAllAsync();

            var json = JsonSerializer.Serialize(list);
            await _cache.SetStringAsync(AllProductsKey, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });
            return list;
        }

        public Task<ProductDto> GetByIdAsync(int id) => _inner.GetByIdAsync(id);

        public async Task<ProductDto> UpdateAsync(int id, ProductDto input)
        {
            var updated = await _inner.UpdateAsync(id, input);
            if (updated != null)
            {
                await _cache.RemoveAsync(AllProductsKey);
                _fileLogger.LogInfo("Ürün güncellendi, cache temizlendi.");
            }
            return updated;
        }
    }
}
