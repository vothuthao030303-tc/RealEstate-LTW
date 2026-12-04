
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

        Task<OrderHistoryViewModel> GetHistoryAsync(
            int accountId,
            string? keyword,
            int? status,
            int page);

        Task<OrderResultViewModel> CancelAsync(
            int accountId,
            int orderId);

    }
}
