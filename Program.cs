using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using RestaurantBookingApp.Data;
using RestaurantBookingApp.Models;
using RestaurantBookingApp.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var logPath = Path.Combine(builder.Environment.ContentRootPath, "Logs", "restaurantbookingapp-.log");
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", Serilog.Events.LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            logPath,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14,
            shared: true,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}");
});

// Add services to the container
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add custom services
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ILoggingService, LoggingService>();
builder.Services.AddScoped<IUserService, UserService>();

// Add session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Index");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Create database and apply migrations
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
        RepairMissingCoreTables(context);
        SeedDemoData(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "error",
    pattern: "{controller=Error}/{action=Index}");

try
{
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

static void RepairMissingCoreTables(ApplicationDbContext context)
{
    if (!TableExists(context, "Users") || !TableExists(context, "MenuItems") || !TableExists(context, "Bookings"))
    {
        CreateMissingCoreTables(context);
    }
}

static bool TableExists(ApplicationDbContext context, string tableName)
{
    var connection = context.Database.GetDbConnection();
    var shouldClose = connection.State == System.Data.ConnectionState.Closed;

    if (shouldClose)
    {
        connection.Open();
    }

    try
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT CASE WHEN OBJECT_ID(@tableName, N'U') IS NULL THEN 0 ELSE 1 END";

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@tableName";
        parameter.Value = tableName;
        command.Parameters.Add(parameter);

        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }
    finally
    {
        if (shouldClose)
        {
            connection.Close();
        }
    }
}

static void CreateMissingCoreTables(ApplicationDbContext context)
{
    context.Database.ExecuteSqlRaw("""
        IF OBJECT_ID(N'[Users]', N'U') IS NULL
        CREATE TABLE [Users] (
            [Id] int NOT NULL IDENTITY,
            [Username] nvarchar(100) NOT NULL,
            [Email] nvarchar(255) NOT NULL,
            [PasswordHash] nvarchar(255) NOT NULL,
            [FullName] nvarchar(100) NULL,
            [PhoneNumber] nvarchar(20) NULL,
            [Role] nvarchar(50) NULL,
            [CreatedAt] datetime2 NOT NULL,
            [UpdatedAt] datetime2 NULL,
            [IsActive] bit NOT NULL,
            CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
        );
        """);

    context.Database.ExecuteSqlRaw("""
        IF OBJECT_ID(N'[MenuItems]', N'U') IS NULL
        CREATE TABLE [MenuItems] (
            [Id] int NOT NULL IDENTITY,
            [Name] nvarchar(100) NOT NULL,
            [Description] nvarchar(255) NULL,
            [Price] decimal(18,2) NOT NULL,
            [Category] nvarchar(50) NULL,
            [CreatedAt] datetime2 NOT NULL,
            [IsAvailable] bit NOT NULL,
            CONSTRAINT [PK_MenuItems] PRIMARY KEY ([Id])
        );
        """);

    context.Database.ExecuteSqlRaw("""
        IF OBJECT_ID(N'[Bookings]', N'U') IS NULL
        CREATE TABLE [Bookings] (
            [Id] int NOT NULL IDENTITY,
            [UserId] int NOT NULL,
            [FullName] nvarchar(100) NOT NULL,
            [PhoneNumber] nvarchar(20) NOT NULL,
            [BookingDate] datetime2 NOT NULL,
            [BookingTime] nvarchar(10) NOT NULL,
            [NumberOfGuests] int NOT NULL,
            [Notes] nvarchar(500) NULL,
            [Status] nvarchar(50) NULL,
            [CreatedAt] datetime2 NOT NULL,
            [UpdatedAt] datetime2 NULL,
            CONSTRAINT [PK_Bookings] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_Bookings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
        );
        """);

    context.Database.ExecuteSqlRaw("""
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Bookings_UserId' AND object_id = OBJECT_ID(N'[Bookings]'))
        CREATE INDEX [IX_Bookings_UserId] ON [Bookings] ([UserId]);
        """);
}

static void SeedDemoData(ApplicationDbContext context)
{
    var admin = context.Users.FirstOrDefault(u => u.Username == "admin");
    if (admin == null)
    {
        context.Users.Add(new User
        {
            Username = "admin",
            Email = "admin@restaurant.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            FullName = "Quan tri vien",
            PhoneNumber = "0123456789",
            Role = "Admin",
            CreatedAt = DateTime.Now,
            IsActive = true
        });
    }
    else
    {
        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
        admin.Role = "Admin";
        admin.IsActive = true;
    }

    var user = context.Users.FirstOrDefault(u => u.Username == "user1");
    if (user == null)
    {
        context.Users.Add(new User
        {
            Username = "user1",
            Email = "user1@restaurant.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"),
            FullName = "Nguyen Van A",
            PhoneNumber = "0987654321",
            Role = "User",
            CreatedAt = DateTime.Now,
            IsActive = true
        });
    }
    else
    {
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123");
        user.Role = "User";
        user.IsActive = true;
    }

    if (!context.MenuItems.Any())
    {
        context.MenuItems.AddRange(
            new MenuItem { Name = "Pho Bo", Description = "Pho bo truyen thong", Price = 50000, Category = "Mon chinh", CreatedAt = DateTime.Now, IsAvailable = true },
            new MenuItem { Name = "Com Tam", Description = "Com tam suon nuong", Price = 55000, Category = "Mon chinh", CreatedAt = DateTime.Now, IsAvailable = true },
            new MenuItem { Name = "Banh Mi", Description = "Banh mi pate thit heo", Price = 25000, Category = "An vat", CreatedAt = DateTime.Now, IsAvailable = true },
            new MenuItem { Name = "Nuoc Chanh", Description = "Nuoc chanh tuoi mat", Price = 15000, Category = "Do uong", CreatedAt = DateTime.Now, IsAvailable = true },
            new MenuItem { Name = "Goi Cuon", Description = "Goi cuon tom thit", Price = 30000, Category = "Khai vi", CreatedAt = DateTime.Now, IsAvailable = true },
            new MenuItem { Name = "Bun Cha", Description = "Bun cha thit nuong", Price = 40000, Category = "Mon chinh", CreatedAt = DateTime.Now, IsAvailable = true }
        );
    }

    context.SaveChanges();
}
