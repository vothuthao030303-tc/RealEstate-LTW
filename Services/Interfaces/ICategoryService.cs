
using RealEstate.Models;
using Microsoft.AspNetCore.Http;

namespace RealEstate.Services.Interfaces
{
    public interface ICategoryService
    {
        // CHỨC NĂNG KHÁCH HÀNG
        Task<List<Category>> GetActiveCategoriesAsync();
        void ClearCache();

        // CHỨC NĂNG QUẢN TRỊ
        // Danh sách, tìm kiếm, lọc và phân trang
        Task<(List<Category> Items, int TotalItems)> GetPagedAsync(
            string? keyword,
            bool? isActive,
            int page,
            int pageSize);

        // Lấy danh mục theo ID
        Task<Category?> GetByIdAsync(int id);

        Task<(bool Success, string Message)> CreateAsync(Category category, IFormFile? imageFile = null);

        Task<(bool Success, string Message)> UpdateAsync(
            Category category,
            IFormFile? imageFile = null, bool removeImage = false);

        // Xóa danh mục
        Task<(bool Success, string Message)> DeleteAsync(int id);

        // Thay đổi trạng thái
        Task<(bool Success, string Message)> ToggleStatusAsync(int id);

        // Tạo Slug từ tên danh mục
        string GenerateSlug(string name);
        Task<List<Category>> GetAllCategoriesAsync();
    }
}
