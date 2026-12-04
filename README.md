# Personnel Management MVC

**A Personnel and Department Management Web Application built with ASP.NET Core MVC and Entity Framework Core.**

Personnel Management MVC is a web-based application designed to manage employee records and organizational departments. It demonstrates the use of the MVC architectural pattern, relational database relationships, CRUD operations, and cookie-based authentication.

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=flat-square&logo=dotnet)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver)

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Database Model](#database-model)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Security Considerations](#security-considerations)
- [Future Improvements](#future-improvements)
- [Author](#author)

## Overview

The application provides an administrative interface for managing personnel and departments.

It uses ASP.NET Core MVC to organize application responsibilities into Models, Views, and Controllers. Entity Framework Core handles database operations and relationships, while cookie authentication protects application routes.

The project focuses on practical implementation of core web development concepts using the .NET ecosystem.

## Features

### Personnel Management

- View personnel records.
- Add new personnel.
- Update existing personnel information.
- Delete personnel records.
- Associate personnel with departments.
- Display the department associated with each employee.

### Department Management

- View department records.
- Create new departments.
- Update department information.
- Delete departments.
- Display department details.
- List personnel belonging to a department.

### Authentication

- Administrator login page.
- Cookie-based authentication.
- Claims-based user identity.
- Authentication required for protected application routes.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Development platform |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core 10 | Object-relational mapping |
| Microsoft SQL Server | Relational database |
| Razor Views | Server-side UI rendering |
| Cookie Authentication | Authentication mechanism |
| Git & GitHub | Version control and source code hosting |

## Architecture

The project follows the Model-View-Controller (MVC) architectural pattern.

| Component | Responsibility |
|---|---|
| Models | Application entities and data relationships |
| Views | User interface and Razor pages |
| Controllers | Request handling and application operations |
| Migrations | Database schema versioning |
| Program.cs | Application configuration and middleware pipeline |

## Database Model

The application contains three main entities:

**Admin**
- AdminID
- Username
- Password

**Personel**
- PersonelID
- Ad
- Soyad
- City
- BirimID

**Birim**
- BirimID
- BirimAd
- Personels

### Entity Relationships

- A department can be associated with multiple personnel records.
- Each personnel record contains a department reference.
- Administrator records are used by the login mechanism.

Entity Framework Core manages database access and the relationships between these entities.

## Project Structure

```text
Personnel-Management-MVC/
│
├── ProjeCore/
│   │
│   ├── Controllers/
│   │   ├── BirimController.cs
│   │   ├── HomeController.cs
│   │   ├── LoginController.cs
│   │   └── PersonelimController.cs
│   │
│   ├── Models/
│   │   ├── Admin.cs
│   │   ├── Birim.cs
│   │   ├── Context.cs
│   │   ├── ErrorViewModel.cs
│   │   └── Personel.cs
│   │
│   ├── Views/
│   │   ├── Birim/
│   │   ├── Home/
│   │   ├── Login/
│   │   ├── Personelim/
│   │   └── Shared/
│   │
│   ├── Migrations/
│   ├── wwwroot/
│   ├── Program.cs
│   └── ProjeCore.csproj
│
└── ProjeCore.slnx
```

## Getting Started

### Prerequisites

Before running the application, make sure you have:

- .NET 10 SDK
- Microsoft SQL Server or SQL Server Express
- Entity Framework Core CLI
- A compatible IDE such as Visual Studio

### 1. Clone the Repository

```bash
git clone https://github.com/hasanenises/Personnel-Management-MVC.git
```

### 2. Navigate to the Project Directory

```bash
cd Personnel-Management-MVC
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Install Entity Framework Core CLI

If it is not already installed:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Configure the Database

Update the SQL Server connection string in:

`ProjeCore/Models/Context.cs`

Make sure your SQL Server instance is running and accessible.

### 6. Apply Database Migrations

```bash
dotnet ef database update --project ProjeCore
```

### 7. Run the Application

```bash
dotnet run --project ProjeCore
```

The application will display its local URL in the terminal. Open that URL in your browser.

## Configuration

The current database configuration uses:

- SQL Server Express
- Database name: `BirimDb`
- Windows Integrated Security

You may need to modify the connection string to match your local SQL Server installation.

The application requires administrator data in the `Admins` database table for login.

No default administrator credentials are provided in this repository.

## Security Considerations

This project is a learning and development project. Its current authentication implementation should not be considered production-ready.

Recommended security improvements include:

- Hash passwords instead of storing them as plain text.
- Use secure configuration for database credentials.
- Add server-side input validation.
- Use appropriate HTTP methods and anti-forgery protection for data-changing operations.
- Review authorization rules before production deployment.
- Enforce HTTPS in production.

## Future Improvements

Potential areas for further development:

- ASP.NET Core Identity integration.
- Role-based authorization.
- Search and filtering functionality.
- Pagination for personnel records.
- Dashboard statistics.
- Improved validation and error handling.
- Dependency injection for database context management.
- Responsive user interface enhancements.

## Author

**GitHub:** [hasanenises](https://github.com/hasanenises)

**Repository:** [Personnel-Management-MVC](https://github.com/hasanenises/Personnel-Management-MVC)

---

*Developed as an ASP.NET Core MVC project to demonstrate personnel management, database operations, and authentication concepts.*
