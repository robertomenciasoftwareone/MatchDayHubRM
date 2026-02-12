# MatchDayHub API

API REST para gestionar partidos de fútbol, jugadores y productos con **arquitectura hexagonal** y **OpenAPI/Swagger**.

## ?? Características

- ? **Arquitectura Hexagonal** (Ports & Adapters)
- ? **OpenAPI 3.0** con documentación automática
- ? **Scalar UI** para exploración interactiva de la API
- ? **Inyección de Dependencias** integrada
- ? **Domain-Driven Design**
- ? **.NET 10** con C# 14.0

## ?? Inicio Rápido

### Requisitos
- .NET 10.0 SDK o superior
- Visual Studio 2024 o Visual Studio Code

### Ejecución

```bash
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar
dotnet run
```

La aplicación estará disponible en: `http://localhost:5000`

## ?? Documentación de la API

### OpenAPI/Swagger

- **Scalar UI**: `http://localhost:5000/scalar/v1` ? **ABRE ESTO**
- **Spec JSON**: `http://localhost:5000/openapi/v1.json`
- **Root Path**: `http://localhost:5000/` (redirige a Scalar UI)

### Endpoints Disponibles

#### ? Matches (Partidos)

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/matches` | Obtener todos los partidos |
| `GET` | `/api/matches/{id}` | Obtener un partido por ID |
| `POST` | `/api/matches` | Crear un nuevo partido |
| `PUT` | `/api/matches/{id}` | Actualizar un partido |
| `DELETE` | `/api/matches/{id}` | Eliminar un partido |

#### ?? Football Players (Jugadores)

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/footballplayers` | Obtener todos los jugadores |
| `GET` | `/api/footballplayers/{id}` | Obtener un jugador por ID |
| `POST` | `/api/footballplayers` | Crear un nuevo jugador |
| `PUT` | `/api/footballplayers/{id}` | Actualizar un jugador |
| `DELETE` | `/api/footballplayers/{id}` | Eliminar un jugador |

#### ??? Products (Productos)

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/products` | Obtener todos los productos |
| `GET` | `/api/products/{id}` | Obtener un producto por ID |
| `GET` | `/api/products/player/{playerId}` | Obtener productos de un jugador |
| `POST` | `/api/products` | Crear un nuevo producto |
| `PUT` | `/api/products/{id}` | Actualizar un producto |
| `DELETE` | `/api/products/{id}` | Eliminar un producto |

## ??? Estructura del Proyecto

```
MatchDayHub/
??? Domain/                          # Núcleo de la aplicación
?   ??? Entities/
?   ?   ??? Match.cs
?   ?   ??? FootballPlayer.cs
?   ?   ??? Product.cs
?   ??? Ports/
?       ??? IMatchRepository.cs
?       ??? IFootballPlayerRepository.cs
?       ??? IProductRepository.cs
?
??? Application/                     # Casos de uso
?   ??? UseCases/
?   ?   ??? Match Use Cases (5)
?   ?   ??? FootballPlayer Use Cases (5)
?   ?   ??? Product Use Cases (6)
?   ??? DTOs/
?   ?   ??? CreateMatchDto.cs
?   ?   ??? MatchResponseDto.cs
?   ?   ??? CreateFootballPlayerDto.cs
?   ?   ??? FootballPlayerResponseDto.cs
?   ?   ??? CreateProductDto.cs
?   ?   ??? ProductResponseDto.cs
?   ??? Mappers/
?       ??? MatchMapper.cs
?       ??? FootballPlayerMapper.cs
?       ??? ProductMapper.cs
?
??? Infrastructure/                  # Adaptadores
?   ??? Persistence/
?   ?   ??? InMemoryMatchRepository.cs
?   ?   ??? InMemoryFootballPlayerRepository.cs
?   ?   ??? InMemoryProductRepository.cs
?   ??? DependencyInjection/
?       ??? ServiceCollectionExtensions.cs
?
??? Presentation/                    # API REST
?   ??? Controllers/
?       ??? MatchesController.cs
?       ??? FootballPlayersController.cs
?       ??? ProductsController.cs
?
??? Program.cs                       # Configuración
```

## ?? Ejemplos de Uso

### Crear un jugador
```bash
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Cristiano Ronaldo",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 10
  }'
```

### Crear un producto relacionado a un jugador
```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Camiseta Cristiano Ronaldo",
    "price": 99.99,
    "footballPlayerId": 1
  }'
```

### Obtener productos de un jugador
```bash
curl -X GET "http://localhost:5000/api/products/player/1" \
  -H "Content-Type: application/json"
```

### Obtener un partido
```bash
curl -X GET "http://localhost:5000/api/matches/1" \
  -H "Content-Type: application/json"
```

## ?? Modelos de Datos

### Match
```csharp
public class Match
{
    public int Id { get; set; }
    public string HomeTeam { get; set; }
    public string AwayTeam { get; set; }
    public DateTime Date { get; set; }
    public string Stadium { get; set; }
    public int HomeGoals { get; set; }
    public int AwayGoals { get; set; }
}
```

### FootballPlayer
```csharp
public class FootballPlayer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int ShirtNumber { get; set; }
    public string Position { get; set; }
    public int Popularity { get; set; }  // 1-10
}
```

### Product
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int FootballPlayerId { get; set; }
    public FootballPlayer? FootballPlayer { get; set; }
}
```

## ?? Tecnologías

- **Framework**: ASP.NET Core 10.0
- **Lenguaje**: C# 14.0
- **OpenAPI/Swagger**: Microsoft.AspNetCore.OpenApi
- **UI Documentation**: Scalar.AspNetCore
- **Patrón**: Arquitectura Hexagonal (Ports & Adapters)
- **Patrón**: Domain-Driven Design (DDD)

## ?? Paquetes NuGet

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.1" />
  <PackageReference Include="Scalar.AspNetCore" Version="1.2.41" />
</ItemGroup>
```

## ? Testing

Ejecuta el script de prueba para validar que todo funcione:

```bash
pwsh test-api.ps1
```

## ?? Arquitectura

### Arquitectura Hexagonal
La aplicación sigue el patrón de **Arquitectura Hexagonal** (Ports & Adapters):

1. **Domain Layer** (Núcleo)
   - Entidades de negocio (Match, FootballPlayer, Product)
   - Puertos (interfaces de repositorio)
   - Lógica de negocio pura

2. **Application Layer**
   - Casos de uso (Use Cases)
   - DTOs para transferencia de datos
   - Mappers para transformación

3. **Infrastructure Layer**
   - Adaptadores de persistencia (Repositorios en memoria)
   - Inyección de dependencias

4. **Presentation Layer**
   - Controllers REST
   - Documentación automática con OpenAPI

## ?? Buenas Prácticas

- ? Separación de responsabilidades
- ? SOLID principles
- ? Inyección de dependencias
- ? Documentación automática con OpenAPI
- ? DTOs para transferencia de datos
- ? Mappers para transformación de datos
- ? Respuestas HTTP estándar

## ?? Contacto

MatchDayHub Team

## ?? Licencia

MIT License
