using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace RealEstate.ViewModels
{
    public class ProfileViewModel : EditProfileViewModel
    {
        [BindNever]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; } = string.Empty;

        [BindNever]
        public string? Avatar { get; set; }

        [BindNever]
        [Display(Name = "Vai trò")]
        public string RoleName { get; set; } = string.Empty;

        [BindNever]
        [Display(Name = "Trạng thái tài khoản")]
        public bool IsActive { get; set; }

        [BindNever]
        [Display(Name = "Ngày tạo tài khoản")]
        public DateTime CreatedAt { get; set; }
    }
}