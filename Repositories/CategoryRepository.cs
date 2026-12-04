using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;

namespace RealEstate.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        // 1. Lấy danh mục đang hoạt động
        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        // 2. Tìm kiếm, lọc và phân trang
        public async Task<(List<Category> Items, int TotalItems)>
            GetPagedAsync(
                string? keyword,
                bool? isActive,
                int page,
                int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _dbSet.AsNoTracking();

            // Tìm kiếm theo tên hoặc Slug
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(c =>
                    c.Name.Contains(keyword) ||
                    c.Slug.Contains(keyword));
            }

            // Lọc trạng thái
            if (isActive.HasValue)
            {
                query = query.Where(c =>
                    c.IsActive == isActive.Value);
            }

            // Đếm tổng số danh mục
            int totalItems = await query.CountAsync();

            // Lấy dữ liệu theo trang
            var items = await query
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalItems);
        }

        // 3. Kiểm tra trùng tên
        public async Task<bool> ExistsNameAsync(
            string name,
            int? excludeId = null)
        {
            name = name.Trim();

            return await _dbSet.AnyAsync(c =>
                c.Name == name &&
                (!excludeId.HasValue ||
                 c.Id != excludeId.Value));
        }

        // 4. Kiểm tra trùng Slug
        public async Task<bool> ExistsSlugAsync(
            string slug,
            int? excludeId = null)
        {
            slug = slug.Trim();

            return await _dbSet.AnyAsync(c =>
                c.Slug == slug &&
                (!excludeId.HasValue ||
                 c.Id != excludeId.Value));
        }

        // 5. Kiểm tra danh mục có bất động sản
        public async Task<bool> HasPropertiesAsync(
            int categoryId)
        {
            return await _context.Properties
                .AnyAsync(p => p.CategoryId == categoryId);
        }
    }
}
