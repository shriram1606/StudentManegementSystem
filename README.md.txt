# Student Management System - Full Stack Developer Assignment

This project is built using **ASP.NET Core Web API** and **SQL Server** as part of the technical assignment for Zest India IT Pvt Ltd.

## 🚀 Features
- **CRUD Operations:** Complete management of student records (Get, Add, Update, Delete).
- **JWT Authentication:** Secured API endpoints using JSON Web Tokens.
- **Layered Architecture:** Implemented using Controller, Service, and Repository patterns.
- **Global Exception Handling:** Custom middleware to handle errors globally.
- **Logging:** Structured logging implemented using **Serilog**.
- **API Documentation:** Interactive documentation using **Swagger UI**.

## 🛠️ Tech Stack
- **Backend:** .NET 8.0 Core Web API
- **Database:** SQL Server
- **ORM:** Entity Framework Core (Code First)
- **Security:** JWT (JSON Web Token)
- **Logging:** Serilog

## ⚙️ Setup Instructions
1. **Clone the project** from GitHub.
2. Open the solution in Visual Studio.
3. Open `appsettings.json` and update the **ConnectionStrings** with your local SQL Server details.
4. Open **Package Manager Console** and run the following command:

update database

5. Press **F5** to run the application.

## 🔐 Credentials for Testing (JWT)
To access the Student APIs, first use the **Auth/login** endpoint to get a token:
- **Username:** `admin`
- **Password:** `password123`

Copy the generated token, click the **Authorize** button in Swagger, type `Bearer <token>`, and click Authorize.

## 📁 Database Script
I have included the SQL Script (`StudentDB_Script.sql`) in the root folder for easy database setup.