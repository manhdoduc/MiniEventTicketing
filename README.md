# 🎟️ Mini Event Ticketing

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet)](https://learn.microsoft.com/aspnet/core/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-8.0-512BD4)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server%20%2F%20LocalDB-CC292B?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Bootstrap](https://img.shields.io/badge/UI-Bootstrap%205-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)

A full-featured event management and ticket reservation web application built with **ASP.NET Core 8 MVC**, **Entity Framework Core**, and **ASP.NET Core Identity**. The system follows a decoupled 3-tier architecture (Controllers $\to$ Services $\to$ Repositories) incorporating security best practices, concurrency handling, and structured audit logging.

---

## 📖 Table of Contents

- [Overview](#-overview)
- [Key Features & Role Matrix](#-key-features--role-matrix)
- [Architecture & Design Patterns](#-architecture--design-patterns)
- [Security & Concurrency Highlights](#-security--concurrency-highlights)
- [Tech Stack & Dependencies](#-tech-stack--dependencies)
- [Prerequisites](#-prerequisites)
- [Getting Started](#-getting-started)
- [Demo Accounts](#-demo-accounts)
- [Health Checks & Observability](#-health-checks--observability)
- [Project Structure](#-project-structure)

---

## 🌟 Overview

**Mini Event Ticketing** provides a complete end-to-end ticketing platform for three primary actor groups:
1. **Attendees (Users):** Discover events by date, category, and venue; reserve tickets across multiple pricing tiers; view booking history.
2. **Organizers:** Publish new events, manage ticket capacities, and upload/validate promotional banners.
3. **Administrators:** Oversee venues, view platform-wide analytics dashboards, and monitor detailed security and audit logs.

---

## 👥 Key Features & Role Matrix

| Feature | Administrator | Organizer | User (Attendee) |
|---|:---:|:---:|:---:|
| Browse & Search Events | ✅ | ✅ | ✅ |
| View Event Details & Seat Availability | ✅ | ✅ | ✅ |
| Book / Purchase Tickets | ✅ | ✅ | ✅ |
| View Personal Booking History | ✅ | ✅ | ✅ |
| Create New Events | ✅ | ✅ | ❌ |
| Edit Own / Assigned Events | ✅ | ✅ | ❌ |
| Adjust Seat Allotments & Pricing Tiers | ✅ | ✅ | ❌ |
| Upload & Manage Event Banners | ✅ | ✅ | ❌ |
| Delete Events | ✅ | ❌ | ❌ |
| Manage Venues (CRUD) | ✅ | ❌ | ❌ |
| Analytics & Statistics Dashboard | ✅ | ❌ | ❌ |
| View System Audit Logs & Sensitive Actions | ✅ | ❌ | ❌ |
| View Security Logs (403/500 events) | ✅ | ❌ | ❌ |

---

## 🏗️ Architecture & Design Patterns

The solution is organized using a clean, layered architecture to maintain separation of concerns and testability:

```
Mini Event Ticketing/
├── Controllers/          # MVC & API endpoints (Request handling & Model binding)
├── Services/             # Business Logic Layer (Domain rules, workflows, validations)
├── Repositories/         # Data Access Layer (Repository Pattern over EF Core)
├── Interfaces/           # Abstractions for Services & Repositories (DIP)
├── Models/               # Domain Entities (Event, Venue, Booking, TicketType, etc.)
├── ViewModels/           # Strongly-typed models tailored for UI Views
├── Views/                # Razor Views & Partial components
├── Common/               # Constants, Policies, and Custom Action Filters
├── Middlewares/          # Custom pipeline middlewares (Security logging)
├── Data/                 # AppDbContext, Entity Configurations, Data Seeder
├── Validations/          # FluentValidation rule sets
└── wwwroot/              # Static assets (CSS, JS, vendor libraries, uploads)
```

### Key Engineering Practices:
- **Repository & Service Pattern:** Encapsulates data access and separates business logic from presentation controllers.
- **Dependency Injection (DI):** Uses built-in ASP.NET Core IoC container with proper service lifetimes (`Scoped`).
- **Strong Model Validation:** Employs **FluentValidation** for decoupled, testable request validation rules.
- **Image Processing Pipeline:** Leverages **SixLabors.ImageSharp** to validate file size, dimensions, and mime-types before saving.

---

## 🔐 Security & Concurrency Highlights

- **Authentication & Authorization:** 
  - ASP.NET Core Identity with secure Cookie Authentication.
  - Policy-based & Role-based Authorization (`CanManageEvents`, `CanDeleteEvents`, etc.).
- **Optimistic Concurrency Control:**
  - Configured `RowVersion` concurrency tokens on key entities (e.g., `Event`) to prevent lost updates and race conditions during simultaneous edits.
- **Defense Against Common Vulnerabilities:**
  - **CSRF:** Mandatory `[ValidateAntiForgeryToken]` enforced across state-altering POST requests.
  - **SQL Injection:** Safe parameterized queries via EF Core and LINQ.
  - **XSS:** Automated Razor HTML encoding (`@Model.Property`) on user-rendered content.
- **Audit Trail & Observability:**
  - Custom `[LogSensitiveAction]` action filter to track modifications to critical data.
  - `SecurityLoggingMiddleware` to capture unauthorized attempts (403 Forbidden) and internal server errors (500).

---

## 📦 Tech Stack & Dependencies

| Category | Technology / Package | Purpose |
|---|---|---|
| **Framework** | .NET 8.0 / ASP.NET Core MVC | Web application framework |
| **ORM & Database** | Entity Framework Core 8, MS SQL Server / LocalDB | Object-Relational Mapping & Data persistence |
| **Identity & Security** | `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | User management, hashing, authentication & roles |
| **Validation** | `FluentValidation.AspNetCore` | Server-side validation logic |
| **Logging** | `Serilog.AspNetCore`, `Serilog.Sinks.File` | Structured logging (Console & Rolling File) |
| **Media Processing** | `SixLabors.ImageSharp` | Secure image format verification & banner processing |
| **Diagnostics** | `Microsoft.Extensions.Diagnostics.HealthChecks` | System liveness and database readiness probes |
| **Front-end** | Bootstrap 5, Razor Engine | Responsive UI and layout |

---

## ⚙️ Prerequisites

Ensure you have the following installed on your machine:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher
- [SQL Server](https://www.microsoft.com/sql-server) or **SQL Server LocalDB** (included with Visual Studio)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) / [VS Code](https://code.visualstudio.com/) / [JetBrains Rider](https://www.jetbrains.com/rider/)

---

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/<your-username>/Mini-Event-Ticketing.git
cd "Mini Event Ticketing/Mini Event Ticketing"
```

### 2. Configure Database Connection
Open `appsettings.Development.json` and verify your connection string (configured for LocalDB by default):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MiniEventTicketing;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```
> **Note:** If using full SQL Server, replace `(localdb)\\mssqllocaldb` with your instance name (e.g., `localhost\\SQLEXPRESS` or `localhost,1433`).

### 3. Restore Packages & Apply Migrations
Database migration runs **automatically on application startup** (via `Program.cs`).  
If you prefer running migrations manually:
```bash
dotnet ef database update
```

### 4. Run the Application
```bash
dotnet run
```

Access the application in your browser at:
- **HTTPS:** `https://localhost:7011`
- **HTTP:** `http://localhost:5011`

> **Note:** Demo seed data (venues, sample events, ticket types, and user accounts) is automatically populated on initial startup.

---

## 👤 Demo Accounts

The database seeder pre-configures three accounts with different privilege levels:

| Role | Email | Password | Scope |
|---|---|---|---|
| 🔴 **Administrator** | `admin@miniticketing.com` | `Password123!` | Full system control, venue CRUD, audits & dashboard |
| 🟡 **Organizer** | `organizer@miniticketing.com` | `Password123!` | Create/edit events, manage seat capacity, banner uploads |
| 🟢 **User (Attendee)** | `user@miniticketing.com` | `Password123!` | Search events, reserve tickets, view personal booking history |

---

## 🩺 Health Checks & Observability

The application exposes built-in health check endpoints for system monitoring:

| Endpoint | Method | Purpose |
|---|:---:|---|
| `/health/live` | `GET` | **Liveness Probe:** Checks if the ASP.NET Core process is running. |
| `/health/ready` | `GET` | **Readiness Probe:** Verifies active database connectivity. |

### Logging Output
Application logs and audit trails are structured and written simultaneously to:
- **Console Output** (Standard out)
- **Local Log Files** located in `/logs/app-.log` (daily rolling log files)

---

## 📂 Project Structure

```
Mini Event Ticketing/
├── Common/
│   ├── Constants/            # PolicyNames, RoleNames, and system constants
│   └── Filters/              # [LogSensitiveAction] and audit action filters
├── Controllers/              # HomeController, EventsController, VenuesController, etc.
├── Data/
│   ├── AppDbContext.cs       # EF Core DbContext with Fluent API mappings
│   ├── DbSeeder.cs           # Seed initial roles, admin accounts, sample events
│   └── Configurations/       # Entity type configuration classes
├── Interfaces/               # Repository and Service contracts
├── Middlewares/              # SecurityLoggingMiddleware (403/500 detection)
├── Migrations/               # EF Core database migrations
├── Models/                   # Domain entities (Event, Venue, Booking, AuditLog, etc.)
├── Repositories/             # Concrete Data Access classes
├── Services/                 # Business logic services (EventService, BookingService, etc.)
├── Validations/              # FluentValidation validators
├── ViewModels/               # Request/Response ViewModels
├── Views/                    # Razor View templates & Shared layout
└── wwwroot/                  # Static assets (CSS, JS, images, lib)
```

---

## 📄 License

This project is licensed under the [MIT License](LICENSE) - feel free to use it for learning and personal development.
