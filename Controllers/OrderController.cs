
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
    }
}
