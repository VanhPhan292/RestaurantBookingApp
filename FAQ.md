# ❓ Frequently Asked Questions (FAQ)

Các câu hỏi thường gặp và câu trả lời.

## 💻 Cài Đặt & Chạy

### Q1: Tôi chạy `dotnet run` nhưng không thể mở localhost
**A:**
- Kiểm tra URL: https://localhost:5001 (có **s**)
- Kiểm tra port 5001 có bị dùng: `netstat -ano | findstr 5001`
- Thử dùng port khác: `dotnet run --urls "http://localhost:5002"`
- Check firewall

### Q2: Entity Framework không nhận diện entities
**A:**
- DbSet phải được define trong DbContext
- Kiểm tra DbContext có inherit từ `DbContext`
- Kiểm tra using statements
- Run: `dotnet ef migrations add InitialCreate`

### Q3: Database không được tạo
**A:**
- SQL Server LocalDB chạy chưa?
  ```powershell
  sqllocaldb start mssqllocaldb
  ```
- Connection string đúng?
  ```
  Data Source=(localdb)\mssqllocaldb;Initial Catalog=RestaurantBookingDb;Integrated Security=true;
  ```
- Run migration:
  ```powershell
  dotnet ef database update
  ```

### Q4: CSS/JS không load
**A:**
- Check folder structure: `wwwroot/css/` và `wwwroot/js/`
- Check reference trong _Layout.cshtml:
  ```html
  <link rel="stylesheet" href="~/css/style.css">
  <script src="~/js/main.js"></script>
  ```
- Kiểm tra wwwroot folder có được serve không
- Restart ứng dụng

### Q5: Tôi muốn thay đổi port
**A:**
**Option 1 - Command line:**
```powershell
dotnet run --urls "http://localhost:8080;https://localhost:8443"
```

**Option 2 - launchSettings.json:**
```json
{
  "iisSettings": {
    "windowsAuthentication": false,
    "anonymousAuthentication": true,
    "iisExpress": {
      "applicationUrl": "http://localhost:5000",
      "sslPort": 5001
    }
  }
}
```

---

## 🗄️ Database & Entity Framework

### Q6: Làm sao thêm column vào table?
**A:**
1. Thêm property vào entity:
```csharp
public class User
{
    // ... existing properties
    public string Address { get; set; }
}
```

2. Tạo migration:
```powershell
dotnet ef migrations add AddAddressToUser
```

3. Apply migration:
```powershell
dotnet ef database update
```

### Q7: Làm sao xoá entity?
**A:**
1. Remove DbSet từ DbContext
2. Xoá file entity
3. Tạo migration:
```powershell
dotnet ef migrations add RemoveUserReviews
```

4. Check migration file có drop table
5. Apply:
```powershell
dotnet ef database update
```

### Q8: Làm sao reset database?
**A:**
```powershell
# Xoá toàn bộ database
dotnet ef database drop

# Tạo lại từ migrations
dotnet ef database update

# Hoặc
dotnet ef database drop --force
dotnet ef database update
```

### Q9: Seed data không được insert
**A:**
- Kiểm tra method `SeedData()` trong DbContext
- Kiểm tra `.HasData()` trong `OnModelCreating()`
- Xoá database và run update lại:
```powershell
dotnet ef database drop
dotnet ef database update
```

### Q10: Làm sao query database?
**A:**
```csharp
// LINQ
var users = _context.Users.Where(u => u.IsActive).ToList();
var bookings = _context.Bookings.Include(b => b.User).ToList();

// SQL Raw
var users = _context.Users.FromSqlRaw(
    "SELECT * FROM Users WHERE IsActive = 1"
).ToList();
```

---

## 👤 Authentication & Authorization

### Q11: Làm sao check user đã login?
**A:**
```csharp
var userIdStr = Request.Cookies["RestaurantAuthCookie"];
if (string.IsNullOrEmpty(userIdStr))
{
    // Chưa login
    return RedirectToAction("Login", "Account");
}
```

### Q12: Làm sao check user role?
**A:**
```csharp
var userRole = Request.Cookies["UserRole"];
if (userRole != "Admin")
{
    return Forbid("Không có quyền");
}
```

### Q13: Làm sao tạo admin user?
**A:**
Seed data admin trong DbContext:
```csharp
modelBuilder.Entity<User>().HasData(
    new User
    {
        Id = 1,
        Username = "admin",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
        Role = "Admin"
    }
);
```

### Q14: Password bị quên
**A:**
Cách 1 - Tạo user mới:
```csharp
// Trong một controller method hoặc tool
var user = new User
{
    Username = "newadmin",
    PasswordHash = BCrypt.Net.BCrypt.HashPassword("newpassword")
};
_context.Users.Add(user);
_context.SaveChanges();
```

Cách 2 - Update password:
```sql
USE RestaurantBookingDb;
UPDATE Users SET PasswordHash = '$2a$11$...' WHERE Username = 'admin';
```

### Q15: Logout không hoạt động
**A:**
Check cookies được xoá:
```csharp
Response.Cookies.Delete("RestaurantAuthCookie");
Response.Cookies.Delete("Username");
Response.Cookies.Delete("UserRole");
```

---

## 📊 Logging

### Q16: Làm sao xem logs?
**A:**
Logs in ra console khi chạy `dotnet run`. Để lưu file, xem [LOGGING_GUIDE.md](LOGGING_GUIDE.md)

### Q17: Logs quá nhiều/quá ít
**A:**
Cấu hình trong appsettings.json:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

Level: `Trace < Debug < Information < Warning < Error < Critical`

### Q18: Tôi muốn ghi custom log
**A:**
Inject ILoggingService:
```csharp
public class MyController : Controller
{
    private readonly ILoggingService _loggingService;
    
    public MyController(ILoggingService loggingService)
    {
        _loggingService = loggingService;
    }
    
    public IActionResult MyAction()
    {
        _loggingService.LogPageAccess("My", "MyAction");
        return View();
    }
}
```

---

## 🚀 Deployment

### Q19: Deploy lên IIS bước nào?
**A:**
1. Cài IIS + ASP.NET Core Hosting Bundle
2. Publish project: `dotnet publish -c Release`
3. Tạo site trong IIS
4. Start site
5. Test localhost

Xem chi tiết: [DEPLOYMENT_CHECKLIST.md](DEPLOYMENT_CHECKLIST.md)

### Q20: IIS không load trang
**A:**
- Check Application Pool setting
- Check physical path
- Check permissions
- Run `iisreset`
- Check Event Viewer logs

### Q21: Database connection fail trong IIS
**A:**
- Check connection string
- Check database tồn tại
- Check SQL Server running
- Check firewall
- Check Application Pool identity permissions

### Q22: HTTPS không hoạt động
**A:**
1. Get SSL certificate
2. Bind certificate trong IIS
3. Add HTTPS binding (port 443)
4. Update appsettings.json
5. Test https://localhost

---

## 🐛 Debugging & Troubleshooting

### Q23: Ứng dụng bị crash
**A:**
1. Check console output cho error message
2. Check Event Viewer: Windows Logs → Application
3. Check application logs
4. Try `dotnet run` để see real-time errors

### Q24: Page load slow
**A:**
1. Check network tab trong browser DevTools
2. Check database query chậm
3. Check file size lớn
4. Check CPU/Memory usage

### Q25: Tôi gặp lỗi "Type mismatch"
**A:**
- Check binding trong @model
- Check form input names
- Check ViewModel properties
- Check datatype trong input (type="number" vs text)

### Q26: Form submit không hoạt động
**A:**
- Check [ValidateAntiForgeryToken]
- Check form method (POST vs GET)
- Check input names match model properties
- Check ModelState.IsValid
- Check validation messages

### Q27: Tôi muốn debug code
**A:**
**Visual Studio:**
- Set breakpoint: Ctrl+K, Ctrl+B
- F5 to start debugging
- F10 step over, F11 step into

**VS Code:**
- Install "C#" extension
- Create .vscode/launch.json
- F5 to debug

### Q28: Tôi thấy "Object reference not set"
**A:**
- Gần như chắc chắn bạn dùng một object null
- Check null trước khi dùng:
```csharp
if (user != null)
{
    var name = user.FullName;
}

// Hoặc
var name = user?.FullName ?? "N/A";
```

---

## 🎨 UI/UX

### Q29: Tôi muốn thay đổi giao diện
**A:**
Edit file CSS trong `wwwroot/css/style.css`

Hoặc thêm CSS mới:
1. Tạo file `wwwroot/css/custom.css`
2. Reference trong `_Layout.cshtml`

### Q30: Form validation không hiển thị
**A:**
Check trong view:
```html
@Html.ValidationSummary(true)
@Html.ValidationMessage("PropertyName")
```

Check trong model:
```csharp
[Required(ErrorMessage = "Thông báo lỗi")]
public string Property { get; set; }
```

---

## 📚 Học Tập & Tham Khảo

### Q31: Tôi muốn học thêm về ASP.NET Core
**A:**
- Microsoft Docs: https://learn.microsoft.com/en-us/aspnet/core/
- Udemy courses
- YouTube tutorials
- Books: "Pro ASP.NET Core"

### Q32: Tôi muốn học thêm về Entity Framework
**A:**
- Microsoft Docs: https://learn.microsoft.com/en-us/ef/core/
- Entity Framework tutorial sites
- LinqPad tool (test LINQ queries)

### Q33: Tôi muốn học thêm về IIS
**A:**
- Microsoft Docs: https://learn.microsoft.com/en-us/iis/
- IIS tutorials
- Windows Server documentation

### Q34: Tôi muốn học thêm về SQL Server
**A:**
- Microsoft SQL Server documentation
- SQL tutorial sites
- DBA blogs
- Practice SQL queries

---

## 🆘 Không Tìm Thấy Câu Trả Lời?

Các bước để tìm giải pháp:

1. **Google search** - Copy error message vào Google
2. **Stack Overflow** - Tìm kiếm tương tự
3. **Microsoft Docs** - Tìm từ official documentation
4. **GitHub Issues** - Tìm trong issues của open-source projects
5. **Community forums** - ASP.NET forums, Reddit r/csharp
6. **Chat GPT/Copilot** - Ask AI for help

---

## 📞 Liên Hệ & Support

Nếu bạn gặp vấn đề không thể giải quyết:

1. Tạo GitHub issue (nếu public repo)
2. Tìm kiếm online trước
3. Provide error message
4. Provide steps to reproduce
5. Provide environment info (Windows version, .NET version, etc.)

---

**Happy Learning! 🚀**
