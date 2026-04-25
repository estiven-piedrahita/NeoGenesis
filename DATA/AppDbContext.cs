using Microsoft.EntityFrameworkCore;
using NeoGenesis.MODELS;

namespace NeoGenesis.DATA;

public class AppDbContext : DbContext
{
    public DbSet<Dinosaurio> Dinosaurios { get; set; }
    public DbSet<TipoDinosaurio> TipoDinosaurios { get; set; }
    public DbSet<Sector> Sectores { get; set; }
    public DbSet<Zona> Zonas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

        options.UseMySql(
            connectionString,
            ServerVersion.AutoDetect(connectionString)
        );
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        // RELACIÓN DINOSAURIO → TIPO
        modelBuilder.Entity<Dinosaurio>()
            .HasOne(d => d.TipoDinosaurio)
            .WithMany(t => t.Dinosaurios)
            .HasForeignKey(d => d.TipoDinosaurioId)
            .OnDelete(DeleteBehavior.Restrict);

        //  RELACIÓN DINOSAURIO → SECTOR
        modelBuilder.Entity<Dinosaurio>()
            .HasOne(d => d.Sector)
            .WithMany(s => s.Dinosaurios)
            .HasForeignKey(d => d.SectorId)
            .OnDelete(DeleteBehavior.Restrict);

        // RELACIÓN SECTOR → ZONA
        modelBuilder.Entity<Sector>()
            .HasOne(s => s.Zona)
            .WithMany(z => z.Sectores)
            .HasForeignKey(s => s.ZonaId)
            .OnDelete(DeleteBehavior.Restrict);

        // ÍNDICES ÚNICOS
        modelBuilder.Entity<Dinosaurio>()
            .HasIndex(d => d.IdEspecimen)
            .IsUnique();

        modelBuilder.Entity<Dinosaurio>()
            .HasIndex(d => d.IdLaboratorio)
            .IsUnique();
        
        modelBuilder.Entity<TipoDinosaurio>().HasData(
            new TipoDinosaurio { Id = 1, Nombre = "Carnívoro" },
            new TipoDinosaurio { Id = 2, Nombre = "Herbívoro" },
            new TipoDinosaurio { Id = 3, Nombre = "Agresivo" },
            new TipoDinosaurio { Id = 4, Nombre = "Pasivo" },
            new TipoDinosaurio { Id = 5, Nombre = "Terrestre" },
            new TipoDinosaurio { Id = 6, Nombre = "Acuático" },
            new TipoDinosaurio { Id = 7, Nombre = "Aéreo" }
        );
        
        modelBuilder.Entity<Zona>().HasData(
            new Zona { Id = 1, Nombre = "Norte" },
            new Zona { Id = 2, Nombre = "Sur" },
            new Zona { Id = 3, Nombre = "Oriente" },
            new Zona { Id = 4, Nombre = "Occidente" }
        );
        
        modelBuilder.Entity<Sector>().HasData(
            new Sector { Id = 1, Nombre = "Pachely", ZonaId = 1 },
            new Sector { Id = 2, Nombre = "Parque de bello", ZonaId = 1 },
            new Sector { Id = 3, Nombre = "Niquia", ZonaId = 1 },

            new Sector { Id = 4, Nombre = "Sabaneta", ZonaId = 2 },
            new Sector { Id = 5, Nombre = "Itagüi", ZonaId = 2 },
            new Sector { Id = 6, Nombre = "Envigado", ZonaId = 2 },

            new Sector { Id = 7, Nombre = "Las palmas", ZonaId = 3 },
            new Sector { Id = 8, Nombre = "Alto de las palmas", ZonaId = 3 },
            new Sector { Id = 9, Nombre = "Rionegro", ZonaId = 3 },

            new Sector { Id = 10, Nombre = "El tunel", ZonaId = 4 },
            new Sector { Id = 11, Nombre = "Santa Fe", ZonaId = 4 },
            new Sector { Id = 12, Nombre = "San cristobal", ZonaId = 4 }
        );
    }
}
