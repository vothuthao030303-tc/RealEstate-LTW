
using RealEstate.ViewModels;

namespace RealEstate.Services.Interfaces
{
    public interface ICartService
    {
        Task<CartViewModel> GetCartAsync(int accountId);

        Task<List<int>> GetPropertyIdsAsync(int accountId);

        Task<int> GetCountAsync(int accountId);

        Task<bool> IsInCartAsync(
            int accountId, int propertyId);

        Task<CartResultViewModel> AddAsync(
            int accountId, int propertyId);

        Task<CartResultViewModel> RemoveAsync(
            int accountId, int propertyId);
    }
}
