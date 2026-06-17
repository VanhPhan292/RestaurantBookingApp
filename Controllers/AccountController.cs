using Microsoft.AspNetCore.Mvc;
using RestaurantBookingApp.Models;
using RestaurantBookingApp.Services;
using RestaurantBookingApp.Data;

namespace RestaurantBookingApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthenticationService _authService;
        private readonly ILoggingService _loggingService;
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _context;

        public AccountController(
            IAuthenticationService authService,
            ILoggingService loggingService,
            IUserService userService,
            ApplicationDbContext context)
        {
            _authService = authService;
            _loggingService = loggingService;
            _userService = userService;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            _loggingService.LogPageAccess("Account", "Register");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            _loggingService.LogRegisterAttempt(model.Username, model.Email);

            if (!ModelState.IsValid)
            {
                _loggingService.LogRegisterFailed(model.Username, "Model validation failed");
                return View(model);
            }

            var existingUser = await _userService.GetUserByUsernameAsync(model.Username);
            if (existingUser != null)
            {
                _loggingService.LogRegisterFailed(model.Username, "Username already exists");
                ModelState.AddModelError("Username", "Username already exists");
                return View(model);
            }

            var existingEmail = await _userService.GetUserByEmailAsync(model.Email);
            if (existingEmail != null)
            {
                _loggingService.LogRegisterFailed(model.Username, "Email already exists");
                ModelState.AddModelError("Email", "Email already exists");
                return View(model);
            }

            var success = await _userService.RegisterUserAsync(model);
            if (success)
            {
                _loggingService.LogRegisterSuccess(model.Username);
                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }

            _loggingService.LogRegisterFailed(model.Username, "Registration failed");
            ModelState.AddModelError("", "Registration failed. Please try again.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            _loggingService.LogPageAccess("Account", "Login");
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            _loggingService.LogLoginAttempt(model.Username);

            if (!ModelState.IsValid)
            {
                _loggingService.LogLoginFailed(model.Username, "Model validation failed");
                return View(model);
            }

            var user = await _userService.GetUserByUsernameAsync(model.Username);
            if (user == null)
            {
                _loggingService.LogLoginFailed(model.Username, "User not found");
                ModelState.AddModelError("", "Username hoặc password không chính xác");
                return View(model);
            }

            if (!user.IsActive)
            {
                _loggingService.LogLoginFailed(model.Username, "User account is inactive");
                ModelState.AddModelError("", "Tài khoản này đã bị vô hiệu hóa");
                return View(model);
            }

            if (!_authService.VerifyPassword(model.Password, user.PasswordHash))
            {
                _loggingService.LogLoginFailed(model.Username, "Invalid password");
                ModelState.AddModelError("", "Username hoặc password không chính xác");
                return View(model);
            }

            _authService.SetAuthenticationCookie(Response, user);
            _loggingService.LogLoginSuccess(model.Username);
            TempData["SuccessMessage"] = $"Chào mừng {user.FullName}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            return SignOutAndRedirect();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LogoutPost()
        {
            return SignOutAndRedirect();
        }

        private IActionResult SignOutAndRedirect()
        {
            var username = Request.Cookies["Username"];
            _loggingService.LogLogout(username);

            _authService.RemoveAuthenticationCookie(Response);
            TempData["SuccessMessage"] = "Đăng xuất thành công";

            return RedirectToAction("Index", "Home");
        }
    }
}
