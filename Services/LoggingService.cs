using Microsoft.AspNetCore.Http;

namespace RestaurantBookingApp.Services
{
    public interface ILoggingService
    {
        void LogPageAccess(string controller, string action, string username = null);
        void LogRegisterAttempt(string username, string email);
        void LogRegisterSuccess(string username);
        void LogRegisterFailed(string username, string reason);
        void LogLoginAttempt(string username);
        void LogLoginSuccess(string username);
        void LogLoginFailed(string username, string reason);
        void LogLogout(string username);
        void LogBookingAttempt(string username, int numberOfGuests, DateTime bookingDate);
        void LogBookingSuccess(string username, int bookingId);
        void LogBookingFailed(string username, string reason);
        void LogUnauthorizedAccess(string controller, string action, string username = null);
        void LogException(Exception ex, string additionalInfo = null);
    }

    public class LoggingService : ILoggingService
    {
        private readonly ILogger<LoggingService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoggingService(ILogger<LoggingService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetClientIp()
        {
            var remoteIpAddress = _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            return remoteIpAddress ?? "Unknown";
        }

        private string GetEndpoint()
        {
            var request = _httpContextAccessor?.HttpContext?.Request;
            return request != null ? $"{request.Method} {request.Path}" : "Unknown";
        }

        public void LogPageAccess(string controller, string action, string username = null)
        {
            var message = $"[PAGE_ACCESS] Endpoint: {GetEndpoint()} | Controller: {controller} | Action: {action} | " +
                         $"Username: {username ?? "Anonymous"} | IP: {GetClientIp()}";
            _logger.LogInformation(message);
        }

        public void LogRegisterAttempt(string username, string email)
        {
            var message = $"[REGISTER_ATTEMPT] Username: {username} | Email: {email} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogInformation(message);
        }

        public void LogRegisterSuccess(string username)
        {
            var message = $"[REGISTER_SUCCESS] Username: {username} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogInformation(message);
        }

        public void LogRegisterFailed(string username, string reason)
        {
            var message = $"[REGISTER_FAILED] Username: {username} | Reason: {reason} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogWarning(message);
        }

        public void LogLoginAttempt(string username)
        {
            var message = $"[LOGIN_ATTEMPT] Username: {username} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogInformation(message);
        }

        public void LogLoginSuccess(string username)
        {
            var message = $"[LOGIN_SUCCESS] Username: {username} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogInformation(message);
        }

        public void LogLoginFailed(string username, string reason)
        {
            var message = $"[LOGIN_FAILED] Username: {username} | Reason: {reason} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogWarning(message);
        }

        public void LogLogout(string username)
        {
            var message = $"[LOGOUT] Username: {username} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogInformation(message);
        }

        public void LogBookingAttempt(string username, int numberOfGuests, DateTime bookingDate)
        {
            var message = $"[BOOKING_ATTEMPT] Username: {username} | Guests: {numberOfGuests} | Date: {bookingDate:yyyy-MM-dd} | " +
                         $"IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogInformation(message);
        }

        public void LogBookingSuccess(string username, int bookingId)
        {
            var message = $"[BOOKING_SUCCESS] Username: {username} | BookingId: {bookingId} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogInformation(message);
        }

        public void LogBookingFailed(string username, string reason)
        {
            var message = $"[BOOKING_FAILED] Username: {username} | Reason: {reason} | IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogWarning(message);
        }

        public void LogUnauthorizedAccess(string controller, string action, string username = null)
        {
            var message = $"[UNAUTHORIZED_ACCESS] Controller: {controller} | Action: {action} | Username: {username ?? "Anonymous"} | " +
                         $"IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogWarning(message);
        }

        public void LogException(Exception ex, string additionalInfo = null)
        {
            var message = $"[EXCEPTION] Message: {ex.Message} | Type: {ex.GetType().Name} | " +
                         $"StackTrace: {ex.StackTrace} | Additional Info: {additionalInfo ?? "None"} | " +
                         $"IP: {GetClientIp()} | Endpoint: {GetEndpoint()}";
            _logger.LogError(message);
        }
    }
}
