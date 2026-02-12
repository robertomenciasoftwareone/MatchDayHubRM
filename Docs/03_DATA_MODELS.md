# ?? Data Models - MatchDayHub

Descripción completa de los modelos de datos y DTOs.

## ?? Entidades de Dominio

Las entidades son los objetos principales que representan conceptos del negocio.

### Match (Partido)

**Ubicación**: `Domain/Entities/Match.cs`

**Propósito**: Representa un partido de fútbol entre dos equipos.

**Propiedades**:

```csharp
public class Match
{
    /// <summary>Identificador único</summary>
    public int Id { get; set; }
    
    /// <summary>Nombre del equipo local</summary>
    public string HomeTeam { get; set; } = string.Empty;
    
    /// <summary>Nombre del equipo visitante</summary>
    public string AwayTeam { get; set; } = string.Empty;
    
    /// <summary>Fecha y hora del partido</summary>
    public DateTime Date { get; set; }
    
    /// <summary>Nombre del estadio</summary>
    public string Stadium { get; set; } = string.Empty;
    
    /// <summary>Goles del equipo local</summary>
    public int HomeGoals { get; set; }
    
    /// <summary>Goles del equipo visitante</summary>
    public int AwayGoals { get; set; }
}
```

**Restricciones**:
- `HomeTeam`: Requerido, max 100 caracteres
- `AwayTeam`: Requerido, max 100 caracteres
- `Date`: Debe ser futuro o presente
- `Stadium`: Requerido, max 150 caracteres
- `HomeGoals`, `AwayGoals`: >= 0, <= 100

**Ejemplo**:
```json
{
  "id": 1,
  "homeTeam": "Real Madrid",
  "awayTeam": "Barcelona",
  "date": "2024-12-28T20:00:00",
  "stadium": "Santiago Bernabéu",
  "homeGoals": 2,
  "awayGoals": 1
}
```

---

### FootballPlayer (Jugador)

**Ubicación**: `Domain/Entities/FootballPlayer.cs`

**Propósito**: Representa un jugador de fútbol profesional.

**Propiedades**:

```csharp
public class FootballPlayer
{
    /// <summary>Identificador único</summary>
    public int Id { get; set; }
    
    /// <summary>Nombre completo del jugador</summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>Número de camiseta</summary>
    public int ShirtNumber { get; set; }
    
    /// <summary>Posición en el campo</summary>
    public string Position { get; set; } = string.Empty;
    
    /// <summary>Popularidad del jugador (1-10)</summary>
    public int Popularity { get; set; }
}
```

**Restricciones**:
- `Name`: Requerido, 3-100 caracteres
- `ShirtNumber`: 1-99
- `Position`: Forward, Midfielder, Defender, Goalkeeper
- `Popularity`: 1-10

**Ejemplo**:
```json
{
  "id": 1,
  "name": "Cristiano Ronaldo",
  "shirtNumber": 7,
  "position": "Forward",
  "popularity": 10
}
```

---

### Product (Producto)

**Ubicación**: `Domain/Entities/Product.cs`

**Propósito**: Representa un producto de tienda relacionado con un jugador.

**Propiedades**:

```csharp
public class Product
{
    /// <summary>Identificador único</summary>
    public int Id { get; set; }
    
    /// <summary>Nombre del producto</summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>Precio del producto</summary>
    public decimal Price { get; set; }
    
    /// <summary>ID del jugador asociado</summary>
    public int FootballPlayerId { get; set; }
    
    /// <summary>Referencia al jugador (carga lazy)</summary>
    public FootballPlayer? FootballPlayer { get; set; }
}
```

**Restricciones**:
- `Name`: Requerido, max 200 caracteres
- `Price`: >= 0, <= 10000
- `FootballPlayerId`: Debe existir un jugador con este ID

**Relación**:
- Un `Product` pertenece a un `FootballPlayer` (Many-to-One)
- Un `FootballPlayer` puede tener múltiples `Products` (One-to-Many)

**Ejemplo**:
```json
{
  "id": 1,
  "name": "Camiseta CR7",
  "price": 99.99,
  "footballPlayerId": 1,
  "footballPlayer": {
    "id": 1,
    "name": "Cristiano Ronaldo",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 10
  }
}
```

---

## ?? Data Transfer Objects (DTOs)

Los DTOs se usan para transferir datos entre capas sin exponer la entidad completa.

### Create DTOs (Para enviar datos)

#### CreateMatchDto

```csharp
public record CreateMatchDto(
    string HomeTeam,
    string AwayTeam,
    DateTime Date,
    string Stadium,
    int HomeGoals,
    int AwayGoals
);
```

#### CreateFootballPlayerDto

```csharp
public record CreateFootballPlayerDto(
    string Name,
    int ShirtNumber,
    string Position,
    int Popularity
);
```

#### CreateProductDto

```csharp
public record CreateProductDto(
    string Name,
    decimal Price,
    int FootballPlayerId
);
```

---

### Response DTOs (Para recibir datos)

#### MatchResponseDto

```csharp
public record MatchResponseDto(
    int Id,
    string HomeTeam,
    string AwayTeam,
    DateTime Date,
    string Stadium,
    int HomeGoals,
    int AwayGoals
);
```

#### FootballPlayerResponseDto

```csharp
public record FootballPlayerResponseDto(
    int Id,
    string Name,
    int ShirtNumber,
    string Position,
    int Popularity
);
```

#### ProductResponseDto

```csharp
public record ProductResponseDto(
    int Id,
    string Name,
    decimal Price,
    int FootballPlayerId,
    string? PlayerName  // Nombre del jugador para facilitar lectura
);
```

---

## ?? Flujo de Transformación de Datos

### Ejemplo: Crear un Jugador

```
1. Cliente envía CreateFootballPlayerDto
   {
     "name": "Ronaldo",
     "shirtNumber": 7,
     "position": "Forward",
     "popularity": 10
   }
   
   ?
   
2. Mapper transforma a entidad
   FootballPlayerMapper.ToDomainEntity(dto)
   
   ?
   
3. Use Case procesa la entidad
   CreateFootballPlayerUseCase.ExecuteAsync(entity)
   
   ?
   
4. Repository persiste la entidad
   repository.CreateAsync(entity)
   
   ?
   
5. Mapper transforma a DTO de respuesta
   FootballPlayerMapper.ToResponseDto(entity)
   
   ?
   
6. Controller retorna FootballPlayerResponseDto
   {
     "id": 1,
     "name": "Ronaldo",
     "shirtNumber": 7,
     "position": "Forward",
     "popularity": 10
   }
```

---

## ?? Relaciones entre Entidades

### Diagrama ER (Entity-Relationship)

```
???????????????????????
?   FootballPlayer    ?
???????????????????????
? id (PK)             ?
? name                ?
? shirtNumber         ?
? position            ?
? popularity          ?
???????????????????????
        ?
        ? 1
        ?
        ? N
        ?
???????????????????????
?      Product        ?
???????????????????????
? id (PK)             ?
? name                ?
? price               ?
? footballPlayerId(FK)?
???????????????????????
```

### Reglas de Relación

- Un `FootballPlayer` puede tener múltiples `Products`
- Un `Product` debe estar asociado a un `FootballPlayer`
- Si se elimina un `FootballPlayer`, sus productos quedan huérfanos (nullable FK)

---

## ??? Mappers

Los mappers transforman entre Entidades y DTOs.

### MatchMapper

```csharp
public static class MatchMapper
{
    public static Match ToDomainEntity(CreateMatchDto dto)
    {
        return new Match
        {
            HomeTeam = dto.HomeTeam,
            AwayTeam = dto.AwayTeam,
            Date = dto.Date,
            Stadium = dto.Stadium,
            HomeGoals = dto.HomeGoals,
            AwayGoals = dto.AwayGoals
        };
    }

    public static MatchResponseDto ToResponseDto(Match entity)
    {
        return new MatchResponseDto(
            entity.Id,
            entity.HomeTeam,
            entity.AwayTeam,
            entity.Date,
            entity.Stadium,
            entity.HomeGoals,
            entity.AwayGoals
        );
    }
}
```

### FootballPlayerMapper

```csharp
public static class FootballPlayerMapper
{
    public static FootballPlayer ToDomainEntity(CreateFootballPlayerDto dto)
    {
        return new FootballPlayer
        {
            Name = dto.Name,
            ShirtNumber = dto.ShirtNumber,
            Position = dto.Position,
            Popularity = dto.Popularity
        };
    }

    public static FootballPlayerResponseDto ToResponseDto(FootballPlayer entity)
    {
        return new FootballPlayerResponseDto(
            entity.Id,
            entity.Name,
            entity.ShirtNumber,
            entity.Position,
            entity.Popularity
        );
    }
}
```

### ProductMapper

```csharp
public static class ProductMapper
{
    public static Product ToDomainEntity(CreateProductDto dto)
    {
        return new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            FootballPlayerId = dto.FootballPlayerId
        };
    }

    public static ProductResponseDto ToResponseDto(Product entity)
    {
        return new ProductResponseDto(
            entity.Id,
            entity.Name,
            entity.Price,
            entity.FootballPlayerId,
            entity.FootballPlayer?.Name  // Nombre del jugador
        );
    }
}
```

---

## ?? Validaciones

### A Nivel de Dominio

Las entidades deberían validar:
- Valores no nulos
- Rangos válidos
- Restricciones de negocio

### A Nivel de Entrada

Los DTOs pueden incluir atributos de validación:

```csharp
public record CreateFootballPlayerDto(
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(100, MinimumLength = 3)]
    string Name,
    
    [Range(1, 99, ErrorMessage = "El número debe estar entre 1 y 99")]
    int ShirtNumber,
    
    [Required]
    string Position,
    
    [Range(1, 10, ErrorMessage = "La popularidad debe estar entre 1 y 10")]
    int Popularity
);
```

---

## ?? Ejemplos Completos

### Crear Jugador y Producto

```json
// 1. POST /api/footballplayers
{
  "name": "Lionel Messi",
  "shirtNumber": 10,
  "position": "Forward",
  "popularity": 10
}

// Response: 201 Created
{
  "id": 2,
  "name": "Lionel Messi",
  "shirtNumber": 10,
  "position": "Forward",
  "popularity": 10
}

// 2. POST /api/products
{
  "name": "Camiseta Messi",
  "price": 89.99,
  "footballPlayerId": 2
}

// Response: 201 Created
{
  "id": 2,
  "name": "Camiseta Messi",
  "price": 89.99,
  "footballPlayerId": 2,
  "playerName": "Lionel Messi"
}

// 3. GET /api/products/player/2
// Response: 200 OK
[
  {
    "id": 2,
    "name": "Camiseta Messi",
    "price": 89.99,
    "footballPlayerId": 2,
    "playerName": "Lionel Messi"
  }
]
```

---

Para más ejemplos, consulta [04_EXAMPLES.md](04_EXAMPLES.md)
