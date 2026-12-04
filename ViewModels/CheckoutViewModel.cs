
using System.ComponentModel.DataAnnotations;

namespace RealEstate.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0[0-9]{9}$",
            ErrorMessage = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.")]
        [Display(Name = "Số điện thoại")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [StringLength(150)]
        [Display(Name = "Email")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        [StringLength(255)]
        [Display(Name = "Địa chỉ liên hệ")]
        public string CustomerAddress { get; set; } = string.Empty;

        [StringLength(1000,
            ErrorMessage = "Ghi chú không được vượt quá 1000 ký tự.")]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức giao dịch.")]
        [RegularExpression("^(Direct|BankTransfer)$",
            ErrorMessage = "Phương thức giao dịch không hợp lệ.")]
        public string PaymentMethod { get; set; } = "Direct";

        public bool ConfirmInformation { get; set; }

        public string CartToken { get; set; } = string.Empty;

        public CartViewModel Cart { get; set; } = new();
    }
}
