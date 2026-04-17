using System.IO;
using Microsoft.EntityFrameworkCore;
using JimManagement.Models;

namespace JimManagement.Data;

public class AppDbContext : DbContext
{
    public DbSet<Jim> Jims { get; set; }
    public DbSet<Fee> Fees { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<JimPlan> JimPlans { get; set; }
    public DbSet<Attendance> Attendances { get; set; }

    private readonly string _dbPath;

    public AppDbContext()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(appDataPath, "JimManagement");
        Directory.CreateDirectory(appFolder);
        _dbPath = Path.Combine(appFolder, "jimdb.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Jim>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(500);
        });

        modelBuilder.Entity<Fee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<JimPlan>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.Id);
        });
    }
}