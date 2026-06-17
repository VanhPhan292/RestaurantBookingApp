# 🚀 Hướng Dẫn Bắt Đầu Nhanh

Chạy ứng dụng trong 5 phút!

## ⚡ Điều Kiện Tiên Quyết

- ✅ .NET 8 SDK cài đặt
- ✅ SQL Server LocalDB cài đặt
- ✅ Git (tùy chọn)

## 📦 Bước 1: Download Project

```powershell
# Vào thư mục project
cd c:\Users\vanhphan\Downloads\Web\RestaurantBookingApp
```

## 🔧 Bước 2: Restore & Migrate

```powershell
# Restore packages
dotnet restore

# Tạo database & seed data
dotnet ef database update
```

## ▶️ Bước 3: Chạy Project

```powershell
dotnet run
```

## 🌐 Bước 4: Mở Browser

```
https://localhost:5001
```

## 👤 Tài Khoản Demo

| Type | Username | Password |
|------|----------|----------|
| Admin | admin | admin123 |
| User | user1 | user123 |

## 🧪 Thử Chức Năng

1. **Đăng nhập**: Admin / admin123
2. **Xem thực đơn**: Menu → Xem danh sách món
3. **Đặt bàn**: Booking → Create
4. **Xem booking**: My Bookings
5. **Trang admin**: Admin → Xem tất cả booking (chỉ admin)
6. **Demo lỗi**: Vào `/Error/DemoException` để thử logging exception

## 📊 Xem Log

Log sẽ in ra console khi chạy ứng dụng. Ví dụ:

```
info: RestaurantBookingApp.Services.LoggingService[0]
      [LOGIN_SUCCESS] Username: admin | IP: ::1 | Endpoint: POST /Account/Login
```

## 🛑 Dừng Ứng Dụng

Nhấn `Ctrl + C` trong terminal

## ❓ Gặp Vấn Đề?

Xem phần **Troubleshooting** trong [README.md](README.md)

---

**Tiếp theo**: Xem [README.md](README.md) để hiểu chi tiết hơn và hướng dẫn deploy lên IIS!
