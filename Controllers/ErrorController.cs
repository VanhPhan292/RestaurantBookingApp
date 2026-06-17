using Microsoft.AspNetCore.Mvc;
using RestaurantBookingApp.Services;

namespace RestaurantBookingApp.Controllers
{
    public class ErrorController : Controller
    {
        private readonly ILoggingService _loggingService;

        public ErrorController(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public IActionResult Index(int? statusCode = null)
        {
            var username = Request.Cookies["Username"];
            _loggingService.LogPageAccess("Error", "Index", username);

            return View();
        }

        [HttpGet("/Error/DemoException")]
        public IActionResult DemoException()
        {
            var username = Request.Cookies["Username"];
            _loggingService.LogPageAccess("Error", "DemoException", username);

            try
            {
                throw new InvalidOperationException("Đây là một lỗi demo được tạo cố ý để thử nghiệm logging hệ thống");
            }
            catch (Exception ex)
            {
                _loggingService.LogException(ex, "Demo exception endpoint triggered");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
