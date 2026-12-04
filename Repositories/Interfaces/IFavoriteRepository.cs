using RealEstate.Models;

namespace RealEstate.Repositories.Interfaces
{
    public interface IFavoriteRepository
    {
        // Lấy danh sách bất động sản yêu thích
        Task<List<Property>> GetByAccountIdAsync(int accountId);

        // Lấy danh sách ID bất động sản yêu thích
        Task<List<int>> GetPropertyIdsAsync(int accountId);

        // Kiểm tra bất động sản đã được yêu thích
        Task<bool> ExistsAsync(int accountId, int propertyId);

        // Đếm số bất động sản yêu thích
        Task<int> CountAsync(int accountId);

        // Thêm bất động sản yêu thích
        Task<bool> AddAsync(int accountId, int propertyId);

        // Bỏ bất động sản yêu thích
        Task<bool> RemoveAsync(int accountId, int propertyId);
    }
}
