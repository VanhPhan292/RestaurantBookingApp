# ✅ Deployment Checklist - IIS Deployment

Dùng checklist này để đảm bảo deployment lên IIS thành công.

## 📋 Pre-Deployment Checklist

### Code Quality
- [ ] Không có compile errors
- [ ] Không có warnings lớn
- [ ] Code đã test local
- [ ] Logging được cấu hình đúng
- [ ] Không có hardcoded URLs
- [ ] Connection string đúng

### Database
- [ ] Database migration chạy được
- [ ] Seed data hoạt động
- [ ] Backup database (nếu production)
- [ ] Connection string trong appsettings

### Prepare Artifacts
- [ ] Run `dotnet publish -c Release -o ./publish`
- [ ] Check folder publish không quá lớn
- [ ] Kiểm tra tất cả dependencies được copy

## 🖥️ IIS Preparation

### Windows Features
- [ ] IIS installed
- [ ] World Wide Web Services enabled
- [ ] ASP.NET Core Hosting Bundle cài đặt
- [ ] IIS được restart (sau khi cài Hosting Bundle)

**Command:**
```powershell
iisreset
```

### IIS Configuration
- [ ] Physical path được set đúng
- [ ] Application Pool chạy trên "No Managed Code"
- [ ] Application Pool identity có quyền read/write folder

**Set Permissions:**
```powershell
# Chạy PowerShell as Admin
$path = "c:\publish\RestaurantBookingApp"
$user = "IIS_IUSRS"
$acl = Get-Acl $path
$rule = New-Object System.Security.AccessControl.FileSystemAccessRule(
    $user, 
    "Modify", 
    "ContainerInherit,ObjectInherit", 
    "None", 
    "Allow"
)
$acl.AddAccessRule($rule)
Set-Acl -Path $path -AclObject $acl
```

## 🚀 Deployment Steps

### Step 1: Publish Project
```powershell
cd c:\Users\vanhphan\Downloads\Web\RestaurantBookingApp
dotnet publish -c Release -o "c:\publish\RestaurantBookingApp"
```
- [ ] Publish hoàn tất không lỗi
- [ ] Tất cả files được copy

### Step 2: Create IIS Site
- [ ] Site name: RestaurantBookingApp
- [ ] Physical path: `c:\publish\RestaurantBookingApp`
- [ ] Binding: http, port 80 (hoặc HTTPS 443)
- [ ] Application Pool: RestaurantBookingApp

### Step 3: Create Database
```powershell
cd c:\publish\RestaurantBookingApp
dotnet ef database update --configuration Release
```
- [ ] Database được tạo thành công
- [ ] Seed data được insert
- [ ] Không có migration errors

**Hoặc dùng SQLCMD:**
```powershell
sqlcmd -S (localdb)\mssqllocaldb -i migration.sql
```

### Step 4: Start IIS Site
- [ ] Site được start thành công
- [ ] Không có errors trong Event Viewer

### Step 5: Access Website
- [ ] Truy cập `http://localhost` → homepage load
- [ ] CSS/JS load đúng
- [ ] Không có 404 errors

## 🧪 Post-Deployment Testing

### Functionality Tests
- [ ] Homepage hiển thị đúng
- [ ] Menu page load danh sách món
- [ ] Register form hoạt động
- [ ] Login thành công
- [ ] Login fail hiển thị lỗi
- [ ] Booking page access (sau khi login)
- [ ] Create booking thành công
- [ ] View booking history thành công
- [ ] Admin page access (chỉ admin)
- [ ] Admin page unauthorized (user thường)
- [ ] Logout hoạt động
- [ ] Demo exception page (/Error/DemoException)

### Performance & Security
- [ ] Page load time < 2 giây
- [ ] HTTPS redirect (nếu dùng HTTPS)
- [ ] Login session lưu đúng
- [ ] Password hash được lưu an toàn
- [ ] SQL injection không thành công
- [ ] XSS attacks được blocked

### Logging
- [ ] IIS logs được ghi vào `C:\inetpub\logs\LogFiles`
- [ ] Application logs được ghi (nếu cấu hình file logging)
- [ ] Login attempts được log
- [ ] Exceptions được log
- [ ] Admin access được log

## 🔍 Troubleshooting

### Site không load
- [ ] Check physical path đúng
- [ ] Check Application Pool running
- [ ] Check Event Viewer cho errors

**Command:**
```powershell
Get-WebSite -Name RestaurantBookingApp
```

### 500 Errors
- [ ] Check appsettings.json
- [ ] Check connection string
- [ ] Check Event Viewer
- [ ] Check folder permissions

### Database connection fail
- [ ] Check SQL Server running
- [ ] Check connection string đúng
- [ ] Check firewall cho port 1433

```powershell
netstat -ano | findstr :1433
```

### Performance issues
- [ ] Check CPU/Memory usage
- [ ] Check database queries slow
- [ ] Check IIS logs
- [ ] Add more app pools nếu cần

### Static files (CSS/JS) không load
- [ ] Check wwwroot folder permissions
- [ ] Check IIS mime types cho .css, .js
- [ ] Check static file handling middleware

## 📊 Monitoring After Deployment

### Daily Checks
- [ ] Website accessible
- [ ] No errors in Event Viewer
- [ ] Response time normal
- [ ] Database size normal

### Weekly Checks
- [ ] Review IIS logs
- [ ] Check disk space
- [ ] Review application logs
- [ ] Performance metrics

### Commands for Monitoring

```powershell
# Check IIS Worker Process
Get-Process | Where-Object {$_.Name -eq "w3wp"}

# Check IIS logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\u_ex<date>.log" -Tail 100

# Check database
sqlcmd -S (localdb)\mssqllocaldb -Q "SELECT COUNT(*) FROM Bookings"

# Check folder size
Get-ChildItem -Path "c:\publish\RestaurantBookingApp" -Recurse | Measure-Object -Property Length -Sum
```

## 🔒 Security Hardening

### After Deployment
- [ ] HTTPS cấu hình (SSL certificate)
- [ ] Disable anonymous access (nếu cần)
- [ ] Set cookie HttpOnly = true
- [ ] Set cookie Secure = true (HTTPS only)
- [ ] Add request validation
- [ ] Add rate limiting
- [ ] Regular security updates

### Cấu Hình HTTPS

1. Get SSL certificate
2. Bind certificate trong IIS
3. Thêm HTTPS binding (port 443)
4. Update appsettings.json:

```json
{
  "HttpsRedirection": {
    "HttpsPort": 443
  }
}
```

## 📝 Rollback Plan

Nếu deployment fail:

```powershell
# Stop IIS site
Stop-WebSite -Name RestaurantBookingApp

# Restore previous publish
Remove-Item "c:\publish\RestaurantBookingApp" -Recurse
Copy-Item "c:\backup\RestaurantBookingApp" -Destination "c:\publish\RestaurantBookingApp" -Recurse

# Restore database (nếu cần)
sqlcmd -S (localdb)\mssqllocaldb -i "restore_database.sql"

# Start IIS site
Start-WebSite -Name RestaurantBookingApp

# Verify
Invoke-WebRequest -Uri "http://localhost"
```

## ✅ Sign-Off

**Deployment Date**: _______________

**Deployed By**: _______________

**Approved By**: _______________

**All tests passed**: [ ] Yes [ ] No

**Notes**: 

```
_________________________________________________
_________________________________________________
_________________________________________________
```

---

**Happy Deployment! 🚀**
