using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;

namespace RealEstate.Repositories
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly ApplicationDbContext _context;

        public FavoriteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy dữ liệu yêu thích đang khả dụng
        private IQueryable<Favorite> GetAvailableFavorites(
            int accountId)
        {
            return _context.Favorites
                .AsNoTracking()
                .Where(f => f.AccountId == accountId
                    && f.Property.Status == 1
                    && f.Property.Category.IsActive);
        }

        // Lấy danh sách bất động sản yêu thích
        public async Task<List<Property>> GetByAccountIdAsync(int accountId)
        {
            if (accountId <= 0)
                return new List<Property>();
            var favorites = await GetAvailableFavorites(accountId)
                .Include(f => f.Property)
                .ThenInclude(p => p.Category)
                .OrderByDescending(f => f.CreatedAt)
                .ThenByDescending(f => f.Id)
                .ToListAsync();
            return favorites.Select(f => f.Property).ToList();
        }

        // Lấy danh sách ID bất động sản yêu thích
        public async Task<List<int>> GetPropertyIdsAsync(
            int accountId)
        {
            if (accountId <= 0)
                return new List<int>();

            return await GetAvailableFavorites(accountId)
                .Select(f => f.PropertyId)
                .ToListAsync();
        }

        // Kiểm tra bất động sản đã được yêu thích
        public async Task<bool> ExistsAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            return await _context.Favorites
                .AsNoTracking()
                .AnyAsync(f => f.AccountId == accountId
                    && f.PropertyId == propertyId);
        }

        // Đếm số bất động sản yêu thích đang khả dụng
        public async Task<int> CountAsync(int accountId)
        {
            if (accountId <= 0)
                return 0;

            return await GetAvailableFavorites(accountId)
                .CountAsync();
        }

        // Thêm bất động sản yêu thích
        public async Task<bool> AddAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            // Kiểm tra tài khoản đang hoạt động
            bool accountExists = await _context.Accounts
                .AnyAsync(a => a.Id == accountId
                    && a.IsActive);

            if (!accountExists)
                return false;

            // Kiểm tra bất động sản đang khả dụng
            bool propertyExists = await _context.Properties
                .AnyAsync(p => p.Id == propertyId
                    && p.Status == 1
                    && p.Category.IsActive);

            if (!propertyExists)
                return false;

            // Không thêm trùng dữ liệu
            if (await ExistsAsync(accountId, propertyId))
                return false;

            var favorite = new Favorite
            {
                AccountId = accountId,
                PropertyId = propertyId,
                CreatedAt = DateTime.Now
            };

            _context.Favorites.Add(favorite);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601
                        || sqlEx.Number == 2627))
            {
                // Xử lý trường hợp thêm trùng đồng thời
                _context.Entry(favorite).State =
                    EntityState.Detached;

                return false;
            }
        }

        // Bỏ bất động sản yêu thích
        public async Task<bool> RemoveAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            int affectedRows = await _context.Favorites
                .Where(f => f.AccountId == accountId
                    && f.PropertyId == propertyId)
                .ExecuteDeleteAsync();

            return affectedRows > 0;
        }
    }
}
