using Microsoft.EntityFrameworkCore;
using RestaurantBookingApp.Models;

namespace RestaurantBookingApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Admin user - password: admin123 (hashed using BCrypt)
            var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
            var userPasswordHash = BCrypt.Net.BCrypt.HashPassword("user123");

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@restaurant.com",
                    PasswordHash = adminPasswordHash,
                    FullName = "Quản trị viên",
                    PhoneNumber = "0123456789",
                    Role = "Admin",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new User
                {
                    Id = 2,
                    Username = "user1",
                    Email = "user1@restaurant.com",
                    PasswordHash = userPasswordHash,
                    FullName = "Nguyễn Văn A",
                    PhoneNumber = "0987654321",
                    Role = "User",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            // Seed menu items
            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem
                {
                    Id = 1,
                    Name = "Phở Bò",
                    Description = "Phở bò truyền thống với nước dùng thơm ngon",
                    Price = 50000,
                    Category = "Món chính",
                    CreatedAt = DateTime.Now,
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 2,
                    Name = "Cơm Tấm",
                    Description = "Cơm tấm sườn nướng chiên giòn",
                    Price = 55000,
                    Category = "Món chính",
                    CreatedAt = DateTime.Now,
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 3,
                    Name = "Bánh Mì",
                    Description = "Bánh mì pâté thịt heo truyền thống",
                    Price = 25000,
                    Category = "Ăn vặt",
                    CreatedAt = DateTime.Now,
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 4,
                    Name = "Nước Chanh",
                    Description = "Nước chanh tươi mát",
                    Price = 15000,
                    Category = "Đồ uống",
                    CreatedAt = DateTime.Now,
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 5,
                    Name = "Gỏi Cuốn",
                    Description = "Gỏi cuốn tôm thịt",
                    Price = 30000,
                    Category = "Khai vị",
                    CreatedAt = DateTime.Now,
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 6,
                    Name = "Bún Chả",
                    Description = "Bún chả thơm ngon với thịt nướng",
                    Price = 40000,
                    Category = "Món chính",
                    CreatedAt = DateTime.Now,
                    IsAvailable = true
                }
            );
        }
    }
}
