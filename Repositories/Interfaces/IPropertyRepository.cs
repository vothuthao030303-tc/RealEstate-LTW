using RealEstate.Models;

namespace RealEstate.Repositories.Interfaces
{
    public interface IPropertyRepository : IRepository<Property>
    {
        IQueryable<Property> GetAvailableProperties();
        Task<Property?> GetDetailAsync(int id);
        Task<bool> IncrementViewCountAsync(int id);
        Task<int?> GetViewCountAsync(int id);
        Task<List<Property>> GetFeaturedAsync(int count);
        Task<List<Property>> GetRelatedAsync(int id, int categoryId, int count);
        // ADMIN - Quản lý bất động sản
        IQueryable<Property> GetAdminProperties();
        Task<Property?> GetAdminDetailAsync(int id);
        Task<bool> SlugExistsAsync(
            string slug,
            int? excludeId = null);
        Task<bool> HasRelatedDataAsync(int id);
        Task<bool> HasOrdersAsync(int id);
    }
}
