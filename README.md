# MVC Project

An ASP.NET Core MVC application for managing employees, departments, users, and roles.

## Technology and architecture

- .NET 8 and ASP.NET Core MVC
- ASP.NET Core Identity for accounts and roles
- Entity Framework Core with SQL Server
- A three-project solution:
  - `Demo.Presentation` — MVC controllers, views, and application startup
  - `Demo.BusinessLogic` — services, DTOs, and mappings
  - `Demo.DataAccess` — entities, repositories, database context, and EF Core migrations

## Features

- **Employees:** Create, view, update, and delete employee records; search by name; associate employees with departments; and upload employee images (PNG/JPG/JPEG, up to 2 MB). Employee deletion uses soft deletion.
- **Departments:** Create, view, update, and delete departments.
- **Accounts:** Register, log in, log out, sign in with Google, and request a password reset by email.
- **Users and roles:** View and update user records, manage roles, and assign users to roles.

Role management is implemented, but the user and role management controllers do not currently apply authorization attributes. Roles therefore should not be assumed to restrict access to those actions.

## Requirements

- .NET 8 SDK
- SQL Server
- Google OAuth client credentials for Google sign-in

## Configure and run

1. Configure `ConnectionStrings:DefaultConnectionString` with a SQL Server connection string.
2. For Google sign-in, configure `Authentication:Google:ClientId` and `Authentication:Google:ClientSecret`.
3. Apply the included EF Core migrations from the solution directory:

   ```sh
   dotnet ef database update --project Demo.DataAccess --startup-project Demo.Presentation
   ```

4. Start the web application:

   ```sh
   dotnet run --project Demo.Presentation
   ```

The application starts on the account registration page. Password-reset email delivery is implemented in `Demo.BusinessLogic/Services/EmailSender/EmailSender.cs`; review its SMTP configuration before using that feature or deploying the application.