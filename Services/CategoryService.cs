using Microsoft.Extensions.Caching.Memory;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;
using RealEstate.Services.Interfaces;

namespace RealEstate.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMemoryCache _cache;

        private const string CacheKey = "ActiveCategories";

        public CategoryService(ICategoryRepository repository, IMemoryCache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            var categories = await _cache.GetOrCreateAsync( CacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                    return await _repository.GetActiveCategoriesAsync();
                });
            return categories ?? new List<Category>();
        }

        public void ClearCache()
        {
            _cache.Remove(CacheKey);
        }
    }
}
