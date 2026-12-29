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

Follow the [local setup guide](docs/LOCAL-SETUP.md) to start the application. Open [http://localhost:5116](http://localhost:5116) in your browser once it is running, sign in and create a department before adding personnel.

The default setup uses a local database and needs no paid services or external database server. SQL Server is optional.

## Scope

Designed as an internal personnel directory rather than a complete HR platform. Production use requires appropriate access controls and data protection.

## Author

[hasanenises](https://github.com/hasanenises)

## Technologies

C#, ASP.NET Core MVC, Entity Framework Core, SQLite, SQL Server.
