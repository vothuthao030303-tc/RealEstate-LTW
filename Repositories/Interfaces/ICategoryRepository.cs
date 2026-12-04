using RealEstate.Models;

namespace RealEstate.Repositories.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        // Lấy danh mục đang hoạt động
        Task<List<Category>> GetActiveCategoriesAsync();

        // Lấy danh sách danh mục dành cho Admin
        Task<(List<Category> Items, int TotalItems)> GetPagedAsync(
            string? keyword,
            bool? isActive,
            int page,
            int pageSize);

        // Kiểm tra trùng tên danh mục
        Task<bool> ExistsNameAsync(
            string name,
            int? excludeId = null);

        // Kiểm tra trùng Slug
        Task<bool> ExistsSlugAsync(
            string slug,
            int? excludeId = null);

        // Kiểm tra danh mục có bất động sản
        Task<bool> HasPropertiesAsync(int categoryId);
    }
}
