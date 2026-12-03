using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;

namespace RealEstate.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;
        private readonly IPasswordHasher<Account> _passwordHasher;

        public AccountService(IAccountRepository repository, IPasswordHasher<Account> passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        // Đăng ký tài khoản
        public async Task<(bool Success, string Message)> RegisterAsync(RegisterViewModel model)
        {
            var username = model.Username.Trim();
            var email = model.Email.Trim();
            // Kiểm tra trùng tên đăng nhập
            if (await _repository.UsernameExistsAsync(username))
            {
                return (false, "Tên đăng nhập đã tồn tại.");
            }
            // Kiểm tra trùng email
            if (await _repository.EmailExistsAsync(email))
            {
                return (false, "Email đã được sử dụng.");
            }
            // Lấy quyền khách hàng
            var role = await _repository.GetRoleByNameAsync("User");
            if (role == null)
            {
                return (false, "Không tìm thấy quyền khách hàng.");
            }
            // Khởi tạo tài khoản
            var account = new Account
            {
                Username = username,
                FullName = model.FullName.Trim(),
                Email = email,
                Phone = model.Phone?.Trim(),
                Address = model.Address?.Trim(),
                RoleId = role.Id,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            // Băm mật khẩu
            account.PasswordHash = _passwordHasher.HashPassword(account, model.Password);
            // Lưu tài khoản
            try
            {
                await _repository.AddAsync(account);
                await _repository.SaveChangesAsync();
                return (true, "Đăng ký tài khoản thành công.");
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return (false, "Tên đăng nhập hoặc email đã tồn tại.");
            }
        }

        // Xác minh đăng nhập
        public async Task<Account?> LoginAsync(LoginViewModel model)
        {
            var account = await _repository.GetByUsernameAsync(model.Username.Trim());
            // Kiểm tra tài khoản
            if (account == null || !account.IsActive)
            {
                return null;
            }
            // Kiểm tra mật khẩu chưa được thiết lập
            if (string.IsNullOrWhiteSpace(account.PasswordHash) ||
                account.PasswordHash == "NOT_A_VALID_PASSWORD_HASH")
            {
                return null;
            }
            PasswordVerificationResult result;
            try
            {
                result = _passwordHasher.VerifyHashedPassword(account, account.PasswordHash, model.Password);
            }
            catch (FormatException)
            {
                return null;
            }
            // Mật khẩu không chính xác
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }
            // Cập nhật hash nếu cần nâng cấp
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                account.PasswordHash = _passwordHasher.HashPassword(account, model.Password);
                await _repository.SaveChangesAsync();
            }
            return account;
        }

        // Lấy thông tin cá nhân
        public async Task<ProfileViewModel?> GetProfileAsync(int accountId)
        {
            var account = await _repository.GetByIdWithRoleAsync(accountId);
            // Kiểm tra tài khoản
            if (account == null || !account.IsActive)
            {
                return null;
            }
            // Chuyển Entity sang ViewModel
            return new ProfileViewModel
            {
                Username = account.Username,
                FullName = account.FullName,
                Email = account.Email,
                Phone = account.Phone,
                Address = account.Address,
                Avatar = account.Avatar,
                RoleName = account.Role?.Name ?? string.Empty,
                IsActive = account.IsActive,
                CreatedAt = account.CreatedAt
            };
        }

        // Cập nhật thông tin cá nhân
        public async Task<(bool Success, string Message)> UpdateProfileAsync(int accountId, EditProfileViewModel model)
        {
            // Kiểm tra tài khoản
            var account = await _repository.GetByIdAsync(accountId);
            if (account == null || !account.IsActive)
            {
                return (false, "Tài khoản không tồn tại hoặc đã bị khóa.");
            }
            // Chuẩn hóa dữ liệu
            var fullName = model.FullName.Trim();
            var email = model.Email.Trim();
            var phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
            var address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
            // Kiểm tra dữ liệu bắt buộc
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return (false, "Vui lòng nhập họ tên.");
            }
            if (string.IsNullOrWhiteSpace(email))
            {
                return (false, "Vui lòng nhập email.");
            }
            // Kiểm tra email thuộc tài khoản khác
            var existingAccount = await _repository.GetByEmailAsync(email);
            if (existingAccount != null &&
                existingAccount.Id != accountId)
            {
                return (false, "Email đã được sử dụng.");
            }
            // Chỉ cập nhật các thuộc tính được phép
            account.FullName = fullName;
            account.Email = email;
            account.Phone = phone;
            account.Address = address;
            try
            {
                await _repository.SaveChangesAsync();
                return (true, "Cập nhật thông tin thành công.");
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return (false, "Email đã được sử dụng.");
            }
        }

        // Đổi mật khẩu
        public async Task<(bool Success, string Message)> ChangePasswordAsync(int accountId, ChangePasswordViewModel model)
        {
            // Kiểm tra dữ liệu
            if (string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                string.IsNullOrWhiteSpace(model.NewPassword) ||
                string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                return (false, "Vui lòng nhập đầy đủ thông tin.");
            }
            if (model.CurrentPassword.Length > 24)
            {
                return (false, "Mật khẩu hiện tại không hợp lệ.");
            }
            if (model.NewPassword.Length < 6 || model.NewPassword.Length > 24)
            {
                return (false, "Mật khẩu mới phải từ 6 đến 24 ký tự.");
            }
            if (model.NewPassword != model.ConfirmPassword)
            {
                return (false, "Xác nhận mật khẩu không khớp.");
            }
            // Lấy tài khoản từ Database
            var account = await _repository.GetByIdAsync(accountId);
            if (account == null || !account.IsActive)
            {
                return (false, "Tài khoản không tồn tại hoặc đã bị khóa.");
            }
            // Kiểm tra PasswordHash hiện tại
            if (string.IsNullOrWhiteSpace(account.PasswordHash) || account.PasswordHash == "NOT_A_VALID_PASSWORD_HASH")
            {
                return (false, "Không thể xác minh mật khẩu hiện tại.");
            }
            PasswordVerificationResult verificationResult;
            try
            {
                verificationResult = _passwordHasher.VerifyHashedPassword(account, account.PasswordHash, model.CurrentPassword);
            }
            catch (FormatException)
            {
                return (false, "Không thể xác minh mật khẩu hiện tại.");
            }
            // Kiểm tra mật khẩu hiện tại
            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return (false, "Mật khẩu hiện tại không chính xác.");
            }
            // Không cho sử dụng lại mật khẩu hiện tại
            if (model.CurrentPassword == model.NewPassword)
            {
                return (false, "Mật khẩu mới phải khác mật khẩu hiện tại.");
            }
            // Băm mật khẩu mới
            account.PasswordHash = _passwordHasher.HashPassword(account, model.NewPassword);
            // Lưu thay đổi
            await _repository.SaveChangesAsync();
            return (true, "Đổi mật khẩu thành công.");
        }
    }
}