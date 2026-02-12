namespace MatchDayHub.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using MatchDayHub.Domain.Entities;

/// <summary>
/// DbContext para MatchDayHub
/// Gestiona Matches, FootballPlayers y Products
/// </summary>
public class MatchDayHubDbContext : DbContext
{
    /// <summary>
    /// Tabla de Partidos
    /// </summary>
    public DbSet<Match> Matches { get; set; } = null!;

    /// <summary>
    /// Tabla de Jugadores
    /// </summary>
    public DbSet<FootballPlayer> FootballPlayers { get; set; } = null!;

    /// <summary>
    /// Tabla de Productos
    /// </summary>
    public DbSet<Product> Products { get; set; } = null!;

    public MatchDayHubDbContext(DbContextOptions<MatchDayHubDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Match
        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.HomeTeam)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.AwayTeam)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Stadium)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.Date)
                .IsRequired();

            entity.Property(e => e.HomeGoals)
                .IsRequired();

            entity.Property(e => e.AwayGoals)
                .IsRequired();
        });

        // Configuración de FootballPlayer
        modelBuilder.Entity<FootballPlayer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Position)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.ShirtNumber)
                .IsRequired();

            entity.Property(e => e.Popularity)
                .IsRequired();

            // Índice para búsquedas por nombre
            entity.HasIndex(e => e.Name);
        });

        // Configuración de Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Price)
                .IsRequired()
                .HasPrecision(10, 2);

            entity.Property(e => e.FootballPlayerId)
                .IsRequired();

            // Relación One-to-Many con FootballPlayer
            entity.HasOne(e => e.FootballPlayer)
                .WithMany()
                .HasForeignKey(e => e.FootballPlayerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índice para búsquedas por jugador
            entity.HasIndex(e => e.FootballPlayerId);
        });

        // Datos iniciales (seed)
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Inicializa la base de datos con datos de prueba
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Jugadores iniciales
        modelBuilder.Entity<FootballPlayer>().HasData(
            new FootballPlayer
            {
                Id = 1,
                Name = "Cristiano Ronaldo",
                ShirtNumber = 7,
                Position = "Forward",
                Popularity = 10
            },
            new FootballPlayer
            {
                Id = 2,
                Name = "Lionel Messi",
                ShirtNumber = 10,
                Position = "Forward",
                Popularity = 10
            },
            new FootballPlayer
            {
                Id = 3,
                Name = "Karim Benzema",
                ShirtNumber = 9,
                Position = "Forward",
                Popularity = 9
            },
            new FootballPlayer
            {
                Id = 4,
                Name = "Manuel Neuer",
                ShirtNumber = 1,
                Position = "Goalkeeper",
                Popularity = 8
            }
        );

        // Partidos iniciales
        modelBuilder.Entity<Match>().HasData(
            new Match
            {
                Id = 1,
                HomeTeam = "Real Madrid",
                AwayTeam = "Barcelona",
                Date = DateTime.UtcNow.AddDays(7),
                Stadium = "Santiago Bernabéu",
                HomeGoals = 0,
                AwayGoals = 0
            },
            new Match
            {
                Id = 2,
                HomeTeam = "Manchester United",
                AwayTeam = "Liverpool",
                Date = DateTime.UtcNow.AddDays(14),
                Stadium = "Old Trafford",
                HomeGoals = 0,
                AwayGoals = 0
            },
            new Match
            {
                Id = 3,
                HomeTeam = "Paris Saint-Germain",
                AwayTeam = "Bayern Munich",
                Date = DateTime.UtcNow.AddDays(21),
                Stadium = "Parc des Princes",
                HomeGoals = 0,
                AwayGoals = 0
            }
        );

        // Productos iniciales
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Camiseta Cristiano Ronaldo",
                Price = 99.99m,
                FootballPlayerId = 1
            },
            new Product
            {
                Id = 2,
                Name = "Botas Cristiano Ronaldo",
                Price = 149.99m,
                FootballPlayerId = 1
            },
            new Product
            {
                Id = 3,
                Name = "Camiseta Lionel Messi",
                Price = 89.99m,
                FootballPlayerId = 2
            },
            new Product
            {
                Id = 4,
                Name = "Camiseta Karim Benzema",
                Price = 79.99m,
                FootballPlayerId = 3
            },
            new Product
            {
                Id = 5,
                Name = "Guantes Manuel Neuer",
                Price = 59.99m,
                FootballPlayerId = 4
            }
        );
    }
}
