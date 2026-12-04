
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;
using RealEstate.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace RealEstate.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMemoryCache _cache;
        private readonly IImageService _imageService;
        private readonly ILogger<CategoryService> _logger;

        private const string CacheKey = "ActiveCategories";

        public CategoryService(
            ICategoryRepository repository,
            IMemoryCache cache,
            IImageService imageService,
            ILogger<CategoryService> logger)
        {
            _repository = repository;
            _cache = cache;
            _imageService = imageService;
            _logger = logger;
        }

        // ==========================================
        // 1. LẤY DANH MỤC ĐANG HOẠT ĐỘNG
        // ==========================================

        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            var categories = await _cache.GetOrCreateAsync(
                CacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(10);

                    return await _repository
                        .GetActiveCategoriesAsync();
                });

            return categories ?? new List<Category>();
        }

        // ==========================================
        // 2. XÓA CACHE
        // ==========================================

        public void ClearCache()
        {
            _cache.Remove(CacheKey);
        }

        // ==========================================
        // 3. DANH SÁCH DANH MỤC
        // ==========================================

        public async Task<(List<Category> Items, int TotalItems)>
            GetPagedAsync(
                string? keyword,
                bool? isActive,
                int page,
                int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            return await _repository.GetPagedAsync(
                keyword,
                isActive,
                page,
                pageSize);
        }

        // ==========================================
        // 4. TÌM DANH MỤC THEO ID
        // ==========================================

        public async Task<Category?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.GetByIdAsync(id);
        }

        // ==========================================
        // 5. THÊM DANH MỤC
        // ==========================================


        public async Task<(bool Success, string Message)>
            CreateAsync(
                Category category,
                IFormFile? imageFile = null)
        {
            // Không nhận đường dẫn ảnh từ client
            category.Image = null;

            NormalizeCategory(category);

            var validation = ValidateCategory(category);

            if (!validation.Success)
                return validation;

            if (await _repository.ExistsNameAsync(category.Name))
            {
                return (false, "Tên danh mục đã tồn tại.");
            }

            if (await _repository.ExistsSlugAsync(category.Slug))
            {
                return (false, "Slug danh mục đã tồn tại.");
            }

            string? newImage = null;

            try
            {
                if (imageFile != null)
                {
                    newImage = await _imageService
                        .UploadCategoryImageAsync(imageFile);
                }

                category.Id = 0;
                category.Image = newImage;

                await _repository.AddAsync(category);
                await _repository.SaveChangesAsync();
            }
            catch (ArgumentException ex)
            {
                TryDeleteImage(newImage);

                return (false, ex.Message);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Lỗi lưu danh mục.");

                return (false,
                    "Không thể thêm danh mục. Vui lòng kiểm tra dữ liệu.");
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "Lỗi lưu hình ảnh.");

                return (false, "Không thể lưu hình ảnh danh mục.");
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Không có quyền ghi hình ảnh.");

                return (false, "Máy chủ không có quyền lưu hình ảnh.");
            }

            ClearCache();

            return (true, "Thêm danh mục thành công.");
        }

        // ==========================================
        // 6. CẬP NHẬT DANH MỤC
        // ==========================================

        public async Task<(bool Success, string Message)>
            UpdateAsync(
                Category category,
                IFormFile? imageFile = null, bool removeImage = false)
        {
            var existing = await _repository
                .GetByIdAsync(category.Id);

            if (existing == null)
            {
                return (false, "Không tìm thấy danh mục.");
            }

            string? oldImage = existing.Image;
            string? newImage = null;

            // Lấy ảnh cũ từ Database
            category.Image = oldImage;

            NormalizeCategory(category);

            var validation = ValidateCategory(category);

            if (!validation.Success)
                return validation;

            if (await _repository.ExistsNameAsync(
                category.Name, category.Id))
            {
                return (false, "Tên danh mục đã tồn tại.");
            }

            if (await _repository.ExistsSlugAsync(
                category.Slug, category.Id))
            {
                return (false, "Slug danh mục đã tồn tại.");
            }

            try
            {
                if (imageFile != null)
                {
                    newImage = await _imageService
                        .UploadCategoryImageAsync(imageFile);
                }

                existing.Name = category.Name;
                existing.Slug = category.Slug;
                existing.Description = category.Description;
                existing.IsActive = category.IsActive;

                existing.Image = newImage ??
                    (removeImage ? null : oldImage);
                await _repository.SaveChangesAsync();
            }
            catch (ArgumentException ex)
            {
                TryDeleteImage(newImage);

                return (false, ex.Message);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Lỗi cập nhật danh mục.");

                return (false, "Không thể cập nhật danh mục.");
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "Lỗi lưu hình ảnh.");

                return (false, "Không thể lưu hình ảnh danh mục.");
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Không có quyền ghi hình ảnh.");

                return (false, "Máy chủ không có quyền lưu hình ảnh.");
            }

            ClearCache();

            // Chỉ xóa ảnh cũ sau khi lưu Database thành công
            if (oldImage != existing.Image)
            {
                TryDeleteImage(oldImage);
            }

            return (true, "Cập nhật danh mục thành công.");
        }


        // ==========================================
        // 7. XÓA DANH MỤC
        // ==========================================

        public async Task<(bool Success, string Message)>
            DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
            {
                return (false, "Không tìm thấy danh mục.");
            }

            if (await _repository.HasPropertiesAsync(id))
            {
                return (false,
                    "Không thể xóa danh mục đang chứa bất động sản. " +
                    "Bạn có thể ngừng hoạt động danh mục này.");
            }

            string? oldImage = category.Image;

            try
            {
                _repository.Delete(category);

                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Lỗi xóa danh mục.");

                return (false,
                    "Không thể xóa danh mục do ràng buộc dữ liệu.");
            }

            ClearCache();

            TryDeleteImage(oldImage);

            return (true, "Xóa danh mục thành công.");
        }

        // ==========================================
        // 8. THAY ĐỔI TRẠNG THÁI
        // ==========================================

        public async Task<(bool Success, string Message)>
            ToggleStatusAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
            {
                return (false, "Không tìm thấy danh mục.");
            }

            try
            {
                category.IsActive = !category.IsActive;

                await _repository.SaveChangesAsync();

                ClearCache();

                string message = category.IsActive
                    ? "Đã kích hoạt danh mục."
                    : "Đã ngừng hoạt động danh mục.";

                return (true, message);
            }
            catch (DbUpdateException)
            {
                return (false,
                    "Không thể thay đổi trạng thái danh mục.");
            }
        }

        // ==========================================
        // 9. TẠO SLUG TIẾNG VIỆT
        // ==========================================

        public string GenerateSlug(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            string text = name
                .Trim()
                .ToLowerInvariant()
                .Replace('đ', 'd');

            text = text.Normalize(NormalizationForm.FormD);

            var builder = new StringBuilder();

            foreach (char character in text)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character)
                    != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            text = builder.ToString()
                .Normalize(NormalizationForm.FormC);

            // Thay ký tự đặc biệt và khoảng trắng bằng dấu -
            text = Regex.Replace(text, @"[^a-z0-9]+", "-");

            // Loại bỏ dấu - ở đầu và cuối
            return text.Trim('-');
        }

        // ==========================================
        // 10. CHUẨN HÓA DỮ LIỆU
        // ==========================================

        private void NormalizeCategory(Category category)
        {
            category.Name = category.Name?.Trim() ?? string.Empty;

            category.Description =
                string.IsNullOrWhiteSpace(category.Description)
                    ? null
                    : category.Description.Trim();

            category.Image =
                string.IsNullOrWhiteSpace(category.Image)
                    ? null
                    : category.Image.Trim();

            category.Slug = string.IsNullOrWhiteSpace(category.Slug)
                ? GenerateSlug(category.Name)
                : GenerateSlug(category.Slug);
        }

        // ==========================================
        // 11. KIỂM TRA DỮ LIỆU
        // ==========================================

        private (bool Success, string Message)
            ValidateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return (false, "Vui lòng nhập tên danh mục.");
            }

            if (category.Name.Length > 100)
            {
                return (false,
                    "Tên danh mục không được vượt quá 100 ký tự.");
            }

            if (string.IsNullOrWhiteSpace(category.Slug))
            {
                return (false, "Slug danh mục không hợp lệ.");
            }

            if (category.Slug.Length > 150)
            {
                return (false,
                    "Slug không được vượt quá 150 ký tự.");
            }

            if (category.Description?.Length > 500)
            {
                return (false,
                    "Mô tả không được vượt quá 500 ký tự.");
            }

            if (category.Image?.Length > 255)
            {
                return (false,
                    "Đường dẫn ảnh không được vượt quá 255 ký tự.");
            }

            return (true, string.Empty);
        }
        private void TryDeleteImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return;

            try
            {
                _imageService.DeleteCategoryImage(imagePath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Không thể dọn hình ảnh {ImagePath}",
                    imagePath);
            }
        }
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var categories = await _repository.GetAllAsync();

            return categories
                .OrderBy(c => c.Name)
                .ToList();
        }
    }
}
