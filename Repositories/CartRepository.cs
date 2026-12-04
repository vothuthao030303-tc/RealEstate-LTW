
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;

namespace RealEstate.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Chỉ truy vấn giỏ hàng của tài khoản hiện tại
        private IQueryable<CartDetail> GetAccountItems(
            int accountId)
        {
            return _context.CartDetails
                .Where(x => x.Cart.AccountId == accountId);
        }

        // Lấy toàn bộ chi tiết giỏ hàng
        public async Task<List<CartDetail>> GetItemsAsync(
            int accountId)
        {
            if (accountId <= 0)
                return new List<CartDetail>();

            return await GetAccountItems(accountId)
                .AsNoTracking()
                .Include(x => x.Property)
                .ThenInclude(p => p.Category)
                    .Include(x => x.Property)
                .OrderByDescending(x => x.AddedAt)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        // Lấy danh sách PropertyId trong giỏ hàng
        public async Task<List<int>> GetPropertyIdsAsync(
            int accountId)
        {
            if (accountId <= 0)
                return new List<int>();

            return await GetAccountItems(accountId)
                .AsNoTracking()
                .Select(x => x.PropertyId)
                .ToListAsync();
        }

        // Đếm số bất động sản
        public async Task<int> CountAsync(int accountId)
        {
            if (accountId <= 0)
                return 0;

            return await GetAccountItems(accountId)
                .CountAsync();
        }

        // Kiểm tra bất động sản đã có trong giỏ
        public async Task<bool> ExistsAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            return await GetAccountItems(accountId)
                .AnyAsync(x => x.PropertyId == propertyId);
        }

        // Lấy hoặc tạo giỏ hàng
        private async Task<Cart> GetOrCreateCartAsync(
            int accountId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(
                    x => x.AccountId == accountId);

            if (cart != null)
                return cart;

            cart = new Cart
            {
                AccountId = accountId,
                CreatedAt = DateTime.Now
            };

            _context.Carts.Add(cart);

            try
            {
                await _context.SaveChangesAsync();

                return cart;
            }
            catch (DbUpdateException ex)
                when (IsDuplicate(ex))
            {
                // Một request khác đã tạo giỏ hàng
                _context.Entry(cart).State =
                    EntityState.Detached;

                return await _context.Carts
                    .FirstAsync(
                        x => x.AccountId == accountId);
            }
        }

        // Thêm bất động sản vào giỏ hàng
        public async Task<bool> AddAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            bool accountExists = await _context.Accounts
                .AnyAsync(a =>
                    a.Id == accountId && a.IsActive);

            if (!accountExists)
                return false;

            bool propertyAvailable =
                await _context.Properties.AnyAsync(p =>
                    p.Id == propertyId
                    && p.Status == 1
                    && p.Category.IsActive);

            if (!propertyAvailable)
                return false;

            if (await ExistsAsync(accountId, propertyId))
                return false;

            var cart = await GetOrCreateCartAsync(accountId);

            var item = new CartDetail
            {
                CartId = cart.Id,
                PropertyId = propertyId,
                AddedAt = DateTime.Now
            };

            _context.CartDetails.Add(item);

            cart.UpdatedAt = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException ex)
                when (IsDuplicate(ex))
            {
                _context.Entry(item).State =
                    EntityState.Detached;

                _context.Entry(cart).State =
                    EntityState.Unchanged;

                return false;
            }
        }

        // Xóa bất động sản khỏi giỏ hàng
        public async Task<bool> RemoveAsync(
            int accountId, int propertyId)
        {
            if (accountId <= 0 || propertyId <= 0)
                return false;

            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync();

            int affectedRows =
                await GetAccountItems(accountId)
                    .Where(x => x.PropertyId == propertyId)
                    .ExecuteDeleteAsync();

            if (affectedRows == 0)
                return false;

            await _context.Carts
                .Where(x => x.AccountId == accountId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        x => x.UpdatedAt,
                        x => (DateTime?)DateTime.Now));

            await transaction.CommitAsync();

            return true;
        }

        // Kiểm tra lỗi trùng Unique Index
        private static bool IsDuplicate(
            DbUpdateException exception)
        {
            return exception.InnerException
                is SqlException sqlException
                && (sqlException.Number == 2601
                    || sqlException.Number == 2627);
        }
    }
}
