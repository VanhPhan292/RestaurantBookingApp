using Microsoft.AspNetCore.Mvc;
using RestaurantBookingApp.Services;
using RestaurantBookingApp.Data;

namespace RestaurantBookingApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoggingService _loggingService;

        public AdminController(ApplicationDbContext context, ILoggingService loggingService)
        {
            _context = context;
            _loggingService = loggingService;
        }

        public IActionResult Index()
        {
            var username = Request.Cookies["Username"];
            var userRole = Request.Cookies["UserRole"];

            if (userRole != "Admin")
            {
                _loggingService.LogUnauthorizedAccess("Admin", "Index", username);
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập trang admin";
                return RedirectToAction("Index", "Home");
            }

            _loggingService.LogPageAccess("Admin", "Index", username);

            var bookings = _context.Bookings.OrderByDescending(b => b.CreatedAt).ToList();
            return View("Index", new AdminViewModel { Bookings = bookings });
        }

        public IActionResult Users()
        {
            var username = Request.Cookies["Username"];
            var userRole = Request.Cookies["UserRole"];

            if (userRole != "Admin")
            {
                _loggingService.LogUnauthorizedAccess("Admin", "Users", username);
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập trang admin";
                return RedirectToAction("Index", "Home");
            }

            _loggingService.LogPageAccess("Admin", "Users", username);

            var users = _context.Users.ToList();
            return View(users);
        }
    }

    public class AdminViewModel
    {
        public List<RestaurantBookingApp.Models.Booking> Bookings { get; set; }
    }
}
