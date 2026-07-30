# LMSystem — Library Management System

A complete ASP.NET Core MVC library management application: a secured admin
dashboard, a book catalog with cover images and details, and a full
borrow/return workflow with history — built with:

- **ASP.NET Core MVC** (.NET 8) — controllers, views, routing
- **Entity Framework Core** — data access + migrations
- **Data Annotations** — server-side validation
- **Session-based authentication** — simple, cookie-backed admin login
- **Bootstrap 5 + Bootstrap Icons** (via CDN) — dark-themed responsive UI
- **SQL Server** — database

## 1. Prerequisites
- Visual Studio 2022 (17.8+) with the **ASP.NET and web development** workload,
  or the .NET 8 SDK + any editor (VS Code, Rider)
- SQL Server (Express, LocalDB, or a full instance) + SQL Server Management
  Studio (optional, for inspecting the database)

## 2. Open the project
Open `LMSystem.csproj` in Visual Studio, or run everything from the terminal
(see below).

## 3. Restore NuGet packages
Already referenced in the `.csproj`:
- `Microsoft.EntityFrameworkCore.SqlServer` (8.0.0)
- `Microsoft.EntityFrameworkCore.Tools` (8.0.0)
- `Microsoft.EntityFrameworkCore.Design` (8.0.0)

```bash
dotnet restore
```

## 4. Configure the connection string
`appsettings.json` is set up for a local named SQL Server instance:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS01;Database=LMS;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Edit the `Server=` value to match your own instance, for example:
- LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=LMS;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`
- Full SQL Server with SQL auth: `Server=YOUR_SERVER;Database=LMS;User Id=...;Password=...;TrustServerCertificate=True;MultipleActiveResultSets=true`

For production, don't commit real credentials — use environment variables,
`dotnet user-secrets`, or your hosting provider's secret store, and override
`ConnectionStrings:DefaultConnection` there instead.

## 5. Create the database (EF Core Migrations)
In the **Package Manager Console** (Tools → NuGet Package Manager → Package
Manager Console) or a terminal with the `dotnet-ef` tool installed:

```bash
dotnet tool install --global dotnet-ef   # first time only
dotnet ef migrations add InitialCreate
dotnet ef database update
```

or, in the Package Manager Console:
```
Add-Migration InitialCreate
Update-Database
```

This creates the `LMS` database with `Books`, `BorrowRecords`, and `Admins`
tables, and seeds:
- 6 sample books
- 1 admin account — **username: `admin` / password: `Admin@123`**

> `Program.cs` also calls `db.Database.Migrate()` on startup, so once a
> migration exists, the schema stays up to date automatically on every
> deploy/run — you only need to run `Add-Migration` again when you change a
> model.

## 6. Run the app
```bash
dotnet run
```
or press **F5** in Visual Studio. The app opens on the **Login** page; sign
in with the seeded admin account to reach the Dashboard.

## 7. Change the default admin password
The seeded password hash corresponds to `Admin@123` (SHA-256). To set your
own password, generate a new hash and update the seed data in
`Data/LibraryContext.cs`, then add a migration, e.g.:

```csharp
using System.Security.Cryptography;
using System.Text;
var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("YourNewPassword")));
```

## Project structure
```
LMSystem/
├── LMSystem.csproj
├── Program.cs                    # app startup, session, EF Core, auto-migrate
├── appsettings.json
├── appsettings.Development.json
├── Properties/
│   └── launchSettings.json
├── Data/
│   └── LibraryContext.cs         # EF Core DbContext (Books, BorrowRecords, Admins) + seed data
├── Models/
│   ├── Book.cs
│   ├── BorrowRecord.cs
│   ├── Admin.cs
│   ├── ErrorViewModel.cs
│   └── ViewModels/
│       ├── LoginViewModel.cs
│       └── DashboardViewModel.cs
├── Controllers/
│   ├── BaseController.cs         # enforces admin session on protected controllers
│   ├── AccountController.cs      # Login / Logout
│   ├── HomeController.cs         # routes to Dashboard or Login
│   ├── DashboardController.cs    # stats + recent activity
│   ├── BooksController.cs        # Index, Details, Create, Edit, Delete, Borrow
│   ├── BorrowController.cs       # active borrows, history, Return
│   └── AboutController.cs        # public About page
├── Views/
│   ├── Shared/_Layout.cshtml     # dark-themed navbar/footer shell
│   ├── Account/Login.cshtml
│   ├── Dashboard/Index.cshtml
│   ├── Books/                    # Index (card grid), Details, Create, Edit, Delete, Borrow
│   ├── Borrow/                   # Index (active), History
│   └── About/Index.cshtml
└── wwwroot/
    ├── css/site.css              # dark theme
    ├── js/site.js
    └── images/placeholder-book.svg
```

## Key design decisions
- **Security:** `BookId`, `IsAvailable`, `BorrowRecordId`, `BorrowDate`,
  `DueDate`, `ReturnDate`, and `Status` are all decorated with `[BindNever]`
  so they can never be set via form posts — only server-side code sets them.
- **Auth:** `BaseController` checks `HttpContext.Session` for an
  `AdminUsername` on every action in controllers that inherit from it
  (Dashboard, Books, Borrow) and redirects to `/Account/Login` if missing.
  Passwords are stored as SHA-256 hashes, never in plain text.
- **Validation:** `Title`, `Author`, and `ISBN` are `[Required]` on both add
  and edit, with a format check on ISBN; ISBN uniqueness is enforced both by
  a unique index in the database and an explicit check in the controller
  (for a friendly validation message instead of a raw SQL exception).
- **Borrow/Return flow:** borrowing a book creates a `BorrowRecord`
  (14-day due date) and flips the book's `IsAvailable` to `false`; returning
  it closes the record's `ReturnDate`, sets `Status = "Returned"`, and flips
  `IsAvailable` back to `true`.
- **Book covers:** each book has an optional `ImageUrl`; when it's empty (or
  fails to load) a generic SVG placeholder cover is shown instead.

## Deployment notes
- Set `ASPNETCORE_ENVIRONMENT=Production` and supply a production connection
  string via environment variable or your host's configuration, rather than
  editing `appsettings.json` directly.
- `app.UseHsts()` and `app.UseExceptionHandler("/Home/Error")` are already
  enabled for non-Development environments.
- Because `Program.cs` calls `Database.Migrate()` on startup, the very first
  deploy needs at least one migration checked in (`dotnet ef migrations add
  InitialCreate`), after which future schema changes just need a new
  migration — no manual SQL scripts required.
