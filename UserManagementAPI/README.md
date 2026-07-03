# User Management API

## Project Overview

User Management API is a RESTful Web API developed using ASP.NET Core and Entity Framework Core. It provides CRUD (Create, Read, Update, Delete) operations for managing user information. SQL Server is used as the database, and Swagger is integrated for API documentation and testing.

---

## Technologies Used

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- Swagger (OpenAPI)
- Visual Studio 2022
- Git & GitHub

---

## Prerequisites

Before running the project, ensure you have the following installed:

- .NET 10 SDK
- SQL Server / SQL Server Express
- Visual Studio 2022
- Git

---

## Database Setup

Update the connection string in `appsettings.json` with your SQL Server instance.

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=UserManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

## Steps to Run the Application

1. Clone the repository.
2. Open the project in Visual Studio.
3. Restore the NuGet packages.
4. Update the database connection string in `appsettings.json`.
5. Apply Entity Framework migrations.
6. Run the project.
7. Open Swagger using the URL below.

---

## Entity Framework Migration Commands

Using Package Manager Console:

```powershell
Add-Migration InitialMigration
Update-Database
```

Or using the .NET CLI:

```bash
dotnet ef migrations add InitialMigration
dotnet ef database update
```

---

## Swagger URL

After running the application, open:

```
https://localhost:7174/swagger
```

> Replace **7174** with your application's HTTPS port if it is different.