# Restaurant Booking Management Web Application

Ứng dụng web động giới thiệu nhà hàng và hệ thống đặt bàn online.

## 📋 Mục Lục

1. [Giới Thiệu](#giới-thiệu)
2. [Tech Stack](#tech-stack)
3. [Cấu Trúc Thư Mục](#cấu-trúc-thư-mục)
4. [Cài Đặt Môi Trường](#cài-đặt-môi-trường)
5. [Chạy Project Trên Local](#chạy-project-trên-local)
6. [Deploy Lên IIS](#deploy-lên-iis)
7. [Xem Log](#xem-log)
8. [Demo Các Tình Huống](#demo-các-tình-huống)
9. [Các Loại Log](#các-loại-log)

---

## 🎯 Giới Thiệu

Restaurant Booking Management là một ứng dụng web mục đích học tập để:

- ✅ Xây dựng web động với frontend, backend, và database
- ✅ Demo các chức năng: giới thiệu nhà hàng, thực đơn, đặt bàn
- ✅ Phân tích các loại log: access log, authentication log, booking log, exception log
- ✅ Phục vụ báo cáo về web application, web server, database, và logging

### 🎨 Chức Năng Chính

1. **Trang Chủ**: Giới thiệu nhà hàng, điều hướng đến thực đơn và đặt bàn
2. **Trang Thực Đơn**: Hiển thị danh sách món ăn từ database (tên, mô tả, giá, danh mục)
3. **Đăng Ký/Đăng Nhập**: Tạo tài khoản, xác thực với password hash an toàn
4. **Đặt Bàn**: Form đặt bàn (chỉ cho user đã đăng nhập) với các thông tin: họ tên, SĐT, ngày, giờ, số người, ghi chú
5. **Lịch Sử Đặt Bàn**: User xem booking của mình, Admin xem toàn bộ booking
6. **Trang Admin**: Quản lý danh sách booking và user (chỉ Admin truy cập được)
7. **Trang Demo Exception**: Endpoint để demo exception logging

---

## 🛠 Tech Stack

### Backend
- **Framework**: ASP.NET Core 8.0 MVC
- **Language**: C#
- **ORM**: Entity Framework Core 8.0
- **Database**: SQL Server Express LocalDB / SQL Server Express
- **Password Hashing**: BCrypt.Net

### Frontend
- **HTML5**: Markup chuẩn
- **CSS3**: Responsive design (không dùng Bootstrap)
- **JavaScript**: Vanilla JavaScript (không dùng React, Vue, Angular)

### Deployment
- **Web Server**: IIS (Internet Information Services) trên Windows
- **Logging**: ASP.NET Core ILogger (Console + File)

### Database
- **DBMS**: SQL Server Express LocalDB hoặc SQL Server Express
- **Entities**: User, MenuItem, Booking
- **ORM Pattern**: Code-First với Entity Framework Core

---

## 📁 Cấu Trúc Thư Mục

```
RestaurantBookingApp/
├── Controllers/
│   ├── HomeController.cs        # Trang chủ
│   ├── AccountController.cs     # Đăng ký, đăng nhập, đăng xuất
│   ├── MenuController.cs        # Thực đơn
│   ├── BookingController.cs     # Đặt bàn, lịch sử
│   ├── AdminController.cs       # Trang admin
│   └── ErrorController.cs       # Xử lý lỗi
├── Models/
│   ├── User.cs                  # Entity User
│   ├── MenuItem.cs              # Entity MenuItem
│   ├── Booking.cs               # Entity Booking
│   ├── LoginViewModel.cs        # ViewModel Login
│   ├── RegisterViewModel.cs     # ViewModel Register
│   └── BookingViewModel.cs      # ViewModel Booking
├── Data/
│   └── ApplicationDbContext.cs  # DbContext (EF Core)
├── Services/
│   ├── LoggingService.cs        # Dịch vụ logging
│   ├── AuthenticationService.cs # Dịch vụ xác thực
│   └── UserService.cs           # Dịch vụ user
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml       # Layout chung
│   ├── Home/
│   │   └── Index.cshtml         # Trang chủ
│   ├── Account/
│   │   ├── Login.cshtml         # Đăng nhập
│   │   └── Register.cshtml      # Đăng ký
│   ├── Menu/
│   │   └── Index.cshtml         # Thực đơn
│   ├── Booking/
│   │   ├── Create.cshtml        # Form đặt bàn
│   │   └── MyBookings.cshtml    # Lịch sử đặt bàn
│   ├── Admin/
│   │   ├── Index.cshtml         # Quản lý booking
│   │   └── Users.cshtml         # Quản lý user
│   └── Error/
│       └── Index.cshtml         # Trang lỗi
├── wwwroot/
│   ├── css/
│   │   └── style.css            # CSS chính
│   ├── js/
│   │   └── main.js              # JavaScript chính
│   └── images/                  # Thư mục ảnh
├── Migrations/                  # EF Core migrations
├── Logs/                        # Thư mục lưu log file
├── appsettings.json             # Cấu hình ứng dụng
├── Program.cs                   # Cấu hình startup
├── RestaurantBookingApp.csproj  # Project file
└── README.md                    # Tài liệu này
```

---

## 💻 Cài Đặt Môi Trường

### 1️⃣ Cài .NET 8 SDK

- Truy cập: https://dotnet.microsoft.com/download/dotnet/8.0
- Download **.NET 8.0 SDK** cho Windows
- Cài đặt bình thường

**Kiểm tra:**
```powershell
dotnet --version
```

### 2️⃣ Cài Visual Studio hoặc VS Code

**Visual Studio 2022 Community** (Recommended):
- Tải từ: https://visualstudio.microsoft.com/
- Chọn workload: **ASP.NET and web development**
- Chọn components: **.NET 8.0 Runtime**

**HOẶC VS Code**:
- Tải từ: https://code.visualstudio.com/
- Cài extensions: C#, ASP.NET Core Extension Pack

### 3️⃣ Cài SQL Server Express LocalDB

**Option A: SQL Server Express LocalDB** (Khuyến nghị cho development)
- Tải từ: https://www.microsoft.com/en-us/sql-server/sql-server-express
- Chọn: **Express with Advanced Services**
- Cài đặt mặc định

**Option B: SQL Server Express**
- Tải từ: https://www.microsoft.com/en-us/sql-server/sql-server-express
- Chọn: **Express** (không cần Advanced Services)

**Kiểm tra:**
```powershell
sqllocaldb info mssqllocaldb
```

---

## 🚀 Chạy Project Trên Local

### Step 1: Mở Terminal

```powershell
# Vào thư mục project
cd c:\Users\vanhphan\Downloads\Web\RestaurantBookingApp
```

### Step 2: Restore NuGet Packages

```powershell
dotnet restore
```

**Kết quả**: Tất cả NuGet packages sẽ được download.

### Step 3: Tạo Database và Apply Migrations

```powershell
dotnet ef database update
```

**Kết quả**:
- Database `RestaurantBookingDb` được tạo trên LocalDB
- Schema được tạo tự động từ DbContext
- Seed data được insert (1 admin user + 6 menu items)

**Nếu chưa cài EF Tools:**
```powershell
dotnet tool install --global dotnet-ef
```

### Step 4: Chạy Ứng Dụng

```powershell
dotnet run
```

**Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

### Step 5: Truy Cập Web Local

Mở browser và vào:
- **HTTPS**: https://localhost:5001
- **HTTP**: http://localhost:5000

---

## 🌐 Deploy Lên IIS

### Step 1: Bật IIS Trên Windows

**Trên Windows 11/10:**

1. Mở **Control Panel** → **Programs** → **Programs and Features**
2. Click **Turn Windows features on or off**
3. Tìm **Internet Information Services (IIS)**
4. Tick các checkbox:
   - ☑️ Internet Information Services
   - ☑️ IIS Management Console
   - ☑️ World Wide Web Services
5. Expand **World Wide Web Services** → **Application Development Features** → chọn ☑️ ASP.NET Core Hosting

6. Click **OK** và chờ cài đặt

**Kiểm tra:**
```powershell
# Trên PowerShell Admin
Get-WindowsFeature Web-Server
```

### Step 2: Cài ASP.NET Core Hosting Bundle

- Tải từ: https://dotnet.microsoft.com/download/dotnet/8.0
- Download: **.NET 8.0 Hosting Bundle** (.exe)
- Cài đặt bình thường
- **Khởi động lại IIS:**
```powershell
iisreset
```

### Step 3: Publish Project

**Chạy lệnh publish:**
```powershell
cd c:\Users\vanhphan\Downloads\Web\RestaurantBookingApp
dotnet publish -c Release -o "c:\publish\RestaurantBookingApp"
```

**Kết quả**: Project được publish vào `c:\publish\RestaurantBookingApp`

### Step 4: Tạo Site trên IIS

1. Mở **IIS Manager** (Win + R → `inetmgr`)
2. Expand **Servers** → **YourComputerName** → **Sites**
3. Right-click **Sites** → **Add Website**

**Cấu hình:**
- **Site name**: RestaurantBookingApp
- **Physical path**: `c:\publish\RestaurantBookingApp`
- **Binding**: 
  - Type: http
  - IP: All Unassigned
  - Port: 80
  - Host name: localhost

4. Click **OK**

### Step 5: Cấu Hình Application Pool

1. Expand **Application Pools**
2. Right-click pool tương ứng → **Basic Settings**
3. **.NET CLR Version**: No Managed Code (vì dùng .NET Core)
4. Managed Pipeline Mode: Integrated
5. Click **OK**

### Step 6: Khởi Động Site

1. Click vào site trong IIS
2. Click **Start** (button trên bên phải)

### Step 7: Truy Cập Website

Mở browser:
- **Local**: http://localhost
- **Từ máy khác**: http://ip_của_máy_server

---

## 📊 Xem Log

### 🖥️ Application Log (Console)

Khi chạy `dotnet run`:
```powershell
info: RestaurantBookingApp.Services.LoggingService[0]
      [PAGE_ACCESS] Endpoint: GET / | Controller: Home | Action: Index | Username: Anonymous | IP: ::1

info: RestaurantBookingApp.Services.LoggingService[0]
      [LOGIN_ATTEMPT] Username: admin | IP: ::1 | Endpoint: POST /Account/Login

info: RestaurantBookingApp.Services.LoggingService[0]
      [LOGIN_SUCCESS] Username: admin | IP: ::1 | Endpoint: POST /Account/Login
```

### 📁 File Log (Nếu Cấu Hình)

Mặc định, log được ghi vào console. Để ghi file, cấu hình trong `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    },
    "File": {
      "IncludeScopes": true,
      "LogLevel": {
        "Default": "Information"
      }
    }
  }
}
```

### 🌐 IIS Access Log

Trên server IIS:

**Windows 11/10:**
```
C:\inetpub\logs\LogFiles\W3SVC1\u_ex<ngày tháng năm>.log
```

**Ví dụ:**
```
#Date: 2024-06-02 10:15:30
#Fields: date time s-ip cs-method cs-uri-stem cs-uri-query s-port cs-username c-ip cs(User-Agent) cs(Referer) sc-status sc-substatus sc-win32-status time-taken
2024-06-02 10:15:30 ::1 GET /Menu - 80 - ::1 Mozilla/5.0 - 200 0 0 125
2024-06-02 10:15:45 ::1 POST /Account/Login - 80 - ::1 Mozilla/5.0 - 302 0 0 85
```

### 🔍 Database Log

Nếu bạn muốn log các operation database, sử dụng SQL Server Profiler hoặc dùng công cụ EF Core logging.

---

## 🎬 Demo Các Tình Huống

### 1️⃣ Demo: User Truy Cập Trang Chủ

**Bước:**
1. Mở `https://localhost:5001`
2. Quan sát console log

**Log sinh ra:**
```
[PAGE_ACCESS] Endpoint: GET / | Controller: Home | Action: Index | Username: Anonymous | IP: ::1
```

### 2️⃣ Demo: User Đăng Ký Tài Khoản

**Bước:**
1. Click **Đăng Ký**
2. Điền form:
   - Username: `testuser`
   - Email: `test@example.com`
   - Password: `Test123456`
   - Xác nhận: `Test123456`
   - Họ tên: `Nguyễn Văn Test`
   - SĐT: `0123456789`
3. Click **Đăng Ký**

**Log sinh ra:**
```
[REGISTER_ATTEMPT] Username: testuser | Email: test@example.com | IP: ::1 | Endpoint: POST /Account/Register

[REGISTER_SUCCESS] Username: testuser | IP: ::1 | Endpoint: POST /Account/Register
```

### 3️⃣ Demo: User Đăng Nhập Thành Công

**Bước:**
1. Click **Đăng nhập**
2. Điền form:
   - Username: `admin`
   - Password: `admin123`
3. Click **Đăng nhập**

**Log sinh ra:**
```
[LOGIN_ATTEMPT] Username: admin | IP: ::1 | Endpoint: POST /Account/Login

[LOGIN_SUCCESS] Username: admin | IP: ::1 | Endpoint: POST /Account/Login
```

### 4️⃣ Demo: User Đăng Nhập Thất Bại

**Bước:**
1. Click **Đăng nhập**
2. Điền sai:
   - Username: `admin`
   - Password: `wrongpassword`
3. Click **Đăng nhập**

**Log sinh ra:**
```
[LOGIN_ATTEMPT] Username: admin | IP: ::1 | Endpoint: POST /Account/Login

[LOGIN_FAILED] Username: admin | Reason: Invalid password | IP: ::1 | Endpoint: POST /Account/Login
```

### 5️⃣ Demo: User Đặt Bàn Thành Công

**Bước:**
1. Đăng nhập thành công
2. Click **Đặt bàn**
3. Điền form:
   - Họ tên: `Nguyễn Văn A`
   - SĐT: `0987654321`
   - Ngày đặt: `2024-06-05`
   - Giờ: `19:00`
   - Số người: `4`
   - Ghi chú: `Lễ sinh nhật`
4. Click **Đặt bàn**

**Log sinh ra:**
```
[BOOKING_ATTEMPT] Username: admin | Guests: 4 | Date: 2024-06-05 | IP: ::1 | Endpoint: POST /Booking/Create

[BOOKING_SUCCESS] Username: admin | BookingId: 1 | IP: ::1 | Endpoint: POST /Booking/Create
```

### 6️⃣ Demo: User Không Có Quyền Vào Admin

**Bước:**
1. Đăng nhập với user thường (nếu cần, tạo tài khoản mới)
2. Cố tình vào `/Admin`

**Log sinh ra:**
```
[UNAUTHORIZED_ACCESS] Controller: Admin | Action: Index | Username: user1 | IP: ::1 | Endpoint: GET /Admin
```

### 7️⃣ Demo: Exception Logging

**Bước:**
1. Vào URL: `https://localhost:5001/Error/DemoException`
2. Ứng dụng sẽ cố tình tạo exception

**Log sinh ra:**
```
[EXCEPTION] Message: Đây là một lỗi demo được tạo cố ý để thử nghiệm logging hệ thống | 
Type: InvalidOperationException | 
StackTrace: at RestaurantBookingApp.Controllers.ErrorController.DemoException() in ... | 
Additional Info: Demo exception endpoint triggered | IP: ::1 | Endpoint: GET /Error/DemoException
```

---

## 📝 Các Loại Log

### 1. **PAGE_ACCESS** - Truy Cập Trang
Được ghi mỗi khi user vào một trang.
```
[PAGE_ACCESS] Endpoint: GET /Menu | Controller: Menu | Action: Index | Username: admin | IP: ::1
```
**Mục đích**: Theo dõi hành vi user, phân tích trang nào được truy cập nhiều.

### 2. **REGISTER_ATTEMPT** - Cố Gắng Đăng Ký
Được ghi khi user submit form đăng ký.
```
[REGISTER_ATTEMPT] Username: newuser | Email: new@example.com | IP: ::1 | Endpoint: POST /Account/Register
```
**Mục đích**: Phát hiện cố gắng đăng ký đột ngột, attack.

### 3. **REGISTER_SUCCESS** - Đăng Ký Thành Công
Được ghi khi user đăng ký thành công.
```
[REGISTER_SUCCESS] Username: newuser | IP: ::1 | Endpoint: POST /Account/Register
```
**Mục đích**: Theo dõi người dùng mới.

### 4. **REGISTER_FAILED** - Đăng Ký Thất Bại
Được ghi khi đăng ký fail (username trùng, email trùng, validation fail).
```
[REGISTER_FAILED] Username: newuser | Reason: Username already exists | IP: ::1 | Endpoint: POST /Account/Register
```
**Mục đích**: Debug lỗi đăng ký, phát hiện hành vi lạ.

### 5. **LOGIN_ATTEMPT** - Cố Gắng Đăng Nhập
Được ghi khi user submit form đăng nhập.
```
[LOGIN_ATTEMPT] Username: admin | IP: ::1 | Endpoint: POST /Account/Login
```
**Mục đích**: Phát hiện brute-force attack, track login attempts.

### 6. **LOGIN_SUCCESS** - Đăng Nhập Thành Công
Được ghi khi user đăng nhập thành công.
```
[LOGIN_SUCCESS] Username: admin | IP: ::1 | Endpoint: POST /Account/Login
```
**Mục đích**: Audit trail, theo dõi ai đã truy cập hệ thống khi nào.

### 7. **LOGIN_FAILED** - Đăng Nhập Thất Bại
Được ghi khi password sai, user không tồn tại, hoặc account bị disable.
```
[LOGIN_FAILED] Username: admin | Reason: Invalid password | IP: ::1 | Endpoint: POST /Account/Login
```
**Mục đích**: Phát hiện brute-force attack, lỗi xác thực.

### 8. **LOGOUT** - Đăng Xuất
Được ghi khi user click đăng xuất.
```
[LOGOUT] Username: admin | IP: ::1 | Endpoint: POST /Account/Logout
```
**Mục đích**: Audit trail, theo dõi session.

### 9. **BOOKING_ATTEMPT** - Cố Gắng Đặt Bàn
Được ghi khi user submit form đặt bàn.
```
[BOOKING_ATTEMPT] Username: admin | Guests: 4 | Date: 2024-06-05 | IP: ::1 | Endpoint: POST /Booking/Create
```
**Mục đích**: Theo dõi demand, phát hiện anomalies.

### 10. **BOOKING_SUCCESS** - Đặt Bàn Thành Công
Được ghi khi booking được lưu vào database thành công.
```
[BOOKING_SUCCESS] Username: admin | BookingId: 1 | IP: ::1 | Endpoint: POST /Booking/Create
```
**Mục đích**: Audit trail, theo dõi revenue.

### 11. **BOOKING_FAILED** - Đặt Bàn Thất Bại
Được ghi khi booking fail (validation fail, exception, etc).
```
[BOOKING_FAILED] Username: admin | Reason: Booking date is in the past | IP: ::1 | Endpoint: POST /Booking/Create
```
**Mục đích**: Debug lỗi, phát hiện vấn đề hệ thống.

### 12. **UNAUTHORIZED_ACCESS** - Truy Cập Không Được Phép
Được ghi khi user cố vào trang admin mà không có quyền, hoặc cố vào feature cần login khi chưa login.
```
[UNAUTHORIZED_ACCESS] Controller: Admin | Action: Index | Username: user1 | IP: ::1 | Endpoint: GET /Admin
```
**Mục đích**: Phát hiện hành vi lạ, security issue.

### 13. **EXCEPTION** - Exception
Được ghi khi ứng dụng phát sinh lỗi (chia 0, null reference, database error, etc).
```
[EXCEPTION] Message: Division by zero | Type: DivideByZeroException | StackTrace: ... | Additional Info: Demo exception endpoint triggered | IP: ::1 | Endpoint: GET /Error/DemoException
```
**Mục đích**: Debug ứng dụng, phát hiện bug, monitor uptime.

---

## 🗄️ Xem Database

### Dùng SQL Server Management Studio (SSMS)

1. Tải SSMS từ: https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms
2. Cài đặt
3. Mở SSMS
4. **Connect to Server**:
   - Server name: `(localdb)\mssqllocaldb`
   - Authentication: **Windows Authentication**
   - Click **Connect**

5. Expand **Databases** → **RestaurantBookingDb**
6. Expand **Tables** xem các bảng:
   - `dbo.Users` - Danh sách user
   - `dbo.MenuItems` - Danh sách món ăn
   - `dbo.Bookings` - Danh sách booking

### Dùng Command Line

```powershell
sqlcmd -S (localdb)\mssqllocaldb

> USE RestaurantBookingDb
> SELECT * FROM Users;
> SELECT * FROM MenuItems;
> SELECT * FROM Bookings;
> GO
```

---

## 🧪 Troubleshooting

### ❌ Lỗi: "dotnet: The term 'dotnet' is not recognized"
**Giải pháp**: Chưa cài .NET SDK hoặc chưa reboot sau khi cài. Cài lại hoặc reboot Windows.

### ❌ Lỗi: "Cannot connect to LocalDB"
**Giải pháp**: 
```powershell
# Khởi động lại LocalDB
sqllocaldb stop mssqllocaldb
sqllocaldb start mssqllocaldb
```

### ❌ Lỗi: "Migration failed"
**Giải pháp**: 
```powershell
# Reset database
dotnet ef database drop
dotnet ef database update
```

### ❌ Lỗi: Port 5001 đã bị dùng
**Giải pháp**: 
```powershell
# Dùng port khác
dotnet run --urls "https://localhost:5002;http://localhost:5000"
```

### ❌ Lỗi: IIS không load trang
**Giải pháp**:
1. Check physical path đúng
2. Check Application Pool có `No Managed Code`
3. Chạy `iisreset`
4. Check permissions của folder publish

---

## 📚 Tài Liệu Tham Khảo

- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [IIS Configuration](https://learn.microsoft.com/en-us/iis/configuration/)
- [SQL Server Express](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-express)

---

## 📞 Support

Nếu bạn gặp vấn đề:

1. Kiểm tra lại các step hướng dẫn
2. Xem console log để tìm lỗi cụ thể
3. Check IIS logs tại `C:\inetpub\logs\LogFiles`
4. Tìm kiếm lỗi trên Google hoặc Stack Overflow

---

## ✅ Checklist

- [x] Project build được
- [x] Không có lỗi compile
- [x] CSS/JS hoạt động đúng
- [x] Form login/register/booking hoạt động
- [x] Database migration chạy được
- [x] Seed data hoạt động
- [x] Log được ghi ra console
- [x] README đầy đủ và chi tiết

---

**© 2024 Restaurant Booking Management - Demo Application for Learning ASP.NET Core, Entity Framework, and IIS Deployment**
