
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;
using RealEstate.ViewModels;

namespace RealEstate.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(
            ApplicationDbContext context,
            ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Account?> GetAccountAsync(
            int accountId)
        {
            return await _context.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.Id == accountId && a.IsActive);
        }

        public async Task<Order?> GetByIdAsync(
            int accountId, int orderId)
        {
            if (accountId <= 0 || orderId <= 0)
                return null;

            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId
                    && o.AccountId == accountId);
        }

        // Tạo dấu nhận diện nội dung và giá giỏ hàng
        public static string BuildCartToken(
            IEnumerable<CartDetail> items)
        {
            var content = string.Join("|", items
                .OrderBy(x => x.PropertyId)
                .Select(x =>
                    x.PropertyId.ToString(
                        CultureInfo.InvariantCulture)
                    + ":"
                    + x.Property.Price.ToString(
                        "0.00",
                        CultureInfo.InvariantCulture)));

            return Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(content)));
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

        public async Task<OrderResultViewModel> CreateAsync(
            int accountId, CheckoutViewModel model)
        {
            if (accountId <= 0)
                return Fail("Tài khoản không hợp lệ.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // 1. Kiểm tra tài khoản
                bool accountExists =
                    await _context.Accounts.AnyAsync(a =>
                        a.Id == accountId && a.IsActive);

                if (!accountExists)
                    return Fail("Tài khoản không khả dụng.");

                // 2. Lấy giỏ hàng của tài khoản hiện tại
                var cart = await _context.Carts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c =>
                        c.AccountId == accountId);

                if (cart == null)
                    return Fail("Giỏ hàng đang rỗng.");

                // 3. Đọc lại giá và trạng thái từ Database
                var items = await _context.CartDetails
                    .AsNoTracking()
                    .Include(x => x.Property)
                    .ThenInclude(p => p.Category)
                    .Where(x => x.CartId == cart.Id)
                    .OrderBy(x => x.PropertyId)
                    .ToListAsync();

                if (items.Count == 0)
                    return Fail("Giỏ hàng đang rỗng.");

                // 4. Kiểm tra bất động sản khả dụng
                if (items.Any(x =>
                    x.Property.Status != 1
                    || !x.Property.Category.IsActive
                    || x.Property.Price <= 0))
                {
                    return Fail(
                        "Giỏ hàng có bất động sản không còn khả dụng.");
                }

                // 5. Phát hiện thay đổi giỏ hàng hoặc giá
                if (!string.Equals(
                    BuildCartToken(items),
                    model.CartToken,
                    StringComparison.Ordinal))
                {
                    return Fail(
                        "Giỏ hàng hoặc giá đã thay đổi. "
                        + "Vui lòng kiểm tra và xác nhận lại.");
                }

                // 6. Tính tổng tiền từ Database
                decimal totalAmount =
                    items.Sum(x => x.Property.Price);

                // Giới hạn decimal(18,2)
                if (totalAmount <= 0
                    || totalAmount > 9999999999999999.99m)
                {
                    return Fail("Tổng giá trị không hợp lệ.");
                }

                var now = DateTime.Now;

                // 7. Giữ chỗ từng bất động sản
                foreach (var item in items)
                {
                    int propertyId = item.PropertyId;

                    int affectedRows =
                        await _context.Properties
                            .Where(p =>
                                p.Id == propertyId
                                && p.Status == 1
                                && p.Category.IsActive
                                && p.Price == item.Property.Price)
                            .ExecuteUpdateAsync(setters =>
                                setters
                                    .SetProperty(
                                        p => p.Status,
                                        (byte)2)
                                    .SetProperty(
                                        p => p.UpdatedAt,
                                        (DateTime?)now));

                    if (affectedRows != 1)
                    {
                        await transaction.RollbackAsync();

                        return Fail(
                            "Bất động sản vừa thay đổi trạng thái. "
                            + "Vui lòng kiểm tra lại giỏ hàng.");
                    }
                }

                // 8. Tạo mã đơn hàng tối đa 30 ký tự
                string orderCode =
                    "HV" + Guid.NewGuid()
                        .ToString("N")[..26]
                        .ToUpperInvariant();

                // 9. Tạo Order
                var order = new Order
                {
                    AccountId = accountId,

                    OrderCode = orderCode,

                    CustomerName =
                        model.CustomerName.Trim(),

                    CustomerPhone =
                        model.CustomerPhone.Trim(),

                    CustomerEmail =
                        model.CustomerEmail.Trim(),

                    CustomerAddress =
                        model.CustomerAddress.Trim(),

                    Note = string.IsNullOrWhiteSpace(model.Note)
                        ? null
                        : model.Note.Trim(),

                    PaymentMethod =
                        model.PaymentMethod == "BankTransfer"
                            ? "Chuyển khoản"
                            : "Giao dịch trực tiếp",

                    TotalAmount = totalAmount,

                    DepositAmount = 0,

                    PaymentStatus = 0,

                    Status = 0,

                    CreatedAt = now
                };

                // 10. Tạo OrderDetails
                foreach (var item in items)
                {
                    order.OrderDetails.Add(new OrderDetail
                    {
                        PropertyId = item.PropertyId,

                        PropertyName = item.Property.Name,

                        UnitPrice = item.Property.Price,

                        DiscountAmount = 0
                    });
                }

                _context.Orders.Add(order);

                await _context.SaveChangesAsync();

                // 11. Xóa các BĐS đã đặt mua khỏi giỏ
                var itemIds = items
                    .Select(x => x.Id)
                    .ToList();

                int removedRows =
                    await _context.CartDetails
                        .Where(x =>
                            x.CartId == cart.Id
                            && itemIds.Contains(x.Id))
                        .ExecuteDeleteAsync();

                if (removedRows != items.Count)
                {
                    await transaction.RollbackAsync();

                    _context.ChangeTracker.Clear();

                    return Fail(
                        "Giỏ hàng đã thay đổi. Vui lòng thử lại.");
                }

                // 12. Cập nhật thời gian giỏ hàng
                await _context.Carts
                    .Where(c => c.Id == cart.Id)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(
                            c => c.UpdatedAt,
                            (DateTime?)now));

                // 13. Hoàn tất Transaction
                await transaction.CommitAsync();

                return new OrderResultViewModel
                {
                    Success = true,
                    OrderId = order.Id,
                    OrderCode = order.OrderCode,
                    Message = "Đặt mua bất động sản thành công."
                };
            }
            catch (Exception ex)
            {
                // Dispose Transaction sẽ rollback nếu chưa commit.
                _context.ChangeTracker.Clear();

                _logger.LogError(
                    ex,
                    "Không thể tạo đơn hàng cho AccountId {AccountId}",
                    accountId);

                var sqlException =
                    ex as SqlException
                    ?? ex.InnerException as SqlException;

                if (sqlException?.Number == 1205)
                {
                    return Fail(
                        "Bất động sản đang được xử lý bởi giao dịch khác. "
                        + "Vui lòng kiểm tra lại giỏ hàng.");
                }

                return Fail(
                    "Không thể xác nhận kết quả đặt mua. "
                    + "Vui lòng kiểm tra lại trước khi thực hiện tiếp.");
            }
        }
    }
}
