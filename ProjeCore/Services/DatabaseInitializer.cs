using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjeCore.Models;

namespace ProjeCore.Services;

public static class DatabaseInitializer
{
    private const string Prefix = "identity:";

    public static string Hash(IPasswordHasher<Admin> hasher, Admin admin, string password) =>
        Prefix + hasher.HashPassword(admin, password);

    public static PasswordVerificationResult Verify(IPasswordHasher<Admin> hasher, Admin admin, string password)
    {
        if (!admin.PasswordHash.StartsWith(Prefix, StringComparison.Ordinal))
            return PasswordVerificationResult.Failed;
        try { return hasher.VerifyHashedPassword(admin, admin.PasswordHash[Prefix.Length..], password); }
        catch (FormatException) { return PasswordVerificationResult.Failed; }
    }

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<Context>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Admin>>();

        if (context.Database.IsSqlServer()) await context.Database.MigrateAsync();
        else await context.Database.EnsureCreatedAsync();

        // SQL Server's original schema allowed plaintext passwords up to 10 characters.
        // Upgrade those rows once, before serving any requests; never authenticate plaintext.
        var admins = await context.Admins.ToListAsync();
        foreach (var admin in admins.Where(a => !a.PasswordHash.StartsWith(Prefix, StringComparison.Ordinal) || a.PasswordHash.Length <= 10))
        {
            if (!context.Database.IsSqlServer() || admin.PasswordHash.Length > 10)
                throw new InvalidOperationException("Unrecognized administrator credential format. Check the protected database backup.");
            admin.PasswordHash = Hash(hasher, admin, admin.PasswordHash);
        }

        if (admins.Count == 0)
        {
            var username = config["Personnel:AdminUsername"]?.Trim() ?? "admin";
            var password = config["Personnel:AdminPassword"];
            if (username.Length is < 1 or > 30 || password is null || password.Length is < 12 or > 256)
                throw new InvalidOperationException("Set Personnel__AdminPassword (12–256 characters) and optionally Personnel__AdminUsername (1–30) before the first run.");
            var admin = new Admin { Username = username };
            admin.PasswordHash = Hash(hasher, admin, password);
            context.Admins.Add(admin);
        }
        await context.SaveChangesAsync();
    }
}
