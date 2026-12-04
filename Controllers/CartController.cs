
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Services.Interfaces;

namespace RealEstate.Controllers
{
    [Authorize]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public class CartController : Controller
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }

        private int GetAccountId()
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(claim, out int accountId)
                && accountId > 0
                    ? accountId
                    : 0;
        }

        // Trang giỏ hàng
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            var model = await _service
                .GetCartAsync(accountId);

            return View(model);
        }

        // Lấy danh sách PropertyId
        [HttpGet]
        public async Task<IActionResult> GetIds()
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            var ids = await _service
                .GetPropertyIdsAsync(accountId);

            return Json(new
            {
                success = true,
                propertyIds = ids,
                cartCount = ids.Count
            });
        }

        // Lấy số lượng giỏ hàng
        [HttpGet]
        public async Task<IActionResult> Count()
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            int count = await _service
                .GetCountAsync(accountId);

            return Json(new
            {
                success = true,
                cartCount = count
            });
        }

        // Lấy thông tin tổng hợp giỏ hàng
        [HttpGet]
        public async Task<IActionResult> Summary()
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            var cart = await _service
                .GetCartAsync(accountId);

            return Json(new
            {
                success = true,
                propertyIds = cart.Items
                    .Select(x => x.PropertyId)
                    .ToList(),

                cartCount = cart.TotalCount,

                availableCount = cart.AvailableCount,

                unavailableCount = cart.UnavailableCount,

                totalPrice = cart.TotalPrice,

                canCheckout = cart.CanCheckout
            });
        }

        // Thêm bất động sản
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            [FromForm] int propertyId)
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            if (!ModelState.IsValid || propertyId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Bất động sản không hợp lệ."
                });
            }

            var result = await _service.AddAsync(
                accountId, propertyId);

            return Json(result);
        }

        // Xóa bất động sản
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(
            [FromForm] int propertyId)
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            if (!ModelState.IsValid || propertyId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Bất động sản không hợp lệ."
                });
            }

            var result = await _service.RemoveAsync(
                accountId, propertyId);

            return Json(result);
        }
    }
}
