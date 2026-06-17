using System.ComponentModel.DataAnnotations;

namespace RestaurantBookingApp.Models
{
    public class BookingViewModel
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [StringLength(20)]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Ngày đặt bàn là bắt buộc")]
        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Giờ đặt bàn là bắt buộc")]
        [StringLength(10)]
        public string BookingTime { get; set; }

        [Required(ErrorMessage = "Số người là bắt buộc")]
        [Range(1, 50, ErrorMessage = "Số người phải từ 1 đến 50")]
        public int NumberOfGuests { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }
    }
}
