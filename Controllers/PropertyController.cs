using Microsoft.AspNetCore.Mvc;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;

namespace RealEstate.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IPropertyService _service;

        public PropertyController(IPropertyService service)
        {
            _service = service;
        }
    
        public async Task<IActionResult> Index(PropertyFilterViewModel filter)
        {
            if (filter.MinPrice > filter.MaxPrice)
                ModelState.AddModelError("", "Khoảng giá không hợp lệ.");
            if (filter.MinArea > filter.MaxArea)
                ModelState.AddModelError("", "Khoảng diện tích không hợp lệ.");
            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return View(await _service.GetListAsync(new PropertyFilterViewModel()));
            }
            var model = await _service.GetListAsync(filter);
            return View(model);
        }

        // Xem chi tiết bất động sản
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Detail(int id)
        {
            // Kiểm tra tham số
            if (!ModelState.IsValid || id <= 0)
                return PropertyNotFound();

            // Lấy dữ liệu chi tiết
            var model = await _service.GetDetailViewModelAsync(id);
            if (model == null)
                return PropertyNotFound();

            // Cookie riêng cho từng bất động sản
            string cookieName = $"HomeViet.Viewed.{id}";

            // Chỉ ghi nhận nếu chưa có Cookie
            if (!Request.Cookies.ContainsKey(cookieName))
            {
                bool updated = await _service.IncrementViewCountAsync(id);
                if (updated)
                {
                    Response.Cookies.Append(cookieName, "1", new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = Request.IsHttps,
                        SameSite = SameSiteMode.Lax,
                        MaxAge = TimeSpan.FromMinutes(30),
                        Path = Url.Action(nameof(Detail), "Property", new { id }) ?? "/Property"
                    });
                }
                // Đồng bộ lượt xem từ Database
                var viewCount = await _service.GetViewCountAsync(id);
                // BĐS có thể vừa bị ngừng hoạt động
                if (!viewCount.HasValue)
                    return PropertyNotFound();
                model.Property.ViewCount = viewCount.Value;
            }

            // Hiển thị Detail
            return View(model);
        }

        // Giao diện lỗi 404 dành riêng cho bất động sản
        private IActionResult PropertyNotFound()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }
    }
}