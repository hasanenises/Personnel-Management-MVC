# Personnel Management MVC

**A practical workforce administration dashboard built with ASP.NET Core MVC and Entity Framework Core.**

[![Build and smoke test](https://github.com/hasanenises/Personnel-Management-MVC/actions/workflows/ci.yml/badge.svg)](https://github.com/hasanenises/Personnel-Management-MVC/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite)
![SQL Server](https://img.shields.io/badge/SQL%20Server-supported-CC2927)

A lightweight application for managing an internal personnel directory and department assignments, without mandatory SQL Server installation. The original MVC structure and database relationship are retained, with a modern responsive interface, validation, authentication and a reproducible local setup.

## Features

- **Overview:** live totals for employees, departments and cities, plus department distribution.
- **Personnel directory:** create, view, update and delete personnel; search by name or city; filter by department; paginate large directories.
- **Departments:** list, create, rename and inspect assigned personnel. Nonempty departments cannot be deleted, avoiding accidental cascading data loss.
- **Authentication:** cookie-based administrator login, ASP.NET Core Identity password hashing, request validation, rate-limited login and POST-only sign-out.
- **Persistence:** SQLite by default, with SQL Server as an optional provider. No database credentials are committed.
- **Verification:** repeatable smoke test against an actual running application with a temporary database.

## Quick start

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), Git, and any modern browser. No paid services or external database server are required.

```bash
git clone https://github.com/hasanenises/Personnel-Management-MVC.git
cd Personnel-Management-MVC
dotnet restore
```

Before the **first launch only**, choose an administrator password of 12–256 characters. Store it in development user secrets (which are not tracked by Git):

```bash
dotnet user-secrets set "Personnel:AdminPassword" "REPLACE_WITH_A_LONG_UNIQUE_PASSWORD" --project ProjeCore
dotnet run --project ProjeCore --launch-profile http
```

Open **http://localhost:5116** and sign in as `admin` with the password you chose. An empty database is created automatically in the project directory. First create a department and then add personnel.

After first launch, remove the bootstrap secret. The account is stored as an independently salted password hash in the database.

```bash
dotnet user-secrets remove "Personnel:AdminPassword" --project ProjeCore
```

To change the initial username, set `Personnel:AdminUsername` before the first launch. Changing bootstrap settings later does not modify an existing account. This project does not currently implement a public signup or password-recovery flow.

## Optional SQL Server

SQLite is the default and best option for trying the project quickly. To use SQL Server instead, configure the provider and the SQL Server connection string, using user secrets in development:

```bash
dotnet user-secrets set "Database:Provider" "SqlServer" --project ProjeCore
dotnet user-secrets set "ConnectionStrings:PersonnelSqlServer" "Server=.\\SQLEXPRESS;Database=BirimDb;Integrated Security=True;TrustServerCertificate=True" --project ProjeCore
dotnet run --project ProjeCore --launch-profile http
```

The example connection is for **local SQL Server Express only**. In a deployed environment use a trusted server certificate, a restricted database identity and HTTPS. The SQL Server migrations run on application startup.

### Upgrading the original SQL Server project

Back up the existing database before running the updated version. If you already use `BirimDb`, configure SQL Server as above rather than creating a new SQLite database. The new SQL Server migration widens the original plaintext-password column, adds a unique username constraint and replaces cascading department deletes with a restrictive foreign key. Original employee and department values remain intact. Existing administrator passwords are hashed on first application startup; they should then be changed through your administrator provisioning process because older backups may still contain plaintext. Duplicate usernames must be resolved beforehand. Database backups from the old version are sensitive.

The migration is intended for a forward upgrade. Restoring a protected backup is the supported rollback procedure; plaintext password restoration is deliberately unsupported. The original migrations remain in the repository.

## Configuration

| Key | Purpose |
|---|---|
| `Database:Provider` | `Sqlite` (default) or `SqlServer` |
| `ConnectionStrings:PersonnelSqlite` | Local SQLite path (default `personnel.db`) |
| `ConnectionStrings:PersonnelSqlServer` | Required for SQL Server mode |
| `Personnel:AdminUsername` | First administrator username (default `admin`) |
| `Personnel:AdminPassword` | Unique initial password, first launch only |

Environment variables use double underscores, e.g. `Personnel__AdminPassword`. Never commit real personnel databases or credentials. Development user secrets are not a production secrets management solution.

## Architecture

```text
ProjeCore/
├── Controllers/   # MVC endpoint and business flow
├── Models/        # Entity models, input and page view models
├── Services/      # Database initialization and password hashing
├── Migrations/    # SQL Server schema evolution
├── Views/         # Razor dashboard, directory, departments, login
├── wwwroot/       # Offline CSS, Bootstrap and frontend scripts
└── Program.cs     # DI, authentication, authorization and routing
tests/
└── smoke.py        # Live Kestrel/SQLite integration smoke test
.github/workflows/
└── ci.yml          # Automated build and integration checks
```

The database has three entities: `Admin` (credentials), `Birim` (department) and `Personel` (employee). A personnel record has exactly one department. A department can contain many records.

## Verification

Run the build and the integration smoke test from the repository root:

```bash
dotnet build ProjeCore.slnx -c Release
python3 tests/smoke.py
```

The test starts Kestrel on a temporary loopback port, uses a temporary SQLite database and exercises authentication, CSRF rejection, password hash storage, department/personnel CRUD, validation, search and filtering, safe deletion, persistence through restart and logout. It does not depend on personal records, application secrets, or a live SQL Server instance.

## Security and scope

This is a portfolio-oriented internal admin application, not a complete multi-tenant human resources information system. It uses server-side validation, password hashing, authentication fallback policy, anti-forgery tokens, a login rate limit and parameterized EF Core queries. Production hosting still requires a secure deployment, persistent data-protection keys, authorization review, access auditing, data retention policies and backups. SQL Server mode should be tested with your target database before deployment.

## Author

[hasanenises](https://github.com/hasanenises)
