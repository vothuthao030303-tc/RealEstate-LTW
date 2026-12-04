
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Models;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels.Admin;

namespace RealEstate.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(
            ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // ==========================================
        // 1. DANH SÁCH DANH MỤC
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            bool? isActive,
            int page = 1,
            int pageSize = 10)
        {
            keyword = keyword?.Trim();
            page = Math.Max(1, page);

            // Chỉ cho phép các kích thước trang hợp lệ
            int[] allowedSizes = { 5, 10, 20, 50 };

            if (!allowedSizes.Contains(pageSize))
                pageSize = 10;

            var result = await _categoryService.GetPagedAsync(
                keyword,
                isActive,
                page,
                pageSize);

            int totalPages = Math.Max(1,
                (int)Math.Ceiling(
                    (double)result.TotalItems / pageSize));

            // Xử lý khi trang hiện tại vượt quá tổng số trang
            if (page > totalPages)
            {
                page = totalPages;

                result = await _categoryService.GetPagedAsync(
                    keyword,
                    isActive,
                    page,
                    pageSize);
            }

            var model = new CategoryListViewModel
            {
                Categories = result.Items,
                Keyword = keyword,
                IsActive = isActive,
                Page = page,
                PageSize = pageSize,
                TotalItems = result.TotalItems
            };

            return View(model);
        }

        // ==========================================
        // 2. HIỂN THỊ FORM THÊM DANH MỤC
        // ==========================================

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoryFormViewModel
            {
                IsActive = true
            });
        }

        // ==========================================
        // 3. XỬ LÝ THÊM DANH MỤC
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CategoryFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var category = new Category
            {
                Name = model.Name,
                Slug = model.Slug ?? string.Empty,
                Description = model.Description,
                Image = null,
                IsActive = model.IsActive
            };

            var result = await _categoryService.CreateAsync(
                category,
                model.ImageFile);
            if (!result.Success)
            {
                var current = await _categoryService
                    .GetByIdAsync(model.Id);

                model.Image = current?.Image;

                ModelState.Remove(nameof(model.Image));

                ModelState.AddModelError(
                    string.Empty,
                    result.Message);

                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. HIỂN THỊ FORM SỬA DANH MỤC
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService
                .GetByIdAsync(id);

            if (category == null)
                return NotFound();

            var model = new CategoryFormViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                Image = category.Image,
                IsActive = category.IsActive
            };

            return View(model);
        }

        // ==========================================
        // 5. XỬ LÝ CẬP NHẬT DANH MỤC
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            CategoryFormViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var existing = await _categoryService
                .GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            // Lấy ảnh hiện tại từ Database
            // Không tin tưởng đường dẫn ảnh gửi từ client
            model.Image = existing.Image;

            ModelState.Remove(nameof(model.Image));

            if (!ModelState.IsValid)
                return View(model);

            var category = new Category
            {
                Id = id,
                Name = model.Name,
                Slug = model.Slug ?? string.Empty,
                Description = model.Description,
                Image = existing.Image,
                IsActive = model.IsActive
            };
            var result = await _categoryService.UpdateAsync(
                category,
                model.ImageFile,
                model.RemoveImage);

            if (!result.Success)
            {
                var current = await _categoryService
                    .GetByIdAsync(model.Id);

                model.Image = current?.Image;

                ModelState.Remove(nameof(model.Image));

                ModelState.AddModelError(
                    string.Empty,
                    result.Message);

                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 6. XÓA DANH MỤC
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            int id,
            string? keyword,
            bool? isActive,
            int page = 1,
            int pageSize = 10)
        {
            var result = await _categoryService
                .DeleteAsync(id);

            TempData[result.Success ? "Success" : "Error"] =
                result.Message;

            return RedirectToAction(nameof(Index), new
            {
                keyword,
                isActive,
                page,
                pageSize
            });
        }

        // ==========================================
        // 7. THAY ĐỔI TRẠNG THÁI
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(
            int id,
            string? keyword,
            bool? isActive,
            int page = 1,
            int pageSize = 10)
        {
            var result = await _categoryService
                .ToggleStatusAsync(id);

            TempData[result.Success ? "Success" : "Error"] =
                result.Message;

            return RedirectToAction(nameof(Index), new
            {
                keyword,
                isActive,
                page,
                pageSize
            });
        }
    }
}
