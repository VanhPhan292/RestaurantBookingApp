# Huong Dan Setup .NET va MSSQL de chay RestaurantBookingApp

Project nay la ASP.NET Core MVC, target `.NET 8`, dung Entity Framework Core va SQL Server LocalDB.

Luu y: `dotnet --service` khong phai lenh hop le. De chay web, dung `dotnet run`.

## 1. Kiem tra .NET SDK

Mo PowerShell:

```powershell
dotnet --info
dotnet --version
```

May hien tai da co .NET SDK `8.0.421`, nen neu ban dang dung may nay thi khong can cai lai .NET.

Neu may khac chua co .NET:

1. Tai `.NET 8 SDK` tai:
   `https://dotnet.microsoft.com/en-us/download/dotnet/8.0`
2. Chon ban Windows x64 neu may la Windows 64-bit.
3. Cai xong thi dong PowerShell, mo lai PowerShell moi.
4. Kiem tra lai:

```powershell
dotnet --version
```

Ket qua can thay dang `8.0.xxx`.

## 2. Cai SQL Server LocalDB

Project dang dung connection string trong `appsettings.json`:

```json
"DefaultConnection": "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=RestaurantBookingDb;Integrated Security=true;"
```

Vi vay cach de chay nhanh nhat la cai SQL Server Express LocalDB.

### Cach cai de don gian nhat

1. Tai SQL Server Express:
   `https://www.microsoft.com/en-us/sql-server/sql-server-downloads`
2. Chay file installer.
3. Chon `Download Media` neu co tuy chon.
4. Chon `LocalDB`.
5. Cai dat xong thi dong PowerShell, mo lai PowerShell moi.

Kiem tra LocalDB:

```powershell
sqllocaldb info
sqllocaldb info mssqllocaldb
sqllocaldb start mssqllocaldb
```

Neu `sqllocaldb` bao khong tim thay lenh, LocalDB chua duoc cai hoac PATH chua cap nhat. Hay restart Windows roi thu lai. Neu van loi, cai lai SQL Server Express va dam bao chon LocalDB.

## 3. Cai tool Entity Framework

Project co migration san trong thu muc `Migrations`. Co hai cach tao database:

### Cach A: De app tu tao database khi chay

Trong `Program.cs`, app da goi:

```csharp
context.Database.Migrate();
```

Nghia la khi SQL LocalDB da chay, `dotnet run` se tu tao database `RestaurantBookingDb` va apply migrations.

### Cach B: Chay migration bang lenh

Neu muon tao database truoc khi run:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update
```

Neu `dotnet-ef` da cai roi:

```powershell
dotnet tool update --global dotnet-ef
dotnet ef database update
```

## 4. Chay project

Mo PowerShell tai thu muc project:

```powershell
cd C:\Users\vanhphan\Downloads\Web\RestaurantBookingApp
dotnet restore
dotnet build
dotnet run
```

Khi chay thanh cong, console se hien URL dang:

```text
Now listening on: http://localhost:xxxx
Now listening on: https://localhost:xxxx
```

Mo browser vao dung URL hien trong console, thuong la:

```text
https://localhost:5001
http://localhost:5000
```

Neu bi loi certificate HTTPS, co the cai dev certificate:

```powershell
dotnet dev-certs https --trust
```

## 5. Chay bang port khac neu bi trung port

Neu port mac dinh dang bi ung dung khac dung:

```powershell
dotnet run --urls "http://localhost:5000"
```

Hoac:

```powershell
dotnet run --urls "https://localhost:5002;http://localhost:5000"
```

## 6. Kiem tra database bang SSMS

Neu muon xem database bang giao dien:

1. Tai SSMS:
   `https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms`
2. Mo SSMS.
3. Connect:

```text
Server name: (localdb)\mssqllocaldb
Authentication: Windows Authentication
```

Sau khi app chay hoac sau khi `dotnet ef database update`, database se la:

```text
RestaurantBookingDb
```

## 7. Tai khoan demo

Neu seed data duoc tao thanh cong:

| Loai | Username | Password |
| --- | --- | --- |
| Admin | admin | admin123 |
| User | user1 | user123 |

## 8. Loi thuong gap

### `dotnet---service does not exist`

Ban da go sai lenh. Dung:

```powershell
dotnet run
```

Khong dung:

```powershell
dotnet --service
```

### `sqllocaldb is not recognized`

SQL Server LocalDB chua duoc cai.

Xu ly:

1. Cai SQL Server Express LocalDB.
2. Restart Windows.
3. Mo PowerShell moi va chay:

```powershell
sqllocaldb info
```

### `Cannot connect to (localdb)\mssqllocaldb`

Khoi dong LocalDB:

```powershell
sqllocaldb start mssqllocaldb
```

Neu van loi, xoa va tao lai instance:

```powershell
sqllocaldb delete mssqllocaldb
sqllocaldb create mssqllocaldb
sqllocaldb start mssqllocaldb
```

### `dotnet restore` loi NuGet

Thu chay lai:

```powershell
dotnet nuget locals all --clear
dotnet restore
```

Neu bi loi mang, kiem tra internet/proxy/firewall.

## 9. Checklist nhanh

- [ ] `dotnet --version` hien `8.0.xxx`
- [ ] `sqllocaldb info` chay duoc
- [ ] `sqllocaldb start mssqllocaldb` chay duoc
- [ ] `dotnet restore` thanh cong
- [ ] `dotnet build` thanh cong
- [ ] `dotnet run` hien URL localhost
- [ ] Mo browser vao URL localhost thay trang web
