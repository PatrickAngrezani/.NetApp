using TesteApp.DTOs;
using TesteApp.Entities;
using TesteApp.Repositories;
using System.Text.Json;
using TesteApp.Messaging;
using Microsoft.Extensions.Caching.Distributed;
using System.Text;

namespace TesteApp.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IMessagePublisher _publisher;
        private readonly IDistributedCache _cache;
        private const string AllProductsCacheKey = "products:all";

        public ProductService(IProductRepository repo, IMessagePublisher publisher, IDistributedCache cache)
        {
            _repo = repo;
            _publisher = publisher;
            _cache = cache;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            // Try cache first
            var cached = await _cache.GetAsync(AllProductsCacheKey);
            if (cached != null)
            {
                var json = Encoding.UTF8.GetString(cached);
                return JsonSerializer.Deserialize<List<ProductDto>>(json) ?? new List<ProductDto>();
            }

            var list = await _repo.GetAllAsync();
            var dtos = list.Select(p => new ProductDto(p.Id, p.Name, p.Price)).ToList();

            // Cache for 60s
            var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(dtos));
            await _cache.SetAsync(AllProductsCacheKey, bytes, new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60) });

            return dtos;
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            return p == null ? null : new ProductDto(p.Id, p.Name, p.Price);
        }

        public async Task<ProductDto> CreateAsync(ProductDto dto)
        {
            var entity = new Product { Name = dto.Name, Price = dto.Price };
            var created = await _repo.CreateAsync(entity);

            var createdDto = new ProductDto(created.Id, created.Name, created.Price);

            // Publish event to RabbitMQ
            _publisher.PublishProductCreated(created);

            // Invalidate cache
            await _cache.RemoveAsync(AllProductsCacheKey);

            return createdDto;
        }

        public async Task UpdateAsync(int id, ProductDto dto)
        {
            var p = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Product not found.");
            p.Name = dto.Name;
            p.Price = dto.Price;
            await _repo.UpdateAsync(p);
            await _cache.RemoveAsync(AllProductsCacheKey);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
            await _cache.RemoveAsync(AllProductsCacheKey);
        }
    }
}
