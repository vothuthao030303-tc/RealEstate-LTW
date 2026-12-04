
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;

namespace RealEstate.Controllers
{
    [Authorize]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public class OrderController : Controller
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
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

        // Trang xác nhận đặt mua
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            var model = await _service
                .GetCheckoutAsync(accountId);

            if (model == null)
                return Unauthorized();

            if (!model.Cart.CanCheckout)
            {
                TempData["Warning"] =
                    "Giỏ hàng chưa đủ điều kiện đặt mua.";

                return RedirectToAction(
                    "Index", "Cart");
            }

            return View(model);
        }

        // Xác nhận và tạo đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(
            [Bind(
                "CustomerName,CustomerPhone,CustomerEmail,"
                + "CustomerAddress,Note,PaymentMethod,"
                + "ConfirmInformation,CartToken")]
            CheckoutViewModel model)
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            var current = await _service
                .GetCheckoutAsync(accountId);

            if (current == null)
                return Unauthorized();

            if (!current.Cart.CanCheckout)
            {
                TempData["Warning"] =
                    "Giỏ hàng chưa đủ điều kiện đặt mua.";

                return RedirectToAction(
                    "Index", "Cart");
            }

            model.Cart = current.Cart;

            if (!model.ConfirmInformation)
            {
                ModelState.AddModelError(
                    nameof(model.ConfirmInformation),
                    "Vui lòng xác nhận thông tin đặt mua.");
            }

            if (model.CartToken != current.CartToken)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Giỏ hàng hoặc giá đã thay đổi. "
                    + "Vui lòng kiểm tra và xác nhận lại.");

                ModelState.Remove(
                    nameof(model.CartToken));

                model.CartToken = current.CartToken;

                ModelState.Remove(
                    nameof(model.ConfirmInformation));

                model.ConfirmInformation = false;

                return View(model);
            }

            if (!ModelState.IsValid)
                return View(model);

            var result = await _service
                .PlaceOrderAsync(accountId, model);

            if (!result.Success)
            {
                TempData["Error"] = result.Message;

                return RedirectToAction(
                    "Index", "Cart");
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(
                nameof(Success),
                new { id = result.OrderId });
        }

        // Trang đặt mua thành công
        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            var order = await _service.GetOrderAsync(
                accountId, id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // Lịch sử đơn hàng
        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? status,
            int page = 1)
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            if (!ModelState.IsValid
                || (status.HasValue
                    && (status.Value < 0 || status.Value > 4))
                || keyword?.Length > 100
                || page < 1)
            {
                Response.StatusCode = 400;

                var defaultModel =
                    await _service.GetHistoryAsync(
                        accountId, null, null, 1);

                return View(defaultModel);
            }

            var model = await _service.GetHistoryAsync(
                accountId,
                keyword,
                status,
                page);

            return View(model);
        }

        // Chi tiết đơn hàng
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            if (id <= 0)
                return NotFound();

            var order = await _service.GetOrderAsync(
                accountId, id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // Hủy đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            int accountId = GetAccountId();

            if (accountId <= 0)
                return Unauthorized();

            if (!ModelState.IsValid || id <= 0)
                return BadRequest();

            var order = await _service.GetOrderAsync(
                accountId, id);

            if (order == null)
                return NotFound();

            var result = await _service.CancelAsync(
                accountId, id);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(
                nameof(Detail), new { id });
        }
    }
}
