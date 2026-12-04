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

        public PropertyService(IPropertyRepository repository,
            ICategoryService categoryService)
        {
            _repository = repository;
            _categoryService = categoryService;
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
    }
}
