
using RealEstate.Models;
using RealEstate.ViewModels;

namespace RealEstate.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Account?> GetAccountAsync(int accountId);

        Task<Order?> GetByIdAsync(
            int accountId, int orderId);

        Task<OrderResultViewModel> CreateAsync(
            int accountId, CheckoutViewModel model);
    }
}
