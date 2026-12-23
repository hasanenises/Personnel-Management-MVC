using Microsoft.EntityFrameworkCore;

namespace ProjeCore.Models;

public class Context(DbContextOptions<Context> options) : DbContext(options)
{
    public DbSet<Birim> Birims => Set<Birim>();
    public DbSet<Personel> Personels => Set<Personel>();
    public DbSet<Admin> Admins => Set<Admin>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Personel>()
            .HasOne(p => p.Birim).WithMany(b => b.Personels)
            .HasForeignKey(p => p.BirimID).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Admin>().HasIndex(a => a.Username).IsUnique();
    }
}
