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
            if (id <= 0)
                return null;
            return await GetAvailableProperties()
                .Include(p => p.PropertyImages.OrderBy(i => i.SortOrder).ThenBy(i => i.Id))
                .Include(p => p.Amenities.Where(a => a.IsActive).OrderBy(a => a.Name).ThenBy(a => a.Id))
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Tăng lượt xem bất động sản
        public async Task<bool> IncrementViewCountAsync(int id)
        {
            if (id <= 0)
                return false;
            int affectedRows = await _dbSet
                .Where(p => p.Id == id && p.Status == 1 && p.Category.IsActive && p.ViewCount < int.MaxValue)
                .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.ViewCount, p => p.ViewCount + 1));
            return affectedRows > 0;
        }

        // Lấy lượt xem hiện tại từ Database
        public async Task<int?> GetViewCountAsync(int id)
        {
            if (id <= 0)
                return null;
            return await GetAvailableProperties()
                .Where(p => p.Id == id)
                .Select(p => (int?)p.ViewCount)
                .FirstOrDefaultAsync();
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
            if (id <= 0 || categoryId <= 0 || count <= 0)
                return new List<Property>();
            return await GetAvailableProperties()
                .Where(p => p.Id != id && p.CategoryId == categoryId)
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Take(count)
                .ToListAsync();
        }
    }
}
