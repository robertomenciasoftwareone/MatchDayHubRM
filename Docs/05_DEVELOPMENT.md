# ????? Development Guide - MatchDayHub

Guía completa para desarrolladores.

## ??? Configuración del Entorno de Desarrollo

### Herramientas Recomendadas

1. **Visual Studio 2024**
   - Community Edition (gratuito)
   - Descargar: https://visualstudio.microsoft.com/vs/

2. **Visual Studio Code**
   - Extensión: C# Dev Kit
   - Descargar: https://code.visualstudio.com/

3. **Git**
   - Descargar: https://git-scm.com/

4. **Postman o Insomnia**
   - Para testing de API
   - Postman: https://www.postman.com/
   - Insomnia: https://insomnia.rest/

---

## ?? Estructura de Carpetas de Desarrollo

```
MatchDayHub/
??? Domain/
?   ??? Entities/          ? Modelos de negocio
?   ??? Ports/             ? Interfaces (contratos)
??? Application/
?   ??? UseCases/          ? Lógica de aplicación
?   ??? DTOs/              ? Transferencia de datos
?   ??? Mappers/           ? Transformadores
??? Infrastructure/
?   ??? Persistence/       ? Implementación de repos
?   ??? DependencyInjection/
??? Presentation/
?   ??? Controllers/       ? Endpoints REST
??? Docs/                  ? Documentación
??? Tests/                 ? Tests (futuro)
```

---

## ?? Agregar Nueva Entidad

Paso a paso para agregar una nueva entidad (ejemplo: Team - Equipo).

### Paso 1: Crear la Entidad de Dominio

**Archivo**: `Domain/Entities/Team.cs`

```csharp
namespace MatchDayHub.Domain.Entities;

/// <summary>
/// Representa un equipo de fútbol
/// </summary>
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int FoundedYear { get; set; }
}
```

### Paso 2: Crear el Puerto (Interface)

**Archivo**: `Domain/Ports/ITeamRepository.cs`

```csharp
namespace MatchDayHub.Domain.Ports;

using MatchDayHub.Domain.Entities;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(int id);
    Task<IEnumerable<Team>> GetAllAsync();
    Task<int> CreateAsync(Team team);
    Task UpdateAsync(Team team);
    Task DeleteAsync(int id);
}
```

### Paso 3: Crear DTOs

**Archivo**: `Application/DTOs/CreateTeamDto.cs`

```csharp
namespace MatchDayHub.Application.DTOs;

public record CreateTeamDto(string Name, string Country, int FoundedYear);
```

**Archivo**: `Application/DTOs/TeamResponseDto.cs`

```csharp
namespace MatchDayHub.Application.DTOs;

public record TeamResponseDto(int Id, string Name, string Country, int FoundedYear);
```

### Paso 4: Crear Mapper

**Archivo**: `Application/Mappers/TeamMapper.cs`

```csharp
namespace MatchDayHub.Application.Mappers;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Application.DTOs;

public static class TeamMapper
{
    public static Team ToDomainEntity(CreateTeamDto dto)
    {
        return new Team { Name = dto.Name, Country = dto.Country, FoundedYear = dto.FoundedYear };
    }

    public static TeamResponseDto ToResponseDto(Team entity)
    {
        return new TeamResponseDto(entity.Id, entity.Name, entity.Country, entity.FoundedYear);
    }
}
```

### Paso 5: Crear Use Cases

**Archivo**: `Application/UseCases/CreateTeamUseCase.cs`

```csharp
namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

public class CreateTeamUseCase
{
    private readonly ITeamRepository _repository;

    public CreateTeamUseCase(ITeamRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> ExecuteAsync(Team team)
    {
        return await _repository.CreateAsync(team);
    }
}
```

(Crear también: GetTeamByIdUseCase, GetAllTeamsUseCase, UpdateTeamUseCase, DeleteTeamUseCase)

### Paso 6: Crear Repositorio

**Archivo**: `Infrastructure/Persistence/InMemoryTeamRepository.cs`

```csharp
namespace MatchDayHub.Infrastructure.Persistence;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

public class InMemoryTeamRepository : ITeamRepository
{
    private readonly List<Team> _teams = new();
    private int _nextId = 1;

    public Task<Team?> GetByIdAsync(int id)
    {
        return Task.FromResult(_teams.FirstOrDefault(t => t.Id == id));
    }

    public Task<IEnumerable<Team>> GetAllAsync()
    {
        return Task.FromResult(_teams.AsEnumerable());
    }

    public Task<int> CreateAsync(Team team)
    {
        team.Id = _nextId++;
        _teams.Add(team);
        return Task.FromResult(team.Id);
    }

    public Task UpdateAsync(Team team)
    {
        var existing = _teams.FirstOrDefault(t => t.Id == team.Id);
        if (existing != null)
        {
            existing.Name = team.Name;
            existing.Country = team.Country;
            existing.FoundedYear = team.FoundedYear;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var team = _teams.FirstOrDefault(t => t.Id == id);
        if (team != null) _teams.Remove(team);
        return Task.CompletedTask;
    }
}
```

### Paso 7: Crear Controller

**Archivo**: `Presentation/Controllers/TeamsController.cs`

```csharp
namespace MatchDayHub.Presentation.Controllers;

using Microsoft.AspNetCore.Mvc;
using MatchDayHub.Application.UseCases;
using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Mappers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly GetTeamByIdUseCase _getByIdUseCase;
    private readonly GetAllTeamsUseCase _getAllUseCase;
    private readonly CreateTeamUseCase _createUseCase;
    private readonly UpdateTeamUseCase _updateUseCase;
    private readonly DeleteTeamUseCase _deleteUseCase;

    public TeamsController(
        GetTeamByIdUseCase getByIdUseCase,
        GetAllTeamsUseCase getAllUseCase,
        CreateTeamUseCase createUseCase,
        UpdateTeamUseCase updateUseCase,
        DeleteTeamUseCase deleteUseCase)
    {
        _getByIdUseCase = getByIdUseCase;
        _getAllUseCase = getAllUseCase;
        _createUseCase = createUseCase;
        _updateUseCase = updateUseCase;
        _deleteUseCase = deleteUseCase;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TeamResponseDto>> GetById(int id)
    {
        var team = await _getByIdUseCase.ExecuteAsync(id);
        if (team == null) return NotFound();
        return Ok(TeamMapper.ToResponseDto(team));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamResponseDto>>> GetAll()
    {
        var teams = await _getAllUseCase.ExecuteAsync();
        return Ok(teams.Select(TeamMapper.ToResponseDto));
    }

    [HttpPost]
    public async Task<ActionResult<TeamResponseDto>> Create(CreateTeamDto dto)
    {
        var team = TeamMapper.ToDomainEntity(dto);
        var id = await _createUseCase.ExecuteAsync(team);
        team.Id = id;
        return CreatedAtAction(nameof(GetById), new { id }, TeamMapper.ToResponseDto(team));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateTeamDto dto)
    {
        var team = TeamMapper.ToDomainEntity(dto);
        team.Id = id;
        await _updateUseCase.ExecuteAsync(team);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _deleteUseCase.ExecuteAsync(id);
        return NoContent();
    }
}
```

### Paso 8: Registrar en Inyección de Dependencias

**Archivo**: `Infrastructure/DependencyInjection/ServiceCollectionExtensions.cs`

Agregar:

```csharp
// Registrar repositorio
services.AddSingleton<ITeamRepository, InMemoryTeamRepository>();

// Registrar use cases
services.AddScoped<GetTeamByIdUseCase>();
services.AddScoped<GetAllTeamsUseCase>();
services.AddScoped<CreateTeamUseCase>();
services.AddScoped<UpdateTeamUseCase>();
services.AddScoped<DeleteTeamUseCase>();
```

### Paso 9: Testing

```bash
# Compilar
dotnet build

# Ejecutar
dotnet run

# Probar en Scalar UI
# http://localhost:5000/scalar/v1
```

---

## ?? Convenciones de Código

### Naming Conventions

```
Classes:      PascalCase  ? Match, FootballPlayer
Methods:      PascalCase  ? GetById, CreateAsync
Properties:   PascalCase  ? HomeTeam, ShirtNumber
Variables:    camelCase   ? matchId, playerName
Constants:    UPPER_CASE  ? MAX_NAME_LENGTH
Interfaces:   IPascalCase ? IMatchRepository
```

### Organización de Clases

```csharp
public class Example
{
    // 1. Fields
    private string _field;

    // 2. Properties
    public int Id { get; set; }

    // 3. Constructors
    public Example() { }

    // 4. Public Methods
    public void PublicMethod() { }

    // 5. Private Methods
    private void PrivateMethod() { }
}
```

### Documentación XML

```csharp
/// <summary>
/// Obtiene un jugador por su ID
/// </summary>
/// <param name="id">ID del jugador</param>
/// <returns>El jugador si existe, null si no</returns>
public async Task<FootballPlayer?> GetByIdAsync(int id)
{
    return await _repository.GetByIdAsync(id);
}
```

---

## ?? Testing

### Estructura (Futuro)

```
Tests/
??? Unit/
?   ??? Domain/
?   ??? Application/
?   ??? Infrastructure/
??? Integration/
```

### Ejemplo de Test

```csharp
[TestClass]
public class CreateFootballPlayerUseCaseTests
{
    [TestMethod]
    public async Task Create_WithValidPlayer_ShouldReturnId()
    {
        // Arrange
        var repository = new InMemoryFootballPlayerRepository();
        var useCase = new CreateFootballPlayerUseCase(repository);
        var player = new FootballPlayer 
        { 
            Name = "Test", 
            ShirtNumber = 7, 
            Position = "Forward",
            Popularity = 10 
        };

        // Act
        var result = await useCase.ExecuteAsync(player);

        // Assert
        Assert.AreEqual(1, result);
    }
}
```

---

## ?? Debugging

### Visual Studio

```
1. F5 o Debug > Start Debugging
2. Agregar breakpoints (F9)
3. Inspeccionar variables (Hover)
4. Debug > Step Into (F11)
```

### Logs

```csharp
// En Program.cs
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Aplicación iniciada");
```

---

## ?? Git Workflow

```bash
# 1. Crear rama
git checkout -b feature/nuevo-endpoint

# 2. Hacer cambios y commit
git add .
git commit -m "feat: agregar endpoint de equipos"

# 3. Push
git push origin feature/nuevo-endpoint

# 4. Pull Request
# ...
```

---

## ?? Mejores Prácticas

? Seguir Arquitectura Hexagonal  
? SOLID Principles  
? DDD (Domain-Driven Design)  
? Inyección de Dependencias  
? DTOs para transferenciaría de datos  
? Mappers para transformación  
? Documentar públicamente con XML comments  
? Testing  
? Hacer commits pequeños  
? Code reviews  

---

## ?? Recursos

- [Microsoft Docs - ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/)
- [Clean Code - Robert C. Martin](https://www.oreilly.com/library/view/clean-code-a/9780136083238/)
- [Domain-Driven Design](https://www.domainlanguage.com/ddd/)

---

¡Listo para desarrollar! ??
