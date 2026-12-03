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
        public async Task<IActionResult> Detail(int id)
        {
            if (id <= 0)
                return NotFound();
            var property = await _service.GetDetailAsync(id);
            if (property == null)
                return NotFound();
            return View(property);
        }
    }
}