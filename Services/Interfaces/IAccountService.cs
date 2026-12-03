using RealEstate.Models;
using RealEstate.ViewModels;

namespace RealEstate.Services.Interfaces
{
    public interface IAccountService
    {
        // Đăng ký tài khoản
        Task<(bool Success, string Message)> RegisterAsync(RegisterViewModel model);

        // Xác minh đăng nhập
        Task<Account?> LoginAsync(LoginViewModel model);

        // Lấy thông tin cá nhân
        Task<ProfileViewModel?> GetProfileAsync(int accountId);

        // Cập nhật thông tin cá nhân
        Task<(bool Success, string Message)> UpdateProfileAsync(int accountId, EditProfileViewModel model);

        // Đổi mật khẩu
        Task<(bool Success, string Message)> ChangePasswordAsync(int accountId, ChangePasswordViewModel model);
    }
}