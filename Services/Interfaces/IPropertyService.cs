
using RealEstate.Models;
using RealEstate.ViewModels;
using Microsoft.AspNetCore.Http;

namespace RealEstate.Services.Interfaces
{
    public interface IPropertyService
    {
        // ========================================
        // CHỨC NĂNG KHÁCH HÀNG
        // ========================================

        Task<PropertyListViewModel> GetListAsync(
            PropertyFilterViewModel filter);

        Task<Property?> GetDetailAsync(int id);

        Task<PropertyDetailViewModel?> GetDetailViewModelAsync(int id);

        Task<bool> IncrementViewCountAsync(int id);

        Task<int?> GetViewCountAsync(int id);

        Task<List<Property>> GetFeaturedAsync(int count);

        Task<List<Property>> GetRelatedAsync(
            int id, int categoryId, int count);

        // ========================================
        // CHỨC NĂNG QUẢN TRỊ
        // ========================================

        Task<ViewModels.Admin.PropertyListViewModel> GetAdminListAsync(
            ViewModels.Admin.PropertyListViewModel filter);

        Task<Property?> GetAdminDetailAsync(int id);

        Task<(bool Success, string Message)> CreateAsync(
            Property property,
            IFormFile? thumbnailFile = null);

        Task<(bool Success, string Message)> UpdateAsync(
            Property property,
            IFormFile? thumbnailFile = null,
            bool removeThumbnail = false);
        // Xóa bất động sản
        Task<(bool Success, string Message)> DeleteAsync(int id);

        // Quản lý trạng thái
        Task<(bool Success, string Message)> UpdateStatusAsync(
            int id, byte status);

        // Quản lý nổi bật
        Task<(bool Success, string Message)> SetFeaturedAsync(
            int id, bool isFeatured);

    }
}
