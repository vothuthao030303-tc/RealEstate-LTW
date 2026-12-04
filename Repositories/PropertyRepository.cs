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

        // ========================================
        // ADMIN - QUẢN LÝ BẤT ĐỘNG SẢN
        // ========================================

        // Lấy toàn bộ bất động sản cho Admin
        public IQueryable<Property> GetAdminProperties()
        {
            return _dbSet
                .AsNoTracking()
                .Include(p => p.Category);
        }

        // Lấy chi tiết bất động sản cho Admin
        public async Task<Property?> GetAdminDetailAsync(int id)
        {
            if (id <= 0)
                return null;

            return await GetAdminProperties().Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Kiểm tra Slug trùng lặp
        public async Task<bool> SlugExistsAsync(
            string slug,
            int? excludeId = null)
        {
            return await _dbSet.AnyAsync(p =>
                p.Slug == slug &&
                (!excludeId.HasValue ||
                 p.Id != excludeId.Value));
        }

        // Kiểm tra dữ liệu liên quan trước khi xóa
        public async Task<bool> HasRelatedDataAsync(int id)
        {
            return await _dbSet.AnyAsync(p =>
                p.Id == id &&
                (
                    p.OrderDetails.Any() ||
                    p.CartDetails.Any() ||
                    p.Favorites.Any() ||
                    p.PropertyImages.Any() ||
                    p.Amenities.Any() ||
                    p.Promotions.Any()
                ));
        }
        public async Task<bool> HasOrdersAsync(int id)
        {
            return await _dbSet.AnyAsync(p =>
                p.Id == id && p.OrderDetails.Any(d => d.Order.Status != 4));
        }
    }
}
