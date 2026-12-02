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
    }
}