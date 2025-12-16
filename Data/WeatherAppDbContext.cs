using Microsoft.EntityFrameworkCore;
using WeatherApp.Models;

namespace WeatherApp.Data;

public class WeatherAppDbContext : DbContext
{
    public DbSet<FavoriteCity> FavoriteCities { get; set; }

    public DbSet<WeatherHistory> WeatherHistories { get; set; }

    private const string ConnectionString = 
        "Server=(localdb)\\mssqllocaldb;Database=WeatherAppDb;Trusted_Connection=true;";

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FavoriteCity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CityName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.CityName).IsUnique();
        });

        modelBuilder.Entity<WeatherHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CityName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(50);
        });
    }
}
