using Microsoft.AspNetCore.Mvc;
using RestaurantBookingApp.Services;
using RestaurantBookingApp.Data;

namespace RestaurantBookingApp.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoggingService _loggingService;

        public MenuController(ApplicationDbContext context, ILoggingService loggingService)
        {
            _context = context;
            _loggingService = loggingService;
        }

        public IActionResult Index()
        {
            var username = Request.Cookies["Username"];
            _loggingService.LogPageAccess("Menu", "Index", username);

            var menuItems = _context.MenuItems.Where(m => m.IsAvailable).ToList();
            return View(menuItems);
        }
    }
}
