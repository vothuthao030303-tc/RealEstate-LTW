
using System.ComponentModel.DataAnnotations;
using RealEstate.Models;
using RealEstate.Repositories;
using RealEstate.Repositories.Interfaces;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;

namespace RealEstate.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly ICartService _cartService;

        public OrderService(
            IOrderRepository repository,
            ICartService cartService)
        {
            _repository = repository;
            _cartService = cartService;
        }

        public async Task<CheckoutViewModel?>
            GetCheckoutAsync(int accountId)
        {
            if (accountId <= 0)
                return null;

            var account = await _repository
                .GetAccountAsync(accountId);

            if (account == null)
                return null;

            var cart = await _cartService
                .GetCartAsync(accountId);

            return new CheckoutViewModel
            {
                CustomerName = account.FullName,

                CustomerPhone =
                    account.Phone ?? string.Empty,

                CustomerEmail = account.Email,

                CustomerAddress =
                    account.Address ?? string.Empty,

                Cart = cart,

                CartToken =
                    OrderRepository.BuildCartToken(cart.Items)
            };
        }

        public async Task<OrderResultViewModel> PlaceOrderAsync(
            int accountId, CheckoutViewModel model)
        {
            if (accountId <= 0)
                return Fail("Tài khoản không hợp lệ.");

            model.CustomerName =
                model.CustomerName?.Trim() ?? string.Empty;

            model.CustomerPhone =
                model.CustomerPhone?.Trim() ?? string.Empty;

            model.CustomerEmail =
                model.CustomerEmail?.Trim() ?? string.Empty;

            model.CustomerAddress =
                model.CustomerAddress?.Trim() ?? string.Empty;

            var errors = new List<ValidationResult>();

            bool valid = Validator.TryValidateObject(
                model,
                new ValidationContext(model),
                errors,
                true);

            if (!valid)
            {
                return Fail(
                    errors.FirstOrDefault()?.ErrorMessage
                    ?? "Thông tin đặt mua không hợp lệ.");
            }

            if (!model.ConfirmInformation)
                return Fail("Vui lòng xác nhận thông tin đặt mua.");

            if (string.IsNullOrWhiteSpace(model.CartToken)
                || model.CartToken.Length != 64)
            {
                return Fail("Thông tin giỏ hàng không hợp lệ.");
            }

            return await _repository.CreateAsync(
                accountId, model);
        }

        public async Task<Order?> GetOrderAsync(
            int accountId, int orderId)
        {
            if (accountId <= 0 || orderId <= 0)
                return null;

            return await _repository.GetByIdAsync(
                accountId, orderId);
        }

        private static OrderResultViewModel Fail(
            string message)
        {
            return new OrderResultViewModel
            {
                Success = false,
                Message = message
            };
        }

        public async Task<OrderHistoryViewModel> GetHistoryAsync(
            int accountId,
            string? keyword,
            int? status,
            int page)
        {
            keyword = keyword?.Trim();

            if (keyword?.Length > 100)
                keyword = keyword[..100];

            if (status.HasValue
                && (status.Value < 0 || status.Value > 4))
            {
                status = null;
            }

            page = Math.Max(1, page);

            return await _repository.GetHistoryAsync(
                accountId,
                keyword,
                status,
                page);
        }

        public async Task<OrderResultViewModel> CancelAsync(
            int accountId,
            int orderId)
        {
            if (accountId <= 0 || orderId <= 0)
                return Fail("Thông tin đơn hàng không hợp lệ.");

            return await _repository.CancelAsync(
                accountId, orderId);
        }
    }
}
