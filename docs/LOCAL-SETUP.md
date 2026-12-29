# Run Personnel Management locally

## Quick start

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and download or clone the repository. A modern browser is sufficient for using the application; SQL Server is not required for the default SQLite mode.

From the repository directory, run:

```bash
dotnet restore
dotnet user-secrets set "Personnel:AdminPassword" "REPLACE_WITH_A_LONG_UNIQUE_PASSWORD" --project ProjeCore
dotnet run --project ProjeCore --launch-profile http
```

For the first launch, choose your own unique administrator password (12–256 characters). Open **http://localhost:5116** and sign in as `admin` with the password you chose. An empty local database is created automatically. Create a department first, then add personnel.

After the first launch, remove the bootstrap secret:

```bash
dotnet user-secrets remove "Personnel:AdminPassword" --project ProjeCore
```

Set `Personnel:AdminUsername` before the first launch if you want a different username. Changing bootstrap settings later does not modify an existing account. Public signup and password recovery are not available.

## Optional SQL Server

SQLite is the default. If you need SQL Server instead, use development user secrets to choose the provider and your connection string:

```bash
dotnet user-secrets set "Database:Provider" "SqlServer" --project ProjeCore
dotnet user-secrets set "ConnectionStrings:PersonnelSqlServer" "Server=.\\SQLEXPRESS;Database=BirimDb;Integrated Security=True;TrustServerCertificate=True" --project ProjeCore
dotnet run --project ProjeCore --launch-profile http
```

The example is for local SQL Server Express only. Use a trusted server certificate, restricted database identity and HTTPS in a deployed environment. SQL Server migrations run at startup.

### Existing SQL Server installations

Back up the existing database before running the updated version. If you already use `BirimDb`, configure SQL Server as above instead of creating a new SQLite database. The migration widens the original password column, adds a unique username constraint and prevents deletion of departments that contain personnel. Original employee and department values remain intact.

Existing administrator passwords are hashed at first application startup. Change them through your administrator provisioning process; older backups may still contain plaintext credentials. Resolve duplicate usernames before migration. For rollback, restore a protected backup; returning to plaintext password storage is unsupported.

## Configuration

| Key | Purpose |
| --- | --- |
| `Database:Provider` | `Sqlite` (default) or `SqlServer` |
| `ConnectionStrings:PersonnelSqlite` | Local SQLite path (default `personnel.db`) |
| `ConnectionStrings:PersonnelSqlServer` | Required for SQL Server mode |
| `Personnel:AdminUsername` | First administrator username (default `admin`) |
| `Personnel:AdminPassword` | Unique initial password, first launch only |

Environment variables use double underscores, e.g. `Personnel__AdminPassword`. Never commit real personnel databases or credentials. Development user secrets are not a production secrets management solution.

Production hosting needs appropriate authorization, access auditing, data retention, backups, secure deployment and persistent data-protection keys.
