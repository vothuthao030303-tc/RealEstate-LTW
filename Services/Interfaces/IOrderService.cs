
using RealEstate.Models;
using RealEstate.ViewModels;

namespace RealEstate.Services.Interfaces
{
    public interface IOrderService
    {
        Task<CheckoutViewModel?> GetCheckoutAsync(
            int accountId);

        Task<OrderResultViewModel> PlaceOrderAsync(
            int accountId, CheckoutViewModel model);

        Task<Order?> GetOrderAsync(
            int accountId, int orderId);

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
