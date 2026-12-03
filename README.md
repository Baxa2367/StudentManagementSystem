# Student Management System

A web-based student management system built with ASP.NET Core MVC
and ASP.NET Core Identity.
'http://student-management-db.runasp.net/'

## Technologies

- C#
- ASP.NET Core MVC
- .NET 8
- Entity Framework Core
- ASP.NET Core Identity
- SQLite
- Bootstrap 5

## Features

- User registration and authentication
- Role-based authorization
- Admin and Student roles
- Student management
- Student profile management
- Account blocking and unlocking
- Admin dashboard
- Activity audit log
- CSV export
- Secure password hashing
- Anti-forgery protection

## Roles

### Administrator
- View dashboard statistics
- View all students
- Edit student information
- Block and unlock accounts
- Delete student accounts
- View administrator activity
- Export student records

### Student
- Register and log in
- View student information
- Access the student list

## Installation

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Configure the database connection.
5. Apply Entity Framework migrations.
6. Configure the administrator account using User Secrets.
7. Run the application.

## Security

Passwords are managed by ASP.NET Core Identity.
Sensitive configuration values must not be committed to GitHub.

## Author

Student project — Student Management System.
