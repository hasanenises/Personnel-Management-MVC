# Personnel Management MVC

A web-based personnel and department management system built with **ASP.NET Core MVC** and **Entity Framework Core**. This project provides an administrative interface for managing employee records, organizational departments, and related data through a structured MVC architecture.

\<p align="center">   \<img src="[https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge\&logo=csharp\&logoColor=white)" alt="C#" />   \<img src="[https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)" alt=".NET 10" />   \<img src="[https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)" alt="ASP.NET Core MVC" />   \<img src="[https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)" alt="Entity Framework Core" />   \<img src="[https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge\&logo=microsoftsqlserver\&logoColor=white)" alt="SQL Server" /> \</p>

---

## Overview

Personnel Management MVC is designed to simplify employee and department administration.

The application follows the Model-View-Controller (MVC) architectural pattern and uses Entity Framework Core for database operations. Administrators can manage personnel records, organize departments, and access protected application pages through a cookie-based authentication system.

## Features

### Personnel Management

- Display personnel records.
- Add new personnel.
- Update existing personnel information.
- Delete personnel records.
- Assign personnel to departments.

### Department Management

- Display department records.
- Create new departments.
- Update department information.
- Delete departments.
- View department details and associated personnel.

### Authentication and Authorization

- Administrator login functionality.
- Cookie-based authentication.
- Protected application routes.
- Authentication-based access control.

## Technology Stack

| Technology               | Description                  |
| ------------------------ | ---------------------------- |
| C#                       | Primary programming language |
| ASP.NET Core MVC         | Web application framework    |
| .NET 10                  | Application platform         |
| Entity Framework Core 10 | Object-relational mapping    |
| Microsoft SQL Server     | Relational database          |
| Razor Views              | Server-side user interface   |
| Cookie Authentication    | Authentication mechanism     |

## Architecture

The application follows the MVC design pattern:

- **Models:** Represent application entities and database relationships.
- **Views:** Provide the user interface using Razor.
- **Controllers:** Handle incoming requests and application operations.
- **Migrations:** Track database schema changes.

## Project Structure

```text
Personnel-Management-MVC/
│
├── ProjeCore/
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

Make sure the following tools are installed:

- .NET 10 SDK
- Microsoft SQL Server or SQL Server Express
- Visual Studio 2022 or a compatible development environment
- Entity Framework Core CLI

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/hasanenises/Personnel-Management-MVC.git
```

**2. Navigate to the project directory**

```bash
cd Personnel-Management-MVC
```

**3. Configure the database connection**

Open `ProjeCore/Models/Context.cs` and configure the SQL Server connection string to match your local database environment.

**4. Restore NuGet packages**

```bash
dotnet restore
```

**5. Install Entity Framework Core CLI if necessary**

```bash
dotnet tool install --global dotnet-ef
```

**6. Apply database migrations**

```bash
dotnet ef database update --project ProjeCore
```

**7. Run the application**

```bash
dotnet run --project ProjeCore
```

The application will display its local development URL in the terminal.

## Database Design

The project uses Microsoft SQL Server as its relational database and Entity Framework Core for data access.

The main entities include:

- **Personel:** Stores employee information.
- **Birim:** Represents organizational departments.
- **Admin:** Stores administrator account information.

Personnel and department entities are connected through a relationship managed by Entity Framework Core.

## Security Considerations

The current authentication implementation is intended for development and educational purposes.

Before deploying the application to a production environment, the following improvements are recommended:

- Store passwords using a secure password-hashing mechanism.
- Use secure credential validation.
- Protect sensitive configuration values.
- Apply appropriate authorization rules.
- Use HTTPS in production.

## Learning Objectives

This project demonstrates practical experience with:

- ASP.NET Core MVC development.
- CRUD operations.
- Entity Framework Core.
- SQL Server integration.
- Relational database design.
- MVC application architecture.
- Cookie-based authentication.
- Razor view development.

## Future Improvements

Potential enhancements include:

- Role-based authorization.
- Search and filtering.
- Pagination.
- Data validation improvements.
- Dashboard statistics.
- Enhanced user interface.
- Secure password management.

## Developer

**Alhasan Enis**

GitHub: [@hasanenises](https://github.com/hasanenises)

---

\<p align="center">
&#x20; If you find this project interesting, feel free to explore the repository and leave a ⭐.
\</p>
