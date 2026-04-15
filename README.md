# Student Management System - Web API

This is an enterprise-grade RESTful API built with **ASP.NET Core (.NET 8)** for managing students. It features a highly secure authentication system and follows Clean Architecture.

##  Key Features
* **Clean Architecture:** Separation of concerns using Controllers, Services, and Repositories.
* **Secure Authentication:** JSON Web Token (JWT) implementation.
* **Password Hashing:** Industry-standard **BCrypt** hashing (passwords are never stored in plain text).
* **Global Error Handling:** Custom Exception Middleware for graceful API failure responses (No 500 crashes on bad logins).
* **CORS Configured:** Ready to consume via an Angular frontend.
* **Entity Framework Core:** Code-First approach with SQL Server.

## 🛠️ Tech Stack
* **Framework:** .NET 8 Web API
* **Database:** SQL Server
* **ORM:** Entity Framework Core
* **Security:** BCrypt.Net-Next, Microsoft.AspNetCore.Authentication.JwtBearer

---

## ⚙️ Setup Instructions

Follow these steps to run the API on your local machine:

### 1.Technologies
* .NET 8 
* SQL Server (Express or Developer edition)
* Visual Studio 2022 

### 2. Configure the Database Connection
Open `appsettings.json` and update the `WebApiDBConnection` string to match your local SQL Server instance.

```json
"ConnectionStrings": {
  "WebApiDBConnection": "Data Source=YOUR_SERVER_NAME; Initial Catalog=ZestStudentDb; Integrated Security=True; TrustServerCertificate=True"
}
```


3. Apply Entity Framework Migrations
Open the Package Manager Console in Visual Studio and run the following command to create the database and tables:

add migration
Update-Database

4. Run the Application
Press F5 in Visual Studio to launch the API. It will automatically open the Swagger UI in your browser.

🔒 How to Test Authentication (Swagger)
The /api/Students endpoints are locked behind a [Authorize] attribute. To access them, follow this flow:


--Go to POST /api/Auth/register-temp

Send the following JSON payload:
```
JSON
{
  "username": "SuperAdmin",
  "password": "Admin@123"
}
```
Step 2: Log In & Get Token


use postman for the token testing

Go to POST /api/Auth/login

Send the exact same credentials.

Copy the token string from the response
