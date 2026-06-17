using System.ComponentModel.DataAnnotations;

namespace RestaurantBookingApp.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Username là bắt buộc")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Username phải từ 3 đến 100 ký tự")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(255)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password là bắt buộc")]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "Password phải từ 6 ký tự trở lên")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Xác nhận password là bắt buộc")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password không khớp")]
        public string ConfirmPassword { get; set; }

        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string PhoneNumber { get; set; }
    }
}
