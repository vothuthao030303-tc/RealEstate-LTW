using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;

namespace RealEstate.Repositories
{
    public class PropertyRepository : Repository<Property>, IPropertyRepository
    {
        public PropertyRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IQueryable<Property> GetAvailableProperties()
        {
            return _dbSet
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Status == 1 && p.Category.IsActive == true);
        }

        public async Task<Property?> GetDetailAsync(int id)
        {
            return await GetAvailableProperties()
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Property>> GetFeaturedAsync(int count)
        {
            return await GetAvailableProperties()
                .Where(p => p.IsFeatured == true)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Property>> GetRelatedAsync(int id, int categoryId, int count)
        {
            return await GetAvailableProperties()
                .Where(p => p.Id != id && p.CategoryId == categoryId)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
