
using RealEstate.Models;

namespace RealEstate.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<List<CartDetail>> GetItemsAsync(int accountId);

        Task<List<int>> GetPropertyIdsAsync(int accountId);

        Task<int> CountAsync(int accountId);

        Task<bool> ExistsAsync(int accountId, int propertyId);

        Task<bool> AddAsync(int accountId, int propertyId);

        Task<bool> RemoveAsync(int accountId, int propertyId);
    }
}
