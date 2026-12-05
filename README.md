# Student Management System

ASP.NET Core MVC application for managing students. The project implements the coursework requirements for weeks 5-7: Identity roles, CRUD operations, audit log, server-side search and pagination, safe profile-image uploads, production configuration, and a release workflow.

Published version: <http://student-management-db.runasp.net/>

## Stack

- .NET 8, ASP.NET Core MVC, Razor Views
- Entity Framework Core with PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- ASP.NET Core Identity and Bootstrap 5

## Features

- Registration, login and role-based access (`Admin`, `Student`)
- Student management: view, edit, delete, lock and unlock accounts
- Search by first name, last name, or specialty; stable server-side pagination of 5 entries per page
- Search and sorting parameters are retained when navigating pages
- Profile images: JPG/JPEG/PNG only, 2 MB limit, file-signature validation, random GUID file names, and safe cleanup after a replacement
- Admin activity audit log and CSV export
- Production error page, HSTS, HTTPS redirection, console/debug logging

## Local setup

1. Install the .NET 8 SDK and PostgreSQL.
2. From the project directory, set the connection string outside Git:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=studentmanagement;Username=postgres;Password=CHANGE_ME"
   ```

3. Restore packages and apply migrations:

   ```powershell
   dotnet restore
   dotnet ef database update
   ```

4. Set administrator seed values in User Secrets as required by `IdentitySeeder` and run:

   ```powershell
   dotnet run
   ```

`appsettings.json` intentionally contains no usable connection string. Never commit passwords, tokens, or production connection strings.

## Release and deployment

Before deployment, back up the database and review pending migrations. Apply migrations intentionally during the deployment process; the application does not execute them automatically at start-up.

```powershell
dotnet publish -c Release -o .\publish
```

Smoke-test the published application in a clean environment: home page, login, one authorized student-management action, search/pagination, and a valid profile-image upload. If deploying to IIS, install the .NET Hosting Bundle, set the Application Pool to **No Managed Code**, grant write access only to `wwwroot/uploads/profiles`, and configure the production connection string as an environment variable or secret-store setting.

## Quality evidence

- [Test plan](TEST_PLAN.md) - 12 functional scenarios and expected outcomes.
- [Bug fixes](BUG_FIXES.md) - two identified defects and their resolutions.

## Security notes

- Uploads are limited by size, extension, and JPEG/PNG magic bytes; they receive generated names rather than the client file name.
- Antiforgery validation is enabled for state-changing form actions.
- Production uses a generic error page so stack traces are not exposed to users.
- `.gitignore` excludes local secrets, build folders, published output, databases, and user uploads.
