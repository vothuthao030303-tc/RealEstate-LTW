
using RealEstate.Repositories.Interfaces;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;

namespace RealEstate.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;

        public CartService(ICartRepository repository)
        {
            _repository = repository;
        }

        // Lấy giỏ hàng
        public async Task<CartViewModel> GetCartAsync(
            int accountId)
        {
            if (accountId <= 0)
                return new CartViewModel();

            return new CartViewModel
            {
                Items = await _repository
                    .GetItemsAsync(accountId)
            };
        }

        // Lấy danh sách PropertyId
        public async Task<List<int>> GetPropertyIdsAsync(
            int accountId)
        {
            if (accountId <= 0)
                return new List<int>();

            return await _repository
                .GetPropertyIdsAsync(accountId);
        }

        // Đếm số bất động sản
        public async Task<int> GetCountAsync(int accountId)
        {
            if (accountId <= 0)
                return 0;

            return await _repository.CountAsync(accountId);
        }

        // Kiểm tra đã có trong giỏ
        public async Task<bool> IsInCartAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            return await _repository.ExistsAsync(
                accountId, propertyId);
        }

        // Thêm vào giỏ hàng
        public async Task<CartResultViewModel> AddAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return InvalidResult(propertyId);

            bool added = await _repository.AddAsync(
                accountId, propertyId);

            var result = await BuildResultAsync(
                accountId, propertyId, added);

            result.Message = added
                ? "Đã thêm bất động sản vào giỏ hàng."
                : result.IsInCart
                    ? "Bất động sản đã có trong giỏ hàng."
                    : "Bất động sản không khả dụng hoặc không thể thêm vào giỏ hàng.";

            return result;
        }

        // Xóa khỏi giỏ hàng
        public async Task<CartResultViewModel> RemoveAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return InvalidResult(propertyId);

            bool removed = await _repository.RemoveAsync(
                accountId, propertyId);

            var result = await BuildResultAsync(
                accountId, propertyId, removed);

            result.Message = removed
                ? "Đã xóa bất động sản khỏi giỏ hàng."
                : "Bất động sản không có trong giỏ hàng.";

            return result;
        }

        // Tạo kết quả từ dữ liệu hiện tại trong Database
        private async Task<CartResultViewModel>
            BuildResultAsync(
                int accountId,
                int propertyId,
                bool success)
        {
            var cart = await GetCartAsync(accountId);

            return new CartResultViewModel
            {
                Success = success,

                PropertyId = propertyId,

                IsInCart = cart.Items.Any(
                    x => x.PropertyId == propertyId),

                CartCount = cart.TotalCount,

                AvailableCount = cart.AvailableCount,

                UnavailableCount = cart.UnavailableCount,

                TotalPrice = cart.TotalPrice,

                CanCheckout = cart.CanCheckout
            };
        }

        private static CartResultViewModel InvalidResult(
            int propertyId)
        {
            return new CartResultViewModel
            {
                Success = false,
                PropertyId = propertyId,
                Message = "Thông tin giỏ hàng không hợp lệ."
            };
        }
    }
}
