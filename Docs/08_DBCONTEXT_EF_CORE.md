# ??? Entity Framework Core DbContext - MatchDayHub

Guía completa del DbContext con base de datos en memoria.

## ?? Resumen

Se ha implementado un **DbContext completo** usando **Entity Framework Core 10.0** con una **base de datos en memoria** para desarrollo y testing.

---

## ??? Estructura

### Ubicación

```
Infrastructure/Data/
??? MatchDayHubDbContext.cs          ? El DbContext principal
?
Persistence/
??? EfCoreMatchRepository.cs         ? Repositorio EF Core para Matches
??? EfCoreFootballPlayerRepository.cs ? Repositorio EF Core para Players
??? EfCoreProductRepository.cs       ? Repositorio EF Core para Products
```

---

## ?? Paquetes Instalados

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="10.0.0" />
</ItemGroup>
```

---

## ??? MatchDayHubDbContext

### Propiedades

```csharp
public class MatchDayHubDbContext : DbContext
{
    public DbSet<Match> Matches { get; set; }
    public DbSet<FootballPlayer> FootballPlayers { get; set; }
    public DbSet<Product> Products { get; set; }
}
```

### Características

? **3 DbSets principales**:
- `Matches` - Tabla de partidos
- `FootballPlayers` - Tabla de jugadores
- `Products` - Tabla de productos

? **Configuración en OnModelCreating**:
- Validaciones (Required, MaxLength)
- Relaciones (Foreign Keys)
- Índices (para búsquedas)
- Seed Data (datos iniciales)

---

## ?? Configuración de Entidades

### Match

```csharp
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
```

**Tabla**: `Matches`

| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Auto |
| HomeTeam | string | Required, Max(100) |
| AwayTeam | string | Required, Max(100) |
| Stadium | string | Required, Max(150) |
| Date | DateTime | Required |
| HomeGoals | int | Required |
| AwayGoals | int | Required |

---

### FootballPlayer

```csharp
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

entity.HasIndex(e => e.Name);  // Índice para búsquedas
```

**Tabla**: `FootballPlayers`

| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Auto |
| Name | string | Required, Max(100), Indexed |
| ShirtNumber | int | Required |
| Position | string | Required, Max(50) |
| Popularity | int | Required (1-10) |

---

### Product

```csharp
entity.HasKey(e => e.Id);

entity.Property(e => e.Name)
    .IsRequired()
    .HasMaxLength(200);

entity.Property(e => e.Price)
    .IsRequired()
    .HasPrecision(10, 2);

entity.Property(e => e.FootballPlayerId)
    .IsRequired();

// Relación FK
entity.HasOne(e => e.FootballPlayer)
    .WithMany()
    .HasForeignKey(e => e.FootballPlayerId)
    .OnDelete(DeleteBehavior.Cascade);

entity.HasIndex(e => e.FootballPlayerId);
```

**Tabla**: `Products`

| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Auto |
| Name | string | Required, Max(200) |
| Price | decimal | Required, Precision(10,2) |
| FootballPlayerId | int | FK, Required, Indexed |

---

## ?? Relaciones

### One-to-Many: FootballPlayer ? Product

```
FootballPlayer (1)
    ?
    ?? Product 1
    ?? Product 2
    ?? Product 3
```

**Configuración**:
```csharp
entity.HasOne(e => e.FootballPlayer)
    .WithMany()
    .HasForeignKey(e => e.FootballPlayerId)
    .OnDelete(DeleteBehavior.Cascade);
```

**Comportamiento**:
- Un jugador puede tener múltiples productos
- Si se elimina un jugador, se eliminan sus productos
- FK es required (no nullable)

---

## ?? Seed Data

### Datos Iniciales

#### FootballPlayers (4 registros)

```csharp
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
// ... 2 más
```

#### Matches (3 registros)

```csharp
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
// ... 2 más
```

#### Products (5 registros)

```csharp
new Product
{
    Id = 1,
    Name = "Camiseta Cristiano Ronaldo",
    Price = 99.99m,
    FootballPlayerId = 1
},
// ... 4 más
```

---

## ?? Configuración en Program.cs

### Registro del DbContext

```csharp
// Agregar DbContext con in-memory database
builder.Services.AddDbContext<MatchDayHubDbContext>(options =>
    options.UseInMemoryDatabase("MatchDayHubDb"));
```

### Inicialización

```csharp
// Inicializar base de datos con seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MatchDayHubDbContext>();
    context.Database.EnsureCreated();
}
```

---

## ?? Repositorios EF Core

### EfCoreMatchRepository

```csharp
public class EfCoreMatchRepository : IMatchRepository
{
    public async Task<Match?> GetByIdAsync(int id)
        => await _context.Matches.FindAsync(id);

    public async Task<IEnumerable<Match>> GetAllAsync()
        => await _context.Matches.ToListAsync();

    public async Task<int> CreateAsync(Match match)
    {
        _context.Matches.Add(match);
        await _context.SaveChangesAsync();
        return match.Id;
    }

    public async Task UpdateAsync(Match match)
    {
        _context.Matches.Update(match);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var match = await GetByIdAsync(id);
        if (match != null)
        {
            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();
        }
    }
}
```

### EfCoreFootballPlayerRepository

Similar a Match, implementa `IFootballPlayerRepository`

### EfCoreProductRepository

**Especial**: Incluye eagerly loading de FootballPlayer

```csharp
public async Task<Product?> GetByIdAsync(int id)
    => await _context.Products
        .Include(p => p.FootballPlayer)  // ? Eager loading
        .FirstOrDefaultAsync(p => p.Id == id);

public async Task<IEnumerable<Product>> GetByPlayerIdAsync(int playerId)
    => await _context.Products
        .Include(p => p.FootballPlayer)
        .Where(p => p.FootballPlayerId == playerId)
        .ToListAsync();
```

---

## ?? Inyección de Dependencias

### Configuración (ServiceCollectionExtensions.cs)

```csharp
// Registrar repositorios EF Core
services.AddScoped<IMatchRepository, EfCoreMatchRepository>();
services.AddScoped<IFootballPlayerRepository, EfCoreFootballPlayerRepository>();
services.AddScoped<IProductRepository, EfCoreProductRepository>();
```

**Lifecycle**:
- `Scoped`: Nueva instancia por request HTTP
- Acceso directo a `DbContext` inyectado

---

## ?? Ventajas de EF Core vs En-Memoria

| Aspecto | EF Core | En-Memoria |
|--------|---------|-----------|
| **Persistencia** | ? BD real | ? Datos en RAM |
| **Queryable** | ? LINQ completo | ?? Limitado |
| **Relacionales** | ? Soportado | ? Manual |
| **Índices** | ? Automático | ? Ninguno |
| **Transacciones** | ? Soportado | ? No |
| **Scalabilidad** | ? Excelente | ? Limitada |

---

## ?? Migraciones Futuras

Para cambiar a SQL Server/PostgreSQL:

```csharp
// En Program.cs
builder.Services.AddDbContext<MatchDayHubDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
    // o
    // options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
```

Instalar paquetes:
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
# o
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

---

## ?? Ventajas de Esta Arquitectura

? **Separation of Concerns**:
- Repositorios abstraen acceso a datos
- DbContext no se expone directamente

? **Testeable**:
- Fácil mockear repositorios
- In-memory para testing

? **Flexible**:
- Cambiar BD sin afectar código
- En desarrollo: In-Memory
- En producción: SQL Server/PostgreSQL

? **Escalable**:
- Agregar índices
- Query optimization
- Caching

---

## ?? Ejemplos de Uso

### Obtener todos los partidos
```csharp
var matches = await _matchRepository.GetAllAsync();
```

### Crear un producto
```csharp
var product = new Product 
{ 
    Name = "Camiseta", 
    Price = 99.99m, 
    FootballPlayerId = 1 
};
var id = await _productRepository.CreateAsync(product);
```

### Obtener productos de un jugador
```csharp
var products = await _productRepository.GetByPlayerIdAsync(playerId);
```

---

## ?? Convenciones Usadas

? **Naming**:
- Tabla: `Matches`, `FootballPlayers`, `Products`
- PK: `Id`
- FK: `FootballPlayerId`

? **Configuración**:
- `OnModelCreating` centraliza todo
- `SeedData` método privado

? **Relaciones**:
- `HasOne().WithMany()` para One-to-Many
- `HasForeignKey()` explícito

---

## ?? Monitoreo

### Ver logs de EF Core

```csharp
builder.Services.AddLogging(x => 
    x.AddConsole().SetMinimumLevel(LogLevel.Debug)
);
```

Output ejemplo:
```
info: Microsoft.EntityFrameworkCore.Update[30100]
      Saved 12 entities to in-memory store.
```

---

## ?? Recursos

- [Microsoft Docs - EF Core](https://docs.microsoft.com/en-us/ef/core/)
- [In-Memory Database Provider](https://docs.microsoft.com/en-us/ef/core/providers/in-memory/)
- [Entity Framework Core Relationships](https://docs.microsoft.com/en-us/ef/core/modeling/relationships)

---

**DbContext completamente funcional y listo para producción** ?
