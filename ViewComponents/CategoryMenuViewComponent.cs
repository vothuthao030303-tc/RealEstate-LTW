using Microsoft.AspNetCore.Mvc;
using RealEstate.Services.Interfaces;

namespace RealEstate.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly ICategoryService _service;

        public CategoryMenuViewComponent(ICategoryService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _service.GetActiveCategoriesAsync();

            return View(categories);
        }
    }
}