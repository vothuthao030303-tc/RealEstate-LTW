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
    public class FavoriteController : Controller
    {
        private readonly IFavoriteService _service;

        public FavoriteController(IFavoriteService service)
        {
            _service = service;
        }

        // Lấy ID tài khoản đang đăng nhập
        private int GetAccountId()
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(claim, out int accountId)
                && accountId > 0
                    ? accountId
                    : 0;
        }

        // Trang danh sách yêu thích
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            var model = await _service.GetListAsync(accountId);

            return View(model);
        }

        // Lấy danh sách ID bất động sản yêu thích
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
                propertyIds = ids
            });
        }

        // Lấy số lượng bất động sản yêu thích
        [HttpGet]
        public async Task<IActionResult> Count()
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            int count = await _service.GetCountAsync(accountId);

            return Json(new
            {
                success = true,
                favoriteCount = count
            });
        }

        // Thêm bất động sản yêu thích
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

        // Bỏ bất động sản yêu thích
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
