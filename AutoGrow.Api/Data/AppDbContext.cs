using Microsoft.EntityFrameworkCore;
using AutoGrow.Api.Models;

namespace AutoGrow.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Sensor> Sensor { get; set; }
    public DbSet<PlantPhase> PlantPhase { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlantPhase>().HasData(
            new PlantPhase { Id = 1, Nome = "Plântula",   VpdMin = 0.4, VpdMax = 0.8, Ativa = false },
            new PlantPhase { Id = 2, Nome = "Vegetativo", VpdMin = 0.8, VpdMax = 1.2, Ativa = true,
                             AtivadaEm = new DateTime(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc) },
            new PlantPhase { Id = 3, Nome = "Floração",   VpdMin = 1.2, VpdMax = 1.6, Ativa = false }
        );
    }
}