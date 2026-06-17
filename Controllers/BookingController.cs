using Microsoft.AspNetCore.Mvc;
using RestaurantBookingApp.Models;
using RestaurantBookingApp.Services;
using RestaurantBookingApp.Data;

namespace RestaurantBookingApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoggingService _loggingService;

        public BookingController(ApplicationDbContext context, ILoggingService loggingService)
        {
            _context = context;
            _loggingService = loggingService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var username = Request.Cookies["Username"];
            var userId = Request.Cookies["RestaurantAuthCookie"];

            if (string.IsNullOrEmpty(userId))
            {
                _loggingService.LogUnauthorizedAccess("Booking", "Create", username);
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đặt bàn";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Create", "Booking") });
            }

            _loggingService.LogPageAccess("Booking", "Create", username);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookingViewModel model)
        {
            var username = Request.Cookies["Username"];
            var userIdStr = Request.Cookies["RestaurantAuthCookie"];

            if (string.IsNullOrEmpty(userIdStr))
            {
                _loggingService.LogUnauthorizedAccess("Booking", "Create", username);
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đặt bàn";
                return RedirectToAction("Login", "Account");
            }

            if (!int.TryParse(userIdStr, out int userId))
            {
                _loggingService.LogBookingFailed(username, "Invalid user ID");
                TempData["ErrorMessage"] = "Lỗi xác thực người dùng";
                return View(model);
            }

            _loggingService.LogBookingAttempt(username, model.NumberOfGuests, model.BookingDate);

            if (!ModelState.IsValid)
            {
                _loggingService.LogBookingFailed(username, "Model validation failed");
                return View(model);
            }

            if (model.BookingDate < DateTime.Today)
            {
                _loggingService.LogBookingFailed(username, "Booking date is in the past");
                ModelState.AddModelError("BookingDate", "Ngày đặt bàn phải là ngày hôm nay hoặc sau đó");
                return View(model);
            }

            var booking = new Booking
            {
                UserId = userId,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                BookingDate = model.BookingDate,
                BookingTime = model.BookingTime,
                NumberOfGuests = model.NumberOfGuests,
                Notes = model.Notes,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            try
            {
                _context.Bookings.Add(booking);
                _context.SaveChanges();
                _loggingService.LogBookingSuccess(username, booking.Id);
                TempData["SuccessMessage"] = "Đặt bàn thành công! Booking ID: " + booking.Id;
                return RedirectToAction("MyBookings");
            }
            catch (Exception ex)
            {
                _loggingService.LogBookingFailed(username, $"Exception: {ex.Message}");
                ModelState.AddModelError("", "Có lỗi xảy ra khi lưu booking");
                return View(model);
            }
        }

        public IActionResult MyBookings()
        {
            var username = Request.Cookies["Username"];
            var userIdStr = Request.Cookies["RestaurantAuthCookie"];

            if (string.IsNullOrEmpty(userIdStr))
            {
                _loggingService.LogUnauthorizedAccess("Booking", "MyBookings", username);
                TempData["ErrorMessage"] = "Vui lòng đăng nhập";
                return RedirectToAction("Login", "Account");
            }

            if (!int.TryParse(userIdStr, out int userId))
            {
                _loggingService.LogBookingFailed(username, "Invalid user ID");
                TempData["ErrorMessage"] = "Lỗi xác thực người dùng";
                return RedirectToAction("Index", "Home");
            }

            _loggingService.LogPageAccess("Booking", "MyBookings", username);

            var bookings = _context.Bookings.Where(b => b.UserId == userId).OrderByDescending(b => b.CreatedAt).ToList();
            return View(bookings);
        }
    }
}
