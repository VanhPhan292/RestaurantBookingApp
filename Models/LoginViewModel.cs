using System.ComponentModel.DataAnnotations;

namespace RestaurantBookingApp.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username là bắt buộc")]
        [StringLength(100)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password là bắt buộc")]
        [StringLength(255)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
