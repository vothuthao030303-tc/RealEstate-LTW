using Microsoft.AspNetCore.Mvc;
using RealEstate.Services.Interfaces;

namespace RealEstate.ViewComponents
{
    public class FeaturedPropertiesViewComponent : ViewComponent
    {
        private readonly IPropertyService _service;

        public FeaturedPropertiesViewComponent(IPropertyService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 8)
        {
            var properties = await _service.GetFeaturedAsync(count);

            return View(properties);
        }
    }
}