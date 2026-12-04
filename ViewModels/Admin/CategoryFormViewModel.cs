
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace RealEstate.ViewModels.Admin
{
    public class CategoryFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Tên danh mục")]
        [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
        [StringLength(100,
            ErrorMessage = "Tên danh mục tối đa 100 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Slug")]
        [StringLength(150,
            ErrorMessage = "Slug tối đa 150 ký tự.")]
        public string? Slug { get; set; }

        [Display(Name = "Mô tả")]
        [StringLength(500,
            ErrorMessage = "Mô tả tối đa 500 ký tự.")]
        public string? Description { get; set; }

        [Display(Name = "Hình ảnh hiện tại")]
        [StringLength(255)]
        public string? Image { get; set; }

        [Display(Name = "Hình ảnh danh mục")]
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }

        [Display(Name = "Trạng thái hoạt động")]
        public bool IsActive { get; set; } = true;
    }
}
