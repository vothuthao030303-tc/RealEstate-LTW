
using RealEstate.Models;

namespace RealEstate.ViewModels.Admin
{
    public class PropertyListViewModel
    {
        // Danh sách dữ liệu
        public List<Property> Properties { get; set; } = new();

        public List<Category> Categories { get; set; } = new();

        // Bộ lọc
        public string? Keyword { get; set; }

        public int? CategoryId { get; set; }

        public byte? Status { get; set; }

        public bool? IsFeatured { get; set; }

        public string SortBy { get; set; } = "newest";

        // Thống kê
        public int TotalProperties { get; set; }

        public int AvailableProperties { get; set; }

        public int FeaturedProperties { get; set; }

        // Phân trang
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalItems { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling(
                    (double)TotalItems / PageSize)
                : 0;

        public bool HasPreviousPage => Page > 1;

        public bool HasNextPage => Page < TotalPages;

        public int StartItem =>
            TotalItems == 0
                ? 0
                : (Page - 1) * PageSize + 1;

        public int EndItem =>
            Math.Min(Page * PageSize, TotalItems);
    }
}
