using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Services.Interfaces;
using RealEstate.ViewModels;
using System.Security.Claims;
using RealEstate.Helpers;

namespace RealEstate.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // Lấy ID của tài khoản đang đăng nhập
        private int? GetCurrentAccountId()
        {
            var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimValue, out int accountId) && accountId > 0)
            {
                return accountId;
            }
            return null;
        }

        // Xử lý phiên đăng nhập không còn hợp lệ
        private async Task<IActionResult> InvalidAccountAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ToastTitle"] = "Phiên đăng nhập không hợp lệ";
            TempData["Error"] = "Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(Login));
        }

        // Đăng ký
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            if (!ModelState.IsValid)
                return View(model);
            var result = await _accountService.RegisterAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }
            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Login));
        }

        // Đăng nhập
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            if (!ModelState.IsValid)
                return View(model);
            var account = await _accountService.LoginAsync(model);
            if (account == null || !account.IsActive || account.Role == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không hợp lệ, hoặc tài khoản đã bị khóa.");
                return View(model);
            }
            // Tạo thông tin xác thực
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.GivenName, account.FullName),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim(ClaimTypes.Role, account.Role.Name),
                // Dấu xác thực phiên đăng nhập
                new Claim(AccountSecurityHelper.PasswordVersionClaim,
                    AccountSecurityHelper.CreatePasswordVersion(account.PasswordHash))
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            // Cấu hình Cookie đăng nhập
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                AllowRefresh = true
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
            TempData["ToastTitle"] = "Đăng nhập thành công";
            TempData["Success"] = "Chào mừng bạn trở lại HomeViet!";
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        // Đăng xuất
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ToastTitle"] = "Đăng xuất thành công";
            TempData["Success"] = "Hẹn gặp lại bạn tại HomeViet!";
            return RedirectToAction("Index", "Home");
        }

        // Thông tin cá nhân
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var accountId = GetCurrentAccountId();
            // Kiểm tra thông tin xác thực
            if (!accountId.HasValue)
            {
                return await InvalidAccountAsync();
            }
            // Lấy thông tin tài khoản
            var model = await _accountService.GetProfileAsync(accountId.Value);
            // Tài khoản không tồn tại hoặc đã bị khóa
            if (model == null)
            {
                return await InvalidAccountAsync();
            }
            return View(model);
        }

        // Cập nhật thông tin cá nhân
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(EditProfileViewModel model)
        {
            // Lấy ID từ Claims
            var accountId = GetCurrentAccountId();
            if (!accountId.HasValue)
            {
                return await InvalidAccountAsync();
            }
            // Kiểm tra dữ liệu nhập
            if (!ModelState.IsValid)
            {
                TempData["ToastTitle"] = "Dữ liệu không hợp lệ";
                TempData["Error"] = "Vui lòng kiểm tra lại thông tin đã nhập.";
                return await ReturnProfileViewAsync(accountId.Value, model);
            }
            // Cập nhật thông tin
            var result = await _accountService.UpdateProfileAsync(accountId.Value, model);
            // Xử lý cập nhật thất bại
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                TempData["ToastTitle"] = "Cập nhật thất bại";
                TempData["Error"] = result.Message;
                return await ReturnProfileViewAsync(accountId.Value, model);
            }
            // Đồng bộ Claims sau khi cập nhật thành công
            var claimsRefreshed = await RefreshProfileClaimsAsync(accountId.Value);
            if (!claimsRefreshed)
            {
                // Dữ liệu đã lưu nhưng không thể làm mới phiên xác thực
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                TempData["ToastTitle"] = "Thông tin đã được cập nhật";
                TempData["Success"] = "Vui lòng đăng nhập lại để tiếp tục.";
                return RedirectToAction(nameof(Login));
            }
            // Thông báo thành công
            TempData["ToastTitle"] = "Cập nhật thành công";
            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Profile));
        }

        // Khôi phục thông tin Profile khi cập nhật thất bại
        private async Task<IActionResult> ReturnProfileViewAsync(int accountId, EditProfileViewModel input)
        {
            // Lấy lại thông tin tài khoản
            var profile = await _accountService.GetProfileAsync(accountId);
            if (profile == null)
            {
                return await InvalidAccountAsync();
            }
            // Giữ lại dữ liệu người dùng vừa nhập
            profile.FullName = input.FullName;
            profile.Email = input.Email;
            profile.Phone = input.Phone;
            profile.Address = input.Address;
            return View(nameof(Profile), profile);
        }

        // Đổi mật khẩu
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        // Xử lý đổi mật khẩu
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            // Lấy AccountId từ Claims
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int accountId))
            {
                return Challenge();
            }
            // Kiểm tra dữ liệu
            if (!ModelState.IsValid)
            {
                TempData["ToastTitle"] = "Dữ liệu không hợp lệ";
                TempData["Error"] = "Vui lòng kiểm tra thông tin đã nhập.";
                return View(model);
            }
            // Thực hiện đổi mật khẩu
            var result = await _accountService.ChangePasswordAsync(accountId, model);
            // Xử lý thất bại
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                TempData["ToastTitle"] = "Đổi mật khẩu thất bại";
                TempData["Error"] = result.Message;
                return View(model);
            }
            // Kết thúc phiên đăng nhập hiện tại
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // Thông báo thành công
            TempData["ToastTitle"] = "Đổi mật khẩu thành công";
            TempData["Success"] = "Vui lòng đăng nhập lại bằng mật khẩu mới.";
            return RedirectToAction(nameof(Login));
        }

        // Không có quyền truy cập
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        /// <summary>
        /// Đồng bộ thông tin cá nhân trong Claims sau khi cập nhật Profile thành công.
        /// </summary>
        private async Task<bool> RefreshProfileClaimsAsync(int accountId)
        {
            const string scheme = CookieAuthenticationDefaults.AuthenticationScheme;
            // Lấy phiên xác thực hiện tại
            var authResult = await HttpContext.AuthenticateAsync(scheme);
            if (!authResult.Succeeded || authResult.Principal == null || authResult.Properties == null)
            {
                return false;
            }
            // Kiểm tra đúng tài khoản đang đăng nhập
            var currentAccountId = authResult.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentAccountId != accountId.ToString())
            {
                return false;
            }
            // Đọc lại thông tin đã lưu trong Database
            var profile = await _accountService.GetProfileAsync(accountId);
            if (profile == null)
            {
                return false;
            }
            // Sao chép Claims hiện tại
            var principal = authResult.Principal.Clone();
            if (principal.Identity is not ClaimsIdentity identity || !identity.IsAuthenticated)
            {
                return false;
            }
            // Xóa Claims họ tên và Email cũ
            foreach (var claim in identity.FindAll(ClaimTypes.GivenName).ToList())
            {
                identity.RemoveClaim(claim);
            }
            foreach (var claim in identity.FindAll(ClaimTypes.Email).ToList())
            {
                identity.RemoveClaim(claim);
            }
            // Bổ sung thông tin mới từ Database
            identity.AddClaim(new Claim(ClaimTypes.GivenName, profile.FullName));
            identity.AddClaim(new Claim(ClaimTypes.Email, profile.Email));
            // Cập nhật Cookie, giữ nguyên thuộc tính xác thực
            await HttpContext.SignInAsync(scheme, principal, authResult.Properties);
            // Đồng bộ người dùng trong request hiện tại
            HttpContext.User = principal;
            return true;
        }
    }
}