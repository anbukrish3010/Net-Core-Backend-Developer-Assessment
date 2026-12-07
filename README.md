# Net Core Backend Developer Assessment

## Overview

This project was developed using ASP.NET Core MVC and Entity Framework Core.

The application provides REST API endpoints for managing books and includes JWT Authentication, Repository Pattern, Service Layer, Command Pattern, Dependency Injection, AutoMapper and log4net logging.

## Technologies Used

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- AutoMapper
- JWT Authentication
- log4net
- Repository Pattern
- Service Pattern
- Command Pattern
- Dependency Injection
- Async/Await

## Database Setup

### 1. Install the required NuGet packages

**Using Package Manager Console:**

```powershell
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package AutoMapper
Install-Package Microsoft.Extensions.Logging.Log4Net.AspNetCore
Install-Package Microsoft.AspNetCore.Authentication.JwtBearerInstall-Package Microsoft.AspNetCore.Authentication.JwtBearer
```

### 2. Update the connection string

Update the connection string in `appsettings.json`.

### 3. Run migrations

```powershell
Add-Migration InitialCreate
Update-Database
```

This will create the database, tables and seed data.

### 4. Execute the SQL scripts

- `USP_GetBooksByPublisher.sql`
- `USP_GetBooksByAuthor.sql`

## Authentication

JWT Authentication has been implemented.

**Login Endpoint:**

```
POST /api/auth/login
```

**Sample Credentials:**

- Username: `admin`
- Password: `admin123`

Generate a JWT token using the login endpoint, then include it in requests:

```
Authorization: Bearer {token}
```

## API Endpoints

| Method | Endpoint                          |
|--------|-----------------------------------|
| GET    | `/api/books/publisher-sort`       |
| GET    | `/api/books/author-sort`          |
| GET    | `/api/books/publisher-sort-sp`    |
| GET    | `/api/books/author-sort-sp`       |
| GET    | `/api/books/total-price`          |
| POST   | `/api/books/bulk-insert`          |

## Features Implemented

- Repository Pattern
- Service Layer
- Command Pattern
- Dependency Injection
- Entity Framework Core
- AutoMapper
- JWT Authentication
- log4net Logging
- Stored Procedures
- Async/Await
- Seed Data
- MLA Citation Generation
- Chicago Citation Generation

## Test Data

Sample books are seeded automatically using Entity Framework Core `HasData()`.

## Author

.NET Backend Developer Assessment Submission
