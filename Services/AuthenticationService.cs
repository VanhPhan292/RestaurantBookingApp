using RestaurantBookingApp.Models;

namespace RestaurantBookingApp.Services
{
    public interface IAuthenticationService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
        Task<User> AuthenticateAsync(string username, string password);
        void SetAuthenticationCookie(HttpResponse response, User user);
        void RemoveAuthenticationCookie(HttpResponse response);
    }

    public class AuthenticationService : IAuthenticationService
    {
        private const string AuthCookieName = "RestaurantAuthCookie";

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        public Task<User> AuthenticateAsync(string username, string password)
        {
            // This will be implemented by the controller
            // Just a placeholder
            return Task.FromResult<User>(null);
        }

        public void SetAuthenticationCookie(HttpResponse response, User user)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = response.HttpContext.Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(24)
            };

            response.Cookies.Append(AuthCookieName, user.Id.ToString(), cookieOptions);
            response.Cookies.Append("Username", user.Username, cookieOptions);
            response.Cookies.Append("UserRole", user.Role, cookieOptions);
        }

        public void RemoveAuthenticationCookie(HttpResponse response)
        {
            response.Cookies.Delete(AuthCookieName);
            response.Cookies.Delete("Username");
            response.Cookies.Delete("UserRole");
        }
    }
}
