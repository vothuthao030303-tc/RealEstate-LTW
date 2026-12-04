using Microsoft.EntityFrameworkCore;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;
using RealEstate.Helpers;

namespace RealEstate.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _repository;
        private readonly ICategoryService _categoryService;
        private readonly ILogger<PropertyService> _logger;
        private readonly IImageService _imageService;

        public PropertyService(
            IPropertyRepository repository,
            ICategoryService categoryService,
            ILogger<PropertyService> logger,
            IImageService imageService)
        {
            _repository = repository;
            _categoryService = categoryService;
            _logger = logger;
            _imageService = imageService;
        }

        public async Task<PropertyListViewModel> GetListAsync(PropertyFilterViewModel filter)
        {
            var available = _repository.GetAvailableProperties();
            var query = available;
            // Tìm kiếm theo tên, địa chỉ
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                string keyword = filter.Keyword.Trim();
                query = query.Where(p => p.Name.Contains(keyword) ||
                                    p.Address.Contains(keyword) ||
                                    p.Province.Contains(keyword));
            }
            // Lọc theo danh mục
            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            // Lọc theo tỉnh, thành phố
            if (!string.IsNullOrWhiteSpace(filter.Province))
                query = query.Where(p => p.Province == filter.Province);
            // Lọc theo khoảng giá
            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            // Lọc theo diện tích
            if (filter.MinArea.HasValue)
                query = query.Where(p => p.Area >= filter.MinArea.Value);
            if (filter.MaxArea.HasValue)
                query = query.Where(p => p.Area <= filter.MaxArea.Value);
            // Sắp xếp
            query = filter.SortBy switch
            {
                "price-asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
                "price-desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                "area-asc" => query.OrderBy(p => p.Area).ThenBy(p => p.Id),
                "area-desc" => query.OrderByDescending(p => p.Area).ThenBy(p => p.Id),
                _ => query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            };
            // Phân trang
            int pageSize = 9;
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            int currentPage = Math.Clamp(filter.Page, 1, Math.Max(1, totalPages));
            var properties = await query
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var categories = await _categoryService.GetActiveCategoriesAsync();
            var provinces = await available.Select(p => p.Province).Distinct().OrderBy(p => p).ToListAsync();
            var ceiling = await available.MaxAsync(p => (decimal?)p.Price) ?? 0m;
            var ids = properties.Select(p => p.Id).ToList();
            var recommendations = await available.Where(p => !ids.Contains(p.Id))
                .OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id).Take(4).ToListAsync();
            filter.Page = currentPage;
            return new PropertyListViewModel
            {
                Properties = properties,
                Provinces = provinces,
                PriceCeiling = ceiling,
                Recommendations = recommendations,
                Categories = categories,
                Filter = filter,
                CurrentPage = currentPage,
                TotalPages = totalPages,
                TotalItems = totalItems,
                PageSize = pageSize
            };
        }

        public async Task<Property?> GetDetailAsync(int id)
        {
            return await _repository.GetDetailAsync(id);
        }

        public async Task<PropertyDetailViewModel?> GetDetailViewModelAsync(int id)
        {
            // Kiểm tra ID hợp lệ
            if (id <= 0)
                return null;
            // Lấy thông tin bất động sản
            var property = await GetDetailAsync(id);
            // Không tồn tại hoặc không còn khả dụng
            if (property == null)
                return null;
            // Lấy danh sách hình ảnh hợp lệ
            var images = property.PropertyImages
                .Where(i => ImageUrlHelper.IsValid(i.ImageUrl))
                .OrderBy(i => i.SortOrder)
                .ThenBy(i => i.Id)
                .ToList();
            // Chuẩn hóa URL hình ảnh
            foreach (var image in images)
            {
                image.ImageUrl = ImageUrlHelper.Normalize(image.ImageUrl);
            }
            // Lấy danh sách tiện ích đang hoạt động
            var amenities = property.Amenities
                .Where(a => a.IsActive)
                .OrderBy(a => a.Name)
                .ThenBy(a => a.Id)
                .ToList();
            // Lấy tối đa 4 bất động sản liên quan
            var relatedProperties = await GetRelatedAsync(property.Id, property.CategoryId, 4);
            // Xác định ảnh chính
            string mainImageUrl;
            if (!string.IsNullOrWhiteSpace(property.Thumbnail))
            {
                mainImageUrl = property.Thumbnail;
            }
            else if (images.Count > 0)
            {
                mainImageUrl = images[0].ImageUrl;
            }
            else
            {
                mainImageUrl = ImageUrlHelper.Fallback;
            }
            // Tổng hợp dữ liệu cho giao diện Detail
            return new PropertyDetailViewModel
            {
                Property = property,
                Images = images,
                Amenities = amenities,
                RelatedProperties = relatedProperties,
                MainImageUrl = mainImageUrl
            };
        }

        // Ghi nhận lượt xem
        public async Task<bool> IncrementViewCountAsync(int id)
        {
            if (id <= 0)
                return false;
            return await _repository.IncrementViewCountAsync(id);
        }

        // Lấy lượt xem mới nhất
        public async Task<int?> GetViewCountAsync(int id)
        {
            if (id <= 0)
                return null;
            return await _repository.GetViewCountAsync(id);
        }

        public async Task<List<Property>> GetFeaturedAsync(int count)
        {
            return await _repository.GetFeaturedAsync(count);
        }

        public async Task<List<Property>> GetRelatedAsync(int id, int categoryId, int count)
        {
            return await _repository.GetRelatedAsync(id, categoryId, count);
        }


        // Chuẩn hóa dữ liệu đầu vào
        private static void NormalizeProperty(Property property)
        {
            property.Name = property.Name?.Trim() ?? "";
            property.Address = property.Address?.Trim() ?? "";
            property.Province = property.Province?.Trim() ?? "";

            property.Description = NormalizeOptional(property.Description);
            property.District = NormalizeOptional(property.District);
            property.Ward = NormalizeOptional(property.Ward);
            property.Direction = NormalizeOptional(property.Direction);
            property.LegalStatus = NormalizeOptional(property.LegalStatus);
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        // Kiểm tra nghiệp vụ tại Service
        private static string? ValidateProperty(Property property)
        {
            if (string.IsNullOrWhiteSpace(property.Name))
                return "Tên bất động sản không được để trống.";

            if (property.Name.Length > 200)
                return "Tên bất động sản không vượt quá 200 ký tự.";

            if (property.CategoryId <= 0)
                return "Vui lòng chọn danh mục.";

            if (property.Price <= 0 ||
                property.Price > 9999999999999999.99m ||
                decimal.Round(property.Price, 2) != property.Price)
                return "Giá bán không hợp lệ.";

            if (property.Area <= 0 ||
                property.Area > 99999999.99m ||
                decimal.Round(property.Area, 2) != property.Area)
                return "Diện tích không hợp lệ.";

            if (string.IsNullOrWhiteSpace(property.Address))
                return "Địa chỉ không được để trống.";

            if (property.Address.Length > 255)
                return "Địa chỉ không vượt quá 255 ký tự.";

            if (string.IsNullOrWhiteSpace(property.Province))
                return "Vui lòng nhập tỉnh/thành phố.";

            if (property.Province.Length > 100)
                return "Tỉnh/thành phố không vượt quá 100 ký tự.";

            if (property.District?.Length > 100 ||
                property.Ward?.Length > 100)
                return "Quận/huyện hoặc phường/xã vượt quá độ dài cho phép.";

            if (property.Direction?.Length > 50)
                return "Hướng nhà không vượt quá 50 ký tự.";

            if (property.LegalStatus?.Length > 100)
                return "Thông tin pháp lý không vượt quá 100 ký tự.";

            if (property.Bedrooms < 0 ||
                property.Bathrooms < 0 ||
                property.Floors < 0)
                return "Số phòng và số tầng không được âm.";

            return null;
        }

        // Tạo Slug duy nhất
        private async Task<string> GenerateUniqueSlugAsync(string name)
        {
            string baseSlug = _categoryService.GenerateSlug(name);

            if (string.IsNullOrWhiteSpace(baseSlug))
                baseSlug = "bat-dong-san";

            if (baseSlug.Length > 230)
                baseSlug = baseSlug[..230].TrimEnd('-');

            string slug = baseSlug;
            int index = 2;

            while (await _repository.SlugExistsAsync(slug))
            {
                slug = $"{baseSlug}-{index}";
                index++;
            }

            return slug;
        }

        // ========================================
        // ADMIN - QUẢN LÝ BẤT ĐỘNG SẢN
        // ========================================

        public async Task<ViewModels.Admin.PropertyListViewModel>
            GetAdminListAsync(
                ViewModels.Admin.PropertyListViewModel filter)
        {
            var source = _repository.GetAdminProperties();
            var query = source;

            // Chuẩn hóa bộ lọc
            filter.Keyword = filter.Keyword?.Trim();

            if (filter.Keyword?.Length > 200)
                filter.Keyword = filter.Keyword[..200];

            if (!new[] { 5, 10, 20, 50 }.Contains(filter.PageSize))
                filter.PageSize = 10;

            // Thống kê tổng quan
            filter.TotalProperties = await source.CountAsync();

            filter.AvailableProperties = await source.CountAsync(
                p => p.Status == 1 && p.Category.IsActive);

            filter.FeaturedProperties = await source.CountAsync(
                p => p.IsFeatured);

            // Tìm kiếm
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                string keyword = filter.Keyword;

                query = query.Where(p =>
                    p.Name.Contains(keyword) ||
                    p.Slug.Contains(keyword) ||
                    p.Address.Contains(keyword) ||
                    p.Province.Contains(keyword));
            }

            // Lọc danh mục
            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryId == filter.CategoryId.Value);
            }

            // Lọc trạng thái
            if (filter.Status.HasValue)
            {
                query = query.Where(p =>
                    p.Status == filter.Status.Value);
            }

            // Lọc bất động sản nổi bật
            if (filter.IsFeatured.HasValue)
            {
                query = query.Where(p =>
                    p.IsFeatured == filter.IsFeatured.Value);
            }

            // Sắp xếp
            query = filter.SortBy switch
            {
                "name-asc" => query
                    .OrderBy(p => p.Name)
                    .ThenBy(p => p.Id),

                "name-desc" => query
                    .OrderByDescending(p => p.Name)
                    .ThenBy(p => p.Id),

                "price-asc" => query
                    .OrderBy(p => p.Price)
                    .ThenBy(p => p.Id),

                "price-desc" => query
                    .OrderByDescending(p => p.Price)
                    .ThenBy(p => p.Id),

                "area-asc" => query
                    .OrderBy(p => p.Area)
                    .ThenBy(p => p.Id),

                "area-desc" => query
                    .OrderByDescending(p => p.Area)
                    .ThenBy(p => p.Id),

                "views-desc" => query
                    .OrderByDescending(p => p.ViewCount)
                    .ThenByDescending(p => p.Id),

                "oldest" => query
                    .OrderBy(p => p.CreatedAt)
                    .ThenBy(p => p.Id),

                _ => query
                    .OrderByDescending(p => p.CreatedAt)
                    .ThenByDescending(p => p.Id)
            };

            // Đếm kết quả sau khi lọc
            filter.TotalItems = await query.CountAsync();

            // Chuẩn hóa trang hiện tại
            filter.Page = Math.Clamp(
                filter.Page,
                1,
                Math.Max(1, filter.TotalPages));

            // Phân trang tại SQL Server
            filter.Properties = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            // Lấy tất cả danh mục, kể cả ngừng hoạt động
            var categories = await _categoryService.GetPagedAsync(
                null,
                null,
                1,
                50);

            filter.Categories = categories.Items;

            // Lấy các trang danh mục còn lại nếu có
            int categoryPages = (int)Math.Ceiling(
                categories.TotalItems / 50.0);

            for (int page = 2; page <= categoryPages; page++)
            {
                var result = await _categoryService.GetPagedAsync(
                    null, null, page, 50);

                filter.Categories.AddRange(result.Items);
            }

            filter.Categories = filter.Categories
                .OrderBy(c => c.Name)
                .ToList();

            return filter;
        }


        // ========================================
        // ADMIN - THÊM BẤT ĐỘNG SẢN
        // ========================================

        public async Task<(bool Success, string Message)>
            CreateAsync(
                Property property,
                IFormFile? thumbnailFile = null)
        {
            NormalizeProperty(property);

            var validationError = ValidateProperty(property);

            if (validationError != null)
                return (false, validationError);

            var category = await _categoryService
                .GetByIdAsync(property.CategoryId);

            if (category == null)
                return (false, "Danh mục không tồn tại.");

            if (!category.IsActive)
                return (false, "Danh mục đã ngừng hoạt động.");

            // Dữ liệu do hệ thống quản lý
            property.Id = 0;
            property.Slug = await GenerateUniqueSlugAsync(property.Name);
            property.Status = 1;
            property.ViewCount = 0;
            property.Thumbnail = null;
            property.CreatedAt = DateTime.Now;
            property.UpdatedAt = null;

            try
            {
                if (thumbnailFile != null)
                    property.Thumbnail = await _imageService.UploadPropertyThumbnailAsync(thumbnailFile);
                await _repository.AddAsync(property);
                await _repository.SaveChangesAsync();

                return (true, "Thêm bất động sản thành công.");
            }
            catch (ArgumentException ex) { return (false, ex.Message); }
            catch (IOException) { return (false, "Không thể lưu ảnh."); }
            catch (UnauthorizedAccessException) { return (false, "Không có quyền lưu ảnh."); }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Lỗi khi thêm bất động sản {Name}",
                    property.Name);

                return (false,
                    "Không thể thêm bất động sản. Vui lòng thử lại.");
            }
        }


        // ========================================
        // ADMIN - CẬP NHẬT BẤT ĐỘNG SẢN
        // ========================================

        public async Task<(bool Success, string Message)>
            UpdateAsync(
                Property property,
                IFormFile? thumbnailFile = null,
                bool removeThumbnail = false)
        {
            if (property.Id <= 0)
                return (false, "Mã bất động sản không hợp lệ.");

            NormalizeProperty(property);

            var validationError = ValidateProperty(property);

            if (validationError != null)
                return (false, validationError);

            var existing = await _repository
                .GetByIdAsync(property.Id);

            if (existing == null)
                return (false, "Bất động sản không tồn tại.");

            var category = await _categoryService
                .GetByIdAsync(property.CategoryId);

            if (category == null)
                return (false, "Danh mục không tồn tại.");

            // Cho phép giữ danh mục cũ đã ngừng hoạt động
            if (!category.IsActive &&
                property.CategoryId != existing.CategoryId)
            {
                return (false,
                    "Không thể chuyển sang danh mục ngừng hoạt động.");
            }

            string? oldThumbnail = existing.Thumbnail;
            // Chỉ cập nhật các trường được phép
            existing.Name = property.Name;
            existing.CategoryId = property.CategoryId;
            existing.Description = property.Description;
            existing.Price = property.Price;
            existing.Area = property.Area;
            existing.Address = property.Address;
            existing.Province = property.Province;
            existing.District = property.District;
            existing.Ward = property.Ward;
            existing.Bedrooms = property.Bedrooms;
            existing.Bathrooms = property.Bathrooms;
            existing.Floors = property.Floors;
            existing.Direction = property.Direction;
            existing.LegalStatus = property.LegalStatus;
            existing.IsFeatured = property.IsFeatured && existing.Status == 1 && category.IsActive;
            existing.UpdatedAt = DateTime.Now;

            // Giữ nguyên:
            // Slug, Status, Thumbnail, ViewCount, CreatedAt

            try
            {

                existing.Thumbnail = thumbnailFile != null
                    ? await _imageService.UploadPropertyThumbnailAsync(thumbnailFile)
                    : removeThumbnail ? null : oldThumbnail;
                // GetByIdAsync sử dụng FindAsync, Entity đã được EF Core theo dõi.
                await _repository.SaveChangesAsync();

                if (oldThumbnail != existing.Thumbnail) TryDeleteThumbnail(oldThumbnail);
                return (true, "Cập nhật bất động sản thành công.");
            }
            catch (ArgumentException ex) { return (false, ex.Message); }
            catch (IOException) { return (false, "Không thể lưu ảnh."); }
            catch (UnauthorizedAccessException) { return (false, "Không có quyền lưu ảnh."); }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Lỗi khi cập nhật bất động sản {Id}",
                    property.Id);

                return (false,
                    "Không thể cập nhật bất động sản. Vui lòng thử lại.");
            }
        }


        // ========================================
        // ADMIN - XÓA BẤT ĐỘNG SẢN
        // ========================================

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            if (id <= 0)
                return (false, "Mã bất động sản không hợp lệ.");

            var property = await _repository.GetByIdAsync(id);

            if (property == null)
                return (false, "Bất động sản không tồn tại.");

            // Bảo toàn lịch sử giao dịch
            if (property.Status is 2 or 3)
            {
                return (false,
                    "Không thể xóa bất động sản đã đặt cọc hoặc đã bán.");
            }

            // Kiểm tra dữ liệu liên quan
            if (await _repository.HasRelatedDataAsync(id))
            {
                return (false,
                    "Bất động sản có dữ liệu liên quan. " +
                    "Vui lòng chuyển sang trạng thái ngừng hoạt động.");
            }

            try
            {
                _repository.Delete(property);

                await _repository.SaveChangesAsync();

                TryDeleteThumbnail(property.Thumbnail);
                return (true, "Xóa bất động sản thành công.");
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Lỗi khi xóa bất động sản {Id}", id);

                return (false,
                    "Không thể xóa bất động sản do dữ liệu liên quan hoặc lỗi hệ thống.");
            }

        }


        public async Task<(bool Success, string Message)>
            UpdateStatusAsync(int id, byte status)
        {
            if (id <= 0)
                return (false, "Mã bất động sản không hợp lệ.");

            if (!PropertyStatusHelper.IsValid(status))
                return (false, "Trạng thái không hợp lệ.");

            var property = await _repository.GetByIdAsync(id);

            if (property == null)
                return (false, "Bất động sản không tồn tại.");

            if (property.Status == status)
                return (true, "Trạng thái không thay đổi.");

            if (!PropertyStatusHelper.CanTransition(
                property.Status, status))
            {
                return (false,
                    "Không thể chuyển sang trạng thái này.");
            }

            // Bảo vệ dữ liệu giao dịch
            if (await _repository.HasOrdersAsync(id))
            {
                return (false,
                    "Bất động sản đã có đơn hàng. " +
                    "Vui lòng xử lý tại chức năng quản lý đơn hàng.");
            }

            // Kiểm tra danh mục khi mở bán
            if (status == 1)
            {
                bool categoryActive = await _repository
                    .GetAdminProperties()
                    .AnyAsync(p => p.Id == id &&
                                   p.Category.IsActive);

                if (!categoryActive)
                {
                    return (false,
                        "Không thể mở bán vì danh mục " +
                        "đã ngừng hoạt động.");
                }
            }

            try
            {
                property.Status = status;

                // Tắt nổi bật nếu không còn đang bán
                if (status != 1)
                    property.IsFeatured = false;

                await _repository.SaveChangesAsync();

                return (true,
                    "Cập nhật trạng thái thành công.");
            }
            catch (DbUpdateException)
            {
                return (false,
                    "Không thể cập nhật trạng thái bất động sản.");
            }
        }


        public async Task<(bool Success, string Message)>
            SetFeaturedAsync(int id, bool isFeatured)
        {
            if (id <= 0)
                return (false, "Mã bất động sản không hợp lệ.");

            var property = await _repository.GetByIdAsync(id);

            if (property == null)
                return (false, "Bất động sản không tồn tại.");

            if (isFeatured)
            {
                if (property.Status != 1)
                {
                    return (false,
                        "Chỉ bất động sản đang bán " +
                        "mới được đặt nổi bật.");
                }

                bool categoryActive = await _repository
                    .GetAdminProperties()
                    .AnyAsync(p => p.Id == id &&
                                   p.Category.IsActive);

                if (!categoryActive)
                {
                    return (false,
                        "Danh mục đã ngừng hoạt động.");
                }
            }

            try
            {
                property.IsFeatured = isFeatured;

                await _repository.SaveChangesAsync();

                return (true, isFeatured
                    ? "Đã đặt bất động sản nổi bật."
                    : "Đã bỏ nổi bật bất động sản.");
            }
            catch (DbUpdateException)
            {
                return (false,
                    "Không thể cập nhật trạng thái nổi bật.");
            }
        }

        // Lấy chi tiết dành riêng cho Admin
        public async Task<Property?> GetAdminDetailAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.GetAdminDetailAsync(id);
        }
        private void TryDeleteThumbnail(string? imagePath)
        {
            try
            {
                _imageService.DeletePropertyThumbnail(imagePath);
            }
            catch (IOException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
        }
    }
}
