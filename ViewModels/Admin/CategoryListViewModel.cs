
using RealEstate.Models;

namespace RealEstate.ViewModels.Admin
{
    public class CategoryListViewModel
    {
        // Danh sách danh mục
        public List<Category> Categories { get; set; } = new();

        // Từ khóa tìm kiếm
        public string? Keyword { get; set; }

        // Lọc trạng thái
        public bool? IsActive { get; set; }

        // Trang hiện tại
        public int Page { get; set; } = 1;

        // Số bản ghi trên mỗi trang
        public int PageSize { get; set; } = 10;

        // Tổng số bản ghi
        public int TotalItems { get; set; }

        // Tổng số trang
        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling((double)TotalItems / PageSize)
                : 0;

        // Kiểm tra trang trước
        public bool HasPreviousPage => Page > 1;

        // Kiểm tra trang sau
        public bool HasNextPage => Page < TotalPages;

        // Vị trí bản ghi đầu tiên
        public int StartItem =>
            TotalItems == 0 ? 0 : (Page - 1) * PageSize + 1;

        // Vị trí bản ghi cuối cùng
        public int EndItem =>
            Math.Min(Page * PageSize, TotalItems);
    }
}
