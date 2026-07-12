# 🎟️ Mini Event Ticketing

Ứng dụng quản lý sự kiện và đặt vé được xây dựng với **ASP.NET Core 8 MVC**, **Entity Framework Core**, và **ASP.NET Core Identity**.

---

## 🧰 Yêu cầu hệ thống

| Công cụ | Phiên bản tối thiểu |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 8.0 |
| [SQL Server / LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb) | 2019+ / mssqllocaldb |
| Visual Studio / VS Code | 2022+ / bất kỳ |

---

## ⚙️ Cấu hình Connection String

Mở file `appsettings.Development.json` và kiểm tra connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MiniEventTicketing;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

> Nếu dùng SQL Server đầy đủ, thay `(localdb)\\mssqllocaldb` bằng tên server của bạn (ví dụ: `localhost\\SQLEXPRESS`).

---

## 🚀 Hướng dẫn chạy

### 1. Clone repository

```bash
git clone <repo-url>
cd "Mini Event Ticketing/Mini Event Ticketing"
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Chạy Migration

Migration sẽ **tự động chạy** khi khởi động ứng dụng (xem `Program.cs`).  
Nếu muốn chạy thủ công từ CLI:

```bash
# .NET CLI (chạy trong thư mục chứa .csproj)
dotnet ef database update

# Hoặc trong Package Manager Console (Visual Studio)
Update-Database
```

> **Lưu ý:** Nếu database chưa tồn tại, EF Core sẽ tự tạo mới.

### 4. Chạy ứng dụng

```bash
dotnet run
```

Hoặc nhấn **F5** trong Visual Studio.

Ứng dụng mặc định chạy tại:
- `https://localhost:7011`
- `http://localhost:5011`

### 5. Seed Data

Dữ liệu mẫu (user, venues, events, ticket types) được **tự động seed** khi khởi động lần đầu nếu database còn trống — không cần thao tác thêm.

---

## 👤 Tài khoản Demo

| Role | Email | Password |
|---|---|---|
| 🔴 **Administrator** | `admin@miniticketing.com` | `Password123!` |
| 🟡 **Organizer** | `organizer@miniticketing.com` | `Password123!` |
| 🟢 **User** | `user@miniticketing.com` | `Password123!` |

### Phân quyền theo Role

| Chức năng | Administrator | Organizer | User |
|---|:---:|:---:|:---:|
| Xem danh sách sự kiện | ✅ | ✅ | ✅ |
| Tìm kiếm sự kiện | ✅ | ✅ | ✅ |
| Đặt vé | ✅ | ✅ | ✅ |
| Tạo sự kiện | ✅ | ✅ | ❌ |
| Chỉnh sửa sự kiện | ✅ | ❌ | ❌ |
| Xóa sự kiện | ✅ | ❌ | ❌ |
| Upload / Xóa banner | ✅ | ✅ | ❌ |
| Điều chỉnh số ghế | ✅ | ✅ | ❌ |
| Quản lý Venues | ✅ | ❌ | ❌ |
| Xem Audit Logs | ✅ | ❌ | ❌ |
| Xem Security Logs | ✅ | ❌ | ❌ |
| Dashboard thống kê | ✅ | ❌ | ❌ |
| Xem lịch sử booking | ✅ | ✅ | ❌ |

---

## 🏗️ Kiến trúc dự án

```
Mini Event Ticketing/
├── Controllers/          # MVC Controllers + API Controllers
├── Models/               # Entity models (Event, Venue, Booking, ...)
├── ViewModels/           # ViewModel cho từng View
├── Views/                # Razor Views
├── Repositories/         # Data Access Layer (Repository Pattern)
├── Services/             # Business Logic Layer
├── Interfaces/           # Abstractions (Repository + Service interfaces)
├── Common/
│   ├── Constants/        # PolicyNames, RoleNames
│   └── Filters/          # [LogSensitiveAction] attribute
├── Middlewares/          # SecurityLoggingMiddleware
├── Data/
│   ├── AppDbContext.cs
│   ├── DbSeeder.cs       # Seed dữ liệu mẫu khi startup
│   └── Configurations/   # EF Fluent API configurations
├── Migrations/           # EF Core Migrations
├── Validations/          # FluentValidation validators
└── wwwroot/              # Static files (CSS, JS, uploads)
```

---

## 🔐 Cơ chế bảo mật

- **Authentication**: ASP.NET Core Identity + Cookie Authentication
- **Authorization**: Policy-based (`CanManageEvents`, `CanDeleteEvents`, ...)
- **Anti-CSRF**: `[ValidateAntiForgeryToken]` trên tất cả POST actions
- **Security Logging**: Middleware tự động ghi lại các sự kiện 403/500
- **Audit Log**: `[LogSensitiveAction]` ghi lại thao tác nhạy cảm (Edit, Delete, DeleteBanner)
- **XSS Prevention**: Razor tự động HTML-encode output (`@Model.Property`)
- **SQL Injection Prevention**: LINQ + EF Core Parameterized Queries
- **Concurrency Control**: RowVersion (Optimistic Concurrency) trên entity Event

---

## 🩺 Health Checks

| Endpoint | Mục đích |
|---|---|
| `GET /health/live` | Kiểm tra process ứng dụng còn chạy không (Liveness) |
| `GET /health/ready` | Kiểm tra DB có sẵn sàng không (Readiness) |

---

## 📋 Tạo Migration mới (khi thay đổi Model)

```bash
# .NET CLI
dotnet ef migrations add <TenMigration>
dotnet ef database update

# Package Manager Console
Add-Migration <TenMigration>
Update-Database
```

---

## 📦 Các thư viện chính

| Package | Mục đích |
|---|---|
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Authentication & Authorization |
| `Microsoft.EntityFrameworkCore.SqlServer` | ORM với SQL Server |
| `FluentValidation.AspNetCore` | Validation model phía server |
| `Serilog.AspNetCore` | Structured logging ra Console + File |
| `SixLabors.ImageSharp` | Xử lý và validate file ảnh upload |
| `Microsoft.Extensions.Diagnostics.HealthChecks` | Health check endpoints |
