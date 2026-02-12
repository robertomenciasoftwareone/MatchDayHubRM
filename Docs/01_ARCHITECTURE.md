# ??? Arquitectura Hexagonal - MatchDayHub

Guía completa sobre la arquitectura de MatchDayHub.

## ?? ¿Qué es la Arquitectura Hexagonal?

La **Arquitectura Hexagonal** (también llamada *Ports & Adapters*) es un patrón que:

- Coloca la **lógica de negocio en el centro** (Domain Layer)
- Aísla la lógica del framework y detalles técnicos
- Facilita testing y mantenibilidad
- Permite cambiar implementaciones fácilmente

## ?? Capas de la Arquitectura

```
???????????????????????????????????????????
?         PRESENTATION LAYER              ?
?    (Controllers, HTTP Handlers)         ?
???????????????????????????????????????????
                     ?
???????????????????????????????????????????
?       APPLICATION LAYER                 ?
?  (Use Cases, DTOs, Mappers, Business)  ?
???????????????????????????????????????????
                     ?
???????????????????????????????????????????
?         DOMAIN LAYER                    ?
?  (Entities, Ports, Business Rules)     ?
???????????????????????????????????????????
                     ?
???????????????????????????????????????????
?      INFRASTRUCTURE LAYER               ?
?   (Repositories, External Services)    ?
???????????????????????????????????????????
```

## ?? Estructura del Proyecto

### 1. Domain Layer ??

**Ubicación**: `Domain/`

**Responsabilidades**:
- Definir entidades de negocio
- Establecer puertos (interfaces)
- Implementar reglas de negocio puras

**Contenido**:

```
Domain/
??? Entities/
?   ??? Match.cs              # Entidad de Partido
?   ??? FootballPlayer.cs     # Entidad de Jugador
?   ??? Product.cs            # Entidad de Producto
?
??? Ports/
    ??? IMatchRepository.cs
    ??? IFootballPlayerRepository.cs
    ??? IProductRepository.cs
```

**Características**:
- ? NO depende de ninguna otra capa
- ? NO importa DTOs ni Mappers
- ? Contiene la lógica de negocio pura
- ? Define contratos (interfaces)

### 2. Application Layer ??

**Ubicación**: `Application/`

**Responsabilidades**:
- Implementar casos de uso
- Transformar datos (DTOs ? Entidades)
- Orquestar la lógica de negocio

**Contenido**:

```
Application/
??? UseCases/           # 16 casos de uso
?   ??? GetMatchByIdUseCase.cs
?   ??? CreateMatchUseCase.cs
?   ??? GetFootballPlayerByIdUseCase.cs
?   ??? CreateFootballPlayerUseCase.cs
?   ??? GetProductByIdUseCase.cs
?   ??? CreateProductUseCase.cs
?   ??? ... (más casos de uso)
?
??? DTOs/               # Data Transfer Objects
?   ??? CreateMatchDto.cs
?   ??? MatchResponseDto.cs
?   ??? CreateFootballPlayerDto.cs
?   ??? FootballPlayerResponseDto.cs
?   ??? CreateProductDto.cs
?   ??? ProductResponseDto.cs
?
??? Mappers/            # Transformadores de datos
    ??? MatchMapper.cs
    ??? FootballPlayerMapper.cs
    ??? ProductMapper.cs
```

**Características**:
- ? Depende de Domain Layer
- ? NO depende de Infrastructure
- ? Implementa la lógica de aplicación
- ? Transforma DTOs en Entidades

### 3. Infrastructure Layer ??

**Ubicación**: `Infrastructure/`

**Responsabilidades**:
- Implementar repositorios
- Manejar persistencia
- Configurar inyección de dependencias

**Contenido**:

```
Infrastructure/
??? Persistence/
?   ??? InMemoryMatchRepository.cs
?   ??? InMemoryFootballPlayerRepository.cs
?   ??? InMemoryProductRepository.cs
?   ??? ... (implementaciones de Ports)
?
??? DependencyInjection/
    ??? ServiceCollectionExtensions.cs
```

**Características**:
- ? Implementa los Puertos (Ports)
- ? Maneja la persistencia
- ? Configura dependencias
- ? Puede ser reemplazada fácilmente

### 4. Presentation Layer ??

**Ubicación**: `Presentation/`

**Responsabilidades**:
- Exponer endpoints REST
- Validar requests
- Retornar responses

**Contenido**:

```
Presentation/
??? Controllers/
    ??? MatchesController.cs              # 5 endpoints
    ??? FootballPlayersController.cs      # 5 endpoints
    ??? ProductsController.cs             # 6 endpoints
```

**Características**:
- ? Define endpoints HTTP
- ? Valida entrada
- ? Retorna respuestas formateadas
- ? Documentado con OpenAPI

## ?? Flujo de Datos

### Ejemplo: Crear un Jugador

```
1. REQUEST HTTP
   POST /api/footballplayers
   { "name": "Ronaldo", ... }
           ?
2. PRESENTATION LAYER
   FootballPlayersController.Create()
           ?
3. MAPEO A ENTIDAD
   FootballPlayerMapper.ToDomainEntity()
   CreateFootballPlayerDto ? FootballPlayer
           ?
4. APPLICATION LAYER
   CreateFootballPlayerUseCase.ExecuteAsync()
           ?
5. DOMAIN LAYER
   Validaciones de negocio
           ?
6. INFRASTRUCTURE LAYER
   InMemoryFootballPlayerRepository.CreateAsync()
           ?
7. MAPEO A DTO
   FootballPlayerMapper.ToResponseDto()
   FootballPlayer ? FootballPlayerResponseDto
           ?
8. RESPONSE HTTP
   201 Created
   { "id": 1, "name": "Ronaldo", ... }
```

## ?? Puertos (Interfaces)

Los **Puertos** son contratos que definen qué debe hacer cada adaptador:

```csharp
// Domain/Ports/IFootballPlayerRepository.cs
public interface IFootballPlayerRepository
{
    Task<FootballPlayer?> GetByIdAsync(int id);
    Task<IEnumerable<FootballPlayer>> GetAllAsync();
    Task<int> CreateAsync(FootballPlayer player);
    Task UpdateAsync(FootballPlayer player);
    Task DeleteAsync(int id);
}
```

### Adaptadores que implementan el Puerto:

```csharp
// Infrastructure/Persistence/InMemoryFootballPlayerRepository.cs
public class InMemoryFootballPlayerRepository : IFootballPlayerRepository
{
    // Implementación en memoria
}
```

### Ventajas:
- ? Fácil cambiar de BD (In-Memory ? SQL ? MongoDB)
- ? Testing con mocks
- ? Independencia de detalles técnicos

## ?? Domain-Driven Design (DDD)

MatchDayHub sigue principios de **Domain-Driven Design**:

### Ubiquitous Language
- Terms del negocio en el código
- `FootballPlayer`, `Product`, `Match`
- DTOs con nombres claros

### Bounded Contexts
- Cada agregado es independiente
- Match, FootballPlayer, Product

### Entities y Value Objects
- `FootballPlayer` es una Entidad (con ID)
- `Popularity` podría ser un Value Object

## ?? Dependencias entre Capas

```
Presentation
    ? depende de
Application
    ? depende de
Domain
    ? es implementado por
Infrastructure
```

**Regla importante**: 
> Las capas superiores dependen de las inferiores, NUNCA al revés.

## ?? Ventajas de esta Arquitectura

| Aspecto | Ventaja |
|--------|---------|
| **Testing** | Fácil crear mocks de puertos |
| **Mantenibilidad** | Código organizado y claro |
| **Escalabilidad** | Agregar nuevas funcionalidades |
| **Flexibilidad** | Cambiar implementaciones |
| **Reusabilidad** | Uso cases independientes |
| **Documentación** | Código auto-documentado |

## ?? Relación entre Entidades

```
FootballPlayer (1) ?? (N) Product
    ?
Un jugador puede tener múltiples productos
```

En el **Product**:
```csharp
public int FootballPlayerId { get; set; }
public FootballPlayer? FootballPlayer { get; set; }
```

## ?? Ejemplo: Agregar Nueva Entidad

Para agregar una nueva entidad `Team`:

### 1. Domain Layer
```csharp
// Domain/Entities/Team.cs
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; }
    // ...
}

// Domain/Ports/ITeamRepository.cs
public interface ITeamRepository { /* ... */ }
```

### 2. Application Layer
```csharp
// Application/UseCases/CreateTeamUseCase.cs
// Application/DTOs/CreateTeamDto.cs
// Application/Mappers/TeamMapper.cs
```

### 3. Infrastructure Layer
```csharp
// Infrastructure/Persistence/InMemoryTeamRepository.cs
// Registrar en ServiceCollectionExtensions
```

### 4. Presentation Layer
```csharp
// Presentation/Controllers/TeamsController.cs
```

## ?? Recursos Adicionales

- [Arquitectura Hexagonal - Wikipedia](https://en.wikipedia.org/wiki/Hexagonal_architecture)
- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Domain-Driven Design](https://en.wikipedia.org/wiki/Domain-driven_design)

---

La arquitectura hexagonal permite que MatchDayHub sea mantenible, testeable y flexible para el futuro.
