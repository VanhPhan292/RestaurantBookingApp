using RestaurantBookingApp.Data;
using RestaurantBookingApp.Models;

namespace RestaurantBookingApp.Services
{
    public interface IUserService
    {
        Task<User> GetUserByIdAsync(int id);
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByEmailAsync(string email);
        Task<bool> RegisterUserAsync(RegisterViewModel model);
        Task<List<User>> GetAllUsersAsync();
    }

    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthenticationService _authService;

        public UserService(ApplicationDbContext context, IAuthenticationService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await Task.FromResult(_context.Users.FirstOrDefault(u => u.Username == username));
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await Task.FromResult(_context.Users.FirstOrDefault(u => u.Email == email));
        }

        public async Task<bool> RegisterUserAsync(RegisterViewModel model)
        {
            try
            {
                // Check if user already exists
                var existingUser = await GetUserByUsernameAsync(model.Username);
                if (existingUser != null)
                    return false;

                var existingEmail = await GetUserByEmailAsync(model.Email);
                if (existingEmail != null)
                    return false;

                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    PasswordHash = _authService.HashPassword(model.Password),
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    Role = "User",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await Task.FromResult(_context.Users.ToList());
        }
    }
}
