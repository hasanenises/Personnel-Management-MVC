# Personnel Management MVC

**Keep your personnel directory and department assignments organized in one place.**

Personnel Management provides a simple internal administration dashboard for managing employee records, departments and assignments.

**Technology:** C# · ASP.NET Core MVC · Entity Framework Core · SQLite / SQL Server

## What you can do

- View employee, department and city totals from the dashboard.
- Add, edit and remove employee records.
- Search by name or city and filter by department.
- Create, rename and review departments and their assigned personnel.
- Protect personnel records by preventing deletion of departments that still contain employees.
- Access the dashboard through an administrator account.

## Getting started

**[Download the Windows package](https://github.com/hasanenises/Personnel-Management-MVC/releases/latest/download/Personnel-Management-Windows-x64.zip)**

1. Install the free [ASP.NET Core 10 Runtime (Windows x64)](https://dotnet.microsoft.com/download/dotnet/10.0) if it is not already installed.
2. Extract the complete ZIP to a writable folder and double-click **BASLAT.exe**.
3. Choose your administrator password on first use. The workspace opens in your browser automatically.
4. Create a department before adding personnel. Keep the small launcher window open until you finish.

The Windows package keeps its own local database and needs no paid services or external database server. For source use or optional SQL Server configuration, see the [local setup guide](docs/LOCAL-SETUP.md).

## Scope

Designed as an internal personnel directory rather than a complete HR platform. Production use requires appropriate access controls and data protection.

## Author

[hasanenises](https://github.com/hasanenises)

## Technologies

C#, ASP.NET Core MVC, Entity Framework Core, SQLite, SQL Server.
