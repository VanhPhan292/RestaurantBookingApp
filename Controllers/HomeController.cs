using Microsoft.AspNetCore.Mvc;
using RestaurantBookingApp.Services;

namespace RestaurantBookingApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILoggingService _loggingService;

        public HomeController(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public IActionResult Index()
        {
            var username = Request.Cookies["Username"];
            _loggingService.LogPageAccess("Home", "Index", username);

            return View();
        }

        public IActionResult About()
        {
            var username = Request.Cookies["Username"];
            _loggingService.LogPageAccess("Home", "About", username);

            return View();
        }
    }
}
