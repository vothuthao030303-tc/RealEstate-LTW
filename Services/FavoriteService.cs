using RealEstate.Repositories.Interfaces;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;

namespace RealEstate.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _repository;

        public FavoriteService(IFavoriteRepository repository)
        {
            _repository = repository;
        }

        // Lấy danh sách bất động sản yêu thích
        public async Task<FavoriteViewModel> GetListAsync(
            int accountId)
        {
            if (accountId <= 0)
                return new FavoriteViewModel();

            var properties =
                await _repository.GetByAccountIdAsync(accountId);

            return new FavoriteViewModel
            {
                Properties = properties
            };
        }

        // Lấy danh sách ID bất động sản yêu thích
        public async Task<List<int>> GetPropertyIdsAsync(
            int accountId)
        {
            if (accountId <= 0)
                return new List<int>();

            return await _repository
                .GetPropertyIdsAsync(accountId);
        }

        // Kiểm tra trạng thái yêu thích
        public async Task<bool> IsFavoriteAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            return await _repository.ExistsAsync(
                accountId, propertyId);
        }

        // Lấy tổng số bất động sản yêu thích
        public async Task<int> GetCountAsync(int accountId)
        {
            if (accountId <= 0)
                return 0;

            return await _repository.CountAsync(accountId);
        }

        // Thêm bất động sản yêu thích
        public async Task<FavoriteResultViewModel> AddAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return InvalidResult(propertyId);

            bool added = await _repository.AddAsync(
                accountId, propertyId);

            bool isFavorite = await _repository.ExistsAsync(
                accountId, propertyId);

            int count = await _repository.CountAsync(accountId);

            return new FavoriteResultViewModel
            {
                Success = added,
                IsFavorite = isFavorite,
                FavoriteCount = count,
                PropertyId = propertyId,

                Message = added
                    ? "Đã thêm vào danh sách yêu thích."
                    : isFavorite
                        ? "Bất động sản đã có trong danh sách yêu thích."
                        : "Không thể thêm bất động sản yêu thích."
            };
        }

        // Bỏ bất động sản yêu thích
        public async Task<FavoriteResultViewModel> RemoveAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return InvalidResult(propertyId);

            bool removed = await _repository.RemoveAsync(
                accountId, propertyId);

            bool isFavorite = await _repository.ExistsAsync(
                accountId, propertyId);

            int count = await _repository.CountAsync(accountId);

            return new FavoriteResultViewModel
            {
                Success = removed,
                IsFavorite = isFavorite,
                FavoriteCount = count,
                PropertyId = propertyId,

                Message = removed
                    ? "Đã bỏ bất động sản yêu thích."
                    : "Bất động sản không có trong danh sách yêu thích."
            };
        }

        // Xử lý dữ liệu đầu vào không hợp lệ
        private static FavoriteResultViewModel InvalidResult(
            int propertyId)
        {
            return new FavoriteResultViewModel
            {
                Success = false,
                IsFavorite = false,
                FavoriteCount = 0,
                PropertyId = propertyId,
                Message = "Thông tin yêu thích không hợp lệ."
            };
        }
    }
}
