using RealEstate.ViewModels;

namespace RealEstate.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<FavoriteViewModel> GetListAsync(int accountId);
        Task<List<int>> GetPropertyIdsAsync(int accountId);
        Task<bool> IsFavoriteAsync(int accountId, int propertyId);
        Task<int> GetCountAsync(int accountId);
        Task<FavoriteResultViewModel> AddAsync(int accountId, int propertyId);
        Task<FavoriteResultViewModel> RemoveAsync(int accountId, int propertyId);
    }
}
