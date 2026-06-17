# 📊 Logging Configuration Guide

Hướng dẫn cấu hình logging để ghi log vào file, không chỉ console.

## 🎯 Mục Tiêu Logging

Ghi log để:
- ✅ Debug các vấn đề trong quá trình phát triển
- ✅ Audit trail (ai làm gì khi nào)
- ✅ Performance monitoring
- ✅ Error tracking
- ✅ Security monitoring

## 📝 Default Configuration

Mặc định, logging được cấu hình trong `Program.cs`:

```csharp
// Program.cs
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
```

**Kết quả**: Log chỉ in ra console, không lưu file.

## 📁 Cấu Hình Logging Vào File

### Option 1: Serilog (Recommended)

#### Bước 1: Cài Serilog NuGet packages

```powershell
dotnet add package Serilog
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.File
```

#### Bước 2: Cập nhật appsettings.json

```json
{
  "Serilog": {
    "Using": [ "Serilog.Sinks.File" ],
    "MinimumLevel": "Information",
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "Logs/log-.txt",
          "rollingInterval": "Day",
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ],
    "Enrich": [ "FromLogContext", "WithMachineName", "WithThreadId" ],
    "Properties": {
      "Application": "RestaurantBookingApp"
    }
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

#### Bước 3: Cập nhật Program.cs

```csharp
using Serilog;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add Serilog
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// ... rest of configuration
```

#### Bước 4: Test Logging

```csharp
// Bất kỳ nơi trong code
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Application started");
```

**Output**:
```
2024-06-02 10:15:30.123 +07:00 [INF] Application started
```

**File**: `Logs/log-20240602.txt`

---

### Option 2: Built-in ILogger with File Logging

Nếu không muốn Serilog, cấu hình trực tiếp:

#### Bước 1: Cập nhật Program.cs

```csharp
var builder = WebApplicationBuilder.CreateBuilder(args);

builder.Logging.ClearProviders();

// Add Console logging
builder.Logging.AddConsole();

// Add File logging
builder.Logging.AddProvider(new FileLoggerProvider("Logs"));

// ... rest of configuration
```

#### Bước 2: Tạo FileLoggerProvider

Tạo file `Services/FileLoggerProvider.cs`:

```csharp
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace RestaurantBookingApp.Services
{
    public class FileLoggerProvider : ILoggerProvider
    {
        private readonly string _logPath;

        public FileLoggerProvider(string logPath)
        {
            _logPath = logPath;
            if (!Directory.Exists(_logPath))
            {
                Directory.CreateDirectory(_logPath);
            }
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new FileLogger(_logPath, categoryName);
        }

        public void Dispose()
        {
        }
    }

    public class FileLogger : ILogger
    {
        private readonly string _logPath;
        private readonly string _categoryName;

        public FileLogger(string logPath, string categoryName)
        {
            _logPath = logPath;
            _categoryName = categoryName;
        }

        public IDisposable BeginScope<TState>(TState state) where TState : notnull
        {
            return new NoOpDisposable();
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel >= LogLevel.Information;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception exception,
            Func<TState, Exception, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var logEntry = formatter(state, exception);
            var fullPath = Path.Combine(_logPath, $"log-{DateTime.Now:yyyy-MM-dd}.txt");

            var logMessage = string.Format(
                "[{0:yyyy-MM-dd HH:mm:ss.fff}] [{1}] {2}{3}",
                DateTime.Now,
                logLevel.ToString().ToUpper(),
                logEntry,
                exception != null ? $"\nException: {exception.ToString()}" : string.Empty
            );

            try
            {
                lock (this)
                {
                    File.AppendAllText(fullPath, logMessage + Environment.NewLine);
                }
            }
            catch { }
        }

        private class NoOpDisposable : IDisposable
        {
            public void Dispose() { }
        }
    }
}
```

---

## 🔄 Log Rotation

### Tự động Rotation (Serilog)

Serilog tự động tạo file mới mỗi ngày:

```json
{
  "Name": "File",
  "Args": {
    "path": "Logs/log-.txt",
    "rollingInterval": "Day",
    "retainedFileCountLimit": 7
  }
}
```

**Kết quả**:
```
Logs/
├── log-20240527.txt
├── log-20240528.txt
├── log-20240529.txt
├── log-20240530.txt
├── log-20240531.txt
├── log-20240601.txt
└── log-20240602.txt
```

Giữ lại 7 file gần nhất, file cũ được xoá tự động.

### Rotation Options

```json
{
  "rollingInterval": "Infinite",      // No rotation
  "rollingInterval": "Year",          // Rotate yearly
  "rollingInterval": "Month",         // Rotate monthly
  "rollingInterval": "Day",           // Rotate daily (default)
  "rollingInterval": "Hour",          // Rotate hourly
  "rollingInterval": "Minute"         // Rotate per minute
}
```

---

## 📊 Log Format

### Custom Output Template (Serilog)

```json
{
  "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
}
```

**Ví dụ output**:
```
2024-06-02 10:15:30.123 +07:00 [INF] [LOGIN_SUCCESS] Username: admin | IP: ::1 | Endpoint: POST /Account/Login
2024-06-02 10:16:45.456 +07:00 [WRN] [LOGIN_FAILED] Username: admin | Reason: Invalid password | IP: ::1 | Endpoint: POST /Account/Login
2024-06-02 10:17:20.789 +07:00 [ERR] [EXCEPTION] Message: Division by zero...
```

### Enrichment (Serilog)

Thêm context thông tin:

```json
{
  "Enrich": [
    "FromLogContext",
    "WithMachineName",
    "WithThreadId",
    "WithPropertyFilter"
  ]
}
```

---

## 🎯 Structured Logging

Ghi log với structured data:

```csharp
// Structured logging (Serilog)
_logger.LogInformation(
    "User login attempt",
    new
    {
        Username = "admin",
        IPAddress = "127.0.0.1",
        Timestamp = DateTime.Now
    }
);

// Output:
// [INF] User login attempt {"Username": "admin", "IPAddress": "127.0.0.1", "Timestamp": "2024-06-02T10:15:30"}
```

---

## 🔍 Viewing Logs

### View từ Console

```powershell
dotnet run
```

Logs sẽ in ra console realtime.

### View từ File

```powershell
# Xem file log
Get-Content "Logs/log-2024-06-02.txt"

# Xem 50 dòng cuối cùng
Get-Content "Logs/log-2024-06-02.txt" -Tail 50

# Follow log realtime (Tail -f)
Get-Content "Logs/log-2024-06-02.txt" -Wait

# Search log
Select-String "ERROR" "Logs/log-*.txt"

# Count errors
Select-String "\[ERR\]" "Logs/log-*.txt" | Measure-Object
```

### View IIS Logs

```powershell
# IIS access logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\u_ex<date>.log" | Select-String "POST"

# Count 500 errors
Select-String "500" "C:\inetpub\logs\LogFiles\W3SVC1\u_ex*.log" | Measure-Object
```

---

## 📈 Log Analysis

### Count Log Entries by Level

```powershell
$logs = Get-Content "Logs/log-*.txt"

$info = $logs | Select-String "\[INF\]" | Measure-Object
$warn = $logs | Select-String "\[WRN\]" | Measure-Object
$error = $logs | Select-String "\[ERR\]" | Measure-Object

Write-Host "Info: $($info.Count)"
Write-Host "Warning: $($warn.Count)"
Write-Host "Error: $($error.Count)"
```

### Extract Login Events

```powershell
Select-String "LOGIN_" "Logs/log-*.txt" | Export-Csv "login_events.csv"
```

### Find Performance Issues

```powershell
# Find slow requests (> 1000ms)
Select-String "duration.*[1-9]\d{3,}" "Logs/log-*.txt"
```

---

## 🚀 Best Practices

### Do's ✅
- Log quan trọng events (login, booking, exception)
- Include username, IP, endpoint
- Use appropriate log levels
- Set appropriate retention policies
- Monitor log file size
- Archive old logs

### Don'ts ❌
- Không log passwords
- Không log sensitive data
- Không log trong tight loops
- Không log quá verbose
- Không để log files quá lớn
- Không log debug info trong production

---

## 🔧 Troubleshooting

### Logs không được ghi
- [ ] Check folder `Logs/` tồn tại
- [ ] Check folder permissions
- [ ] Check disk space
- [ ] Check log level configuration

### Log files quá lớn
- [ ] Configure rolling interval (Day, Hour, etc.)
- [ ] Set retainedFileCountLimit
- [ ] Archive old logs
- [ ] Reduce log verbosity

### Performance issue do logging
- [ ] Use async logging
- [ ] Reduce log frequency
- [ ] Use batching
- [ ] Filter unneeded logs

---

**Happy Logging! 📊**
