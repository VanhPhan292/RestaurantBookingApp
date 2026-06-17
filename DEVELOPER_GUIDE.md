# 👨‍💻 Developer Guide - Hướng Dẫn Phát Triển

Tài liệu này hướng dẫn các developer cách làm việc với project.

## 📦 Cấu Trúc Cơ Bản

```
Controllers/        → Xử lý logic request/response
Models/            → Data classes (entities, view models)
Views/             → Razor views (.cshtml)
Services/          → Business logic (Logging, Auth, User service)
Data/              → Entity Framework DbContext
wwwroot/           → Static files (CSS, JS, images)
```

## 🔧 Các Lệnh CLI Hữu Ích

### Quản lý Database

```powershell
# Tạo migration mới
dotnet ef migrations add <MigrationName>

# Xoá migration mới nhất
dotnet ef migrations remove

# Apply migrations
dotnet ef database update

# Xoá toàn bộ database
dotnet ef database drop

# Kiểm tra trạng thái migrations
dotnet ef migrations list

# Rollback database
dotnet ef database update <PreviousMigrationName>
```

### Build & Run

```powershell
# Restore packages
dotnet restore

# Build project
dotnet build

# Clean build
dotnet clean

# Run project
dotnet run

# Run với port khác
dotnet run --urls "https://localhost:5002;http://localhost:5000"

# Publish release
dotnet publish -c Release -o ./publish
```

### Kiểm Tra & Linting

```powershell
# Format code
dotnet format

# Build & run tests (nếu có)
dotnet test
```

## 📝 Quy Ước Coding

### Naming Convention

- **Classes**: PascalCase (e.g., `UserController`, `BookingService`)
- **Methods**: PascalCase (e.g., `RegisterUser()`, `LogPageAccess()`)
- **Properties**: PascalCase (e.g., `FullName`, `IsActive`)
- **Local Variables**: camelCase (e.g., `userName`, `userList`)
- **Constants**: UPPER_SNAKE_CASE (e.g., `AUTH_COOKIE_NAME`)
- **Private Fields**: _camelCase (e.g., `_dbContext`, `_logger`)

### Code Style

- Luôn dùng `var` khi type rõ ràng
- Async methods kết thúc với `Async`
- Dùng `using` statement cho resources
- Nullable reference types: enable `#nullable enable`

### Logging

Mỗi action trong controller nên ghi log:

```csharp
[HttpPost]
public async Task<IActionResult> Login(LoginViewModel model)
{
    _loggingService.LogLoginAttempt(model.Username);
    
    // ... xử lý logic
    
    if (success)
    {
        _loggingService.LogLoginSuccess(username);
        return RedirectToAction("Index");
    }
    
    _loggingService.LogLoginFailed(username, "Invalid password");
    return View(model);
}
```

## 🗄️ Thêm Entity Mới

### Bước 1: Tạo Model

```csharp
// Models/Review.cs
using System.ComponentModel.DataAnnotations;

public class Review
{
    public int Id { get; set; }
    
    [Required]
    public int UserId { get; set; }
    
    [Required]
    public string Comment { get; set; }
    
    public int Rating { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    // Foreign key
    public User User { get; set; }
}
```

### Bước 2: Thêm DbSet vào DbContext

```csharp
// Data/ApplicationDbContext.cs
public DbSet<Review> Reviews { get; set; }
```

### Bước 3: Tạo Migration

```powershell
dotnet ef migrations add AddReview
dotnet ef database update
```

### Bước 4: Tạo Controller

```csharp
// Controllers/ReviewController.cs
using Microsoft.AspNetCore.Mvc;

public class ReviewController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILoggingService _loggingService;
    
    public ReviewController(ApplicationDbContext context, ILoggingService loggingService)
    {
        _context = context;
        _loggingService = loggingService;
    }
    
    public IActionResult Index()
    {
        var reviews = _context.Reviews.ToList();
        return View(reviews);
    }
}
```

### Bước 5: Tạo View

```html
<!-- Views/Review/Index.cshtml -->
@model List<Review>

<h1>Danh sách Review</h1>

@foreach (var review in Model)
{
    <div class="review-card">
        <p>@review.Comment</p>
        <p>Rating: @review.Rating/5</p>
    </div>
}
```

## 🔐 Authentication & Authorization

### Kiểm Tra User Đã Login

```csharp
public IActionResult MyData()
{
    var userIdStr = Request.Cookies["RestaurantAuthCookie"];
    
    if (string.IsNullOrEmpty(userIdStr))
    {
        // User chưa login
        return RedirectToAction("Login", "Account");
    }
    
    if (!int.TryParse(userIdStr, out int userId))
    {
        return Unauthorized();
    }
    
    // User đã login
    return View();
}
```

### Kiểm Tra Role

```csharp
public IActionResult AdminPanel()
{
    var userRole = Request.Cookies["UserRole"];
    
    if (userRole != "Admin")
    {
        _loggingService.LogUnauthorizedAccess("Admin", "Panel", null);
        return Forbid();
    }
    
    return View();
}
```

## 📊 Logging Best Practices

### Log Levels

- **LogInformation**: Sự kiện bình thường (login, page access, booking success)
- **LogWarning**: Có thể là vấn đề (login failed, unauthorized access)
- **LogError**: Lỗi nghiêm trọng (exceptions, database errors)

### Khi Nào Log

```csharp
// ✅ Log những điều này
_loggingService.LogPageAccess("Home", "Index", username);
_loggingService.LogLoginAttempt(username);
_loggingService.LogBookingSuccess(username, bookingId);
_loggingService.LogUnauthorizedAccess("Admin", "Index", username);
_loggingService.LogException(ex);

// ❌ Không log những điều này
// - Password (dù là raw hay hashed)
// - Credit card info
// - Sensitive personal data
// - Repetitive internal operations (mỗi loop iteration)
```

## 📁 Thêm CSS mới

1. Tạo file CSS trong `wwwroot/css/`
2. Reference trong `_Layout.cshtml`:

```html
<link rel="stylesheet" href="~/css/new-style.css">
```

## 🎨 Thêm JavaScript mới

1. Tạo file JS trong `wwwroot/js/`
2. Reference trong `_Layout.cshtml`:

```html
<script src="~/js/new-script.js"></script>
```

## 🐛 Debugging

### Visual Studio

```csharp
// Thêm breakpoint
Ctrl + K, Ctrl + B

// Step into
F11

// Step over
F10

// Continue
F5
```

### VS Code

```json
// .vscode/launch.json
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": ".NET Core Launch (web)",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build",
            "program": "${workspaceFolder}/bin/Debug/net8.0/RestaurantBookingApp.dll",
            "args": [],
            "cwd": "${workspaceFolder}",
            "stopAtEntry": false,
            "console": "internalConsole"
        }
    ]
}
```

## 📚 Tài Liệu Tham Khảo

- [ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Razor Syntax](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor)
- [ASP.NET Core Security](https://learn.microsoft.com/en-us/aspnet/core/security)

---

**Happy Coding! 🚀**
