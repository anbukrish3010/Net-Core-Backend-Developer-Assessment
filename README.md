Net Core Backend Developer Assesment

OVERVIEW
--------
This project was developed using ASP.NET Core MVC and Entity Framework Core.

The application provides REST API endpoints for managing books and includes JWT Authentication, Repository Pattern, Service Layer, Command Pattern, Dependency Injection, AutoMapper and log4net logging.

TECHNOLOGIES USED
-----------------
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

DATABASE SETUP
--------------
1. Install the required NuGet packages.

Using Package Manager Console:

1.Install-Package Microsoft.EntityFrameworkCore
2.Install-Package Microsoft.EntityFrameworkCore.SqlServer
3.Install-Package Microsoft.EntityFrameworkCore.Tools
4.Install-Package AutoMapper
5.Install-Package Microsoft.Extensions.Logging.Log4Net.AspNetCore
6.Install-Package Microsoft.AspNetCore.Authentication.JwtBearer

2. Update the connection string in appsettings.json.

3. Run migrations:

Add-Migration InitialCreate

Update-Database

This will create the database, tables and seed data.

4. Execute the following SQL scripts:

USP_GetBooksByPublisher.sql

USP_GetBooksByAuthor.sql

AUTHENTICATION
--------------
JWT Authentication has been implemented.

Login Endpoint:

POST /api/auth/login

Sample Credentials:

Username: admin
Password: admin123

Generate a JWT token using the login endpoint.

Include the token in requests:

Authorization: Bearer {token}

API ENDPOINTS
-------------
GET  /api/books/publisher-sort

GET  /api/books/author-sort

GET  /api/books/publisher-sort-sp

GET  /api/books/author-sort-sp

GET  /api/books/total-price

POST /api/books/bulk-insert

FEATURES IMPLEMENTED
--------------------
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

TEST DATA
---------
Sample books are seeded automatically using Entity Framework Core HasData().

AUTHOR
------
.NET Backend Developer Assessment Submission
