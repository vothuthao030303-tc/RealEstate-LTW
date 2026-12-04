
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RealEstate.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RealEstate.ViewModels.Admin
{
    public class PropertyFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Tên bất động sản")]
        [Required(ErrorMessage = "Vui lòng nhập tên bất động sản.")]
        [StringLength(200, ErrorMessage = "Tên không vượt quá 200 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Danh mục")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
        public int CategoryId { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Giá bán (VNĐ)")]
        [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Giá bán phải lớn hơn 0 và nằm trong giới hạn cho phép.")]
        public decimal Price { get; set; }

        [Display(Name = "Diện tích (m²)")]
        [Required(ErrorMessage = "Vui lòng nhập diện tích.")]
        [Range(typeof(decimal), "0.01", "99999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Diện tích phải lớn hơn 0 và nằm trong giới hạn cho phép.")]
        public decimal Area { get; set; }

        [Display(Name = "Địa chỉ")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        [StringLength(255, ErrorMessage = "Địa chỉ không vượt quá 255 ký tự.")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Tỉnh/Thành phố")]
        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố.")]
        [StringLength(100)]
        public string Province { get; set; } = string.Empty;

        [Display(Name = "Quận/Huyện")]
        [StringLength(100)]
        public string? District { get; set; }

        [Display(Name = "Phường/Xã")]
        [StringLength(100)]
        public string? Ward { get; set; }

        [Display(Name = "Số phòng ngủ")]
        [Range(0, int.MaxValue, ErrorMessage = "Số phòng ngủ không được âm.")]
        public int Bedrooms { get; set; }

        [Display(Name = "Số phòng tắm")]
        [Range(0, int.MaxValue, ErrorMessage = "Số phòng tắm không được âm.")]
        public int Bathrooms { get; set; }

        [Display(Name = "Số tầng")]
        [Range(0, int.MaxValue, ErrorMessage = "Số tầng không được âm.")]
        public int Floors { get; set; }

        [Display(Name = "Hướng nhà")]
        [StringLength(50)]
        public string? Direction { get; set; }

        [Display(Name = "Pháp lý")]
        [StringLength(100)]
        public string? LegalStatus { get; set; }

        [Display(Name = "Bất động sản nổi bật")]
        public bool IsFeatured { get; set; }

        // Ảnh đại diện hiện tại
        [BindNever]
        [ValidateNever]
        public string? Thumbnail { get; set; }

        // File ảnh đại diện mới
        public IFormFile? ThumbnailFile { get; set; }

        // Đánh dấu xóa ảnh đại diện
        public bool RemoveThumbnail { get; set; }

        // Dữ liệu chỉ dùng để hiển thị
        [BindNever]
        public string? Slug { get; set; }


        [BindNever]
        public byte Status { get; set; } = 1;

        [BindNever]
        public List<Category> Categories { get; set; } = new();

        [BindNever]
        public int? OriginalCategoryId { get; set; }
    }
}
