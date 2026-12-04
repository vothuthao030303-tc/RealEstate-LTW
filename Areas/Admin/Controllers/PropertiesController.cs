
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Helpers;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels.Admin;
using RealEstate.Models;

namespace RealEstate.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PropertiesController : Controller
    {
        private readonly IPropertyService _propertyService;
        private readonly ICategoryService _categoryService;

        public PropertiesController(
            IPropertyService propertyService,
            ICategoryService categoryService)
        {
            _propertyService = propertyService;
            _categoryService = categoryService;
        }

        // ========================================
        // 1. DANH SÁCH BẤT ĐỘNG SẢN
        // ========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? categoryId,
            byte? status,
            bool? isFeatured,
            string sortBy = "newest",
            int page = 1,
            int pageSize = 10)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            if (categoryId.HasValue && categoryId.Value <= 0)
                categoryId = null;

            if (status.HasValue &&
                !PropertyStatusHelper.IsValid(status.Value))
            {
                status = null;
            }

            string[] allowedSorts =
            {
                "newest",
                "oldest",
                "name-asc",
                "name-desc",
                "price-asc",
                "price-desc",
                "area-asc",
                "area-desc",
                "views-desc"
            };

            if (!allowedSorts.Contains(sortBy))
                sortBy = "newest";

            var filter = new PropertyListViewModel
            {
                Keyword = keyword,
                CategoryId = categoryId,
                Status = status,
                IsFeatured = isFeatured,
                SortBy = sortBy,
                Page = Math.Max(1, page),
                PageSize = pageSize
            };

            var model = await _propertyService
                .GetAdminListAsync(filter);

            return View(model);
        }

        // ========================================
        // 2. CHI TIẾT BẤT ĐỘNG SẢN
        // ========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyService
                .GetAdminDetailAsync(id);

            if (property == null)
            {
                TempData["Error"] =
                    "Không tìm thấy bất động sản.";

                return RedirectToAction(nameof(Index));
            }

            return View(property);
        }

        // Nạp danh mục cho form thêm và sửa
        private async Task LoadCategoriesAsync(
            PropertyFormViewModel model,
            int? currentCategoryId = null)
        {
            model.Categories = await _categoryService
                .GetAllCategoriesAsync();

            model.OriginalCategoryId = currentCategoryId;
        }

        // Chuyển ViewModel thành Entity
        private static Property MapToEntity(PropertyFormViewModel model)
        {
            return new Property
            {
                Id = model.Id,
                Name = model.Name,
                CategoryId = model.CategoryId,
                Description = model.Description,
                Price = model.Price,
                Area = model.Area,
                Address = model.Address,
                Province = model.Province,
                District = model.District,
                Ward = model.Ward,
                Bedrooms = model.Bedrooms,
                Bathrooms = model.Bathrooms,
                Floors = model.Floors,
                Direction = model.Direction,
                LegalStatus = model.LegalStatus,
                IsFeatured = model.IsFeatured
            };
        }

        // Chuyển Entity thành ViewModel
        private static PropertyFormViewModel MapToViewModel(
            Property property)
        {
            return new PropertyFormViewModel
            {
                Id = property.Id,
                Name = property.Name,
                CategoryId = property.CategoryId,
                Description = property.Description,
                Price = property.Price,
                Area = property.Area,
                Address = property.Address,
                Province = property.Province,
                District = property.District,
                Ward = property.Ward,
                Bedrooms = property.Bedrooms,
                Bathrooms = property.Bathrooms,
                Floors = property.Floors,
                Direction = property.Direction,
                LegalStatus = property.LegalStatus,
                IsFeatured = property.IsFeatured,
                Slug = property.Slug,
                Thumbnail = property.Thumbnail,
                Status = property.Status
            };
        }

        // ========================================
        // 3. THÊM BẤT ĐỘNG SẢN
        // ========================================

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new PropertyFormViewModel();

            await LoadCategoriesAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            PropertyFormViewModel model)
        {
            model.Id = 0;

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model);
                return View(model);
            }

            var property = MapToEntity(model);

            var result = await _propertyService
                .CreateAsync(property, model.ThumbnailFile);

            if (!result.Success)
            {
                ModelState.AddModelError(
                    string.Empty, result.Message);

                await LoadCategoriesAsync(model);

                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // ========================================
        // 4. SỬA BẤT ĐỘNG SẢN
        // ========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var property = await _propertyService
                .GetAdminDetailAsync(id);

            if (property == null)
            {
                TempData["Error"] =
                    "Không tìm thấy bất động sản.";

                return RedirectToAction(nameof(Index));
            }

            var model = MapToViewModel(property);

            await LoadCategoriesAsync(
                model, property.CategoryId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            PropertyFormViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var existing = await _propertyService
                .GetAdminDetailAsync(id);

            if (existing == null)
            {
                TempData["Error"] =
                    "Bất động sản không tồn tại.";

                return RedirectToAction(nameof(Index));
            }

            // Khôi phục dữ liệu chỉ đọc
            model.Slug = existing.Slug;
            model.Thumbnail = existing.Thumbnail;
            model.Status = existing.Status;

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(
                    model, existing.CategoryId);

                return View(model);
            }

            var property = MapToEntity(model);

            var result = await _propertyService
                .UpdateAsync(property, model.ThumbnailFile, model.RemoveThumbnail);

            if (!result.Success)
            {
                ModelState.AddModelError(
                    string.Empty, result.Message);

                await LoadCategoriesAsync(
                    model, existing.CategoryId);

                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // ========================================
        // 5. XÓA BẤT ĐỘNG SẢN
        // ========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _propertyService.DeleteAsync(id);

            TempData[result.Success ? "Success" : "Error"] =
                result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
    int id, byte status)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _propertyService
                .UpdateStatusAsync(id, status);

            TempData[result.Success ? "Success" : "Error"]
                = result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetFeatured(
    int id, bool isFeatured)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _propertyService
                .SetFeaturedAsync(id, isFeatured);

            TempData[result.Success ? "Success" : "Error"]
                = result.Message;

            return RedirectToAction(nameof(Index));
        }
    }
}
