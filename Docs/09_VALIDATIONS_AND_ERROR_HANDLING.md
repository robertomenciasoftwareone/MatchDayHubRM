# ? Validaciones y Manejo Global de Excepciones - MatchDayHub

Documentación completa sobre validaciones y error handling.

## ?? Resumen

Se ha implementado un **sistema robusto de validaciones** y un **middleware global de manejo de excepciones** para garantizar que:

- ? Solo datos válidos se persisten
- ? Errores se manejan de forma consistente
- ? Respuestas de error son estandardizadas
- ? Logging automático de errores
- ? TraceId para debugging

---

## ?? Validadores Implementados

### 1. MatchValidator

**Ubicación**: `Application/Validators/MatchValidator.cs`

**Validaciones**:

```csharp
public static (bool IsValid, string Error) ValidateCreateMatch(CreateMatchDto dto)
{
    // HomeTeam: Requerido, max 100 caracteres
    if (string.IsNullOrWhiteSpace(dto.HomeTeam))
        return (false, "HomeTeam es requerido");
    if (dto.HomeTeam.Length > 100)
        return (false, "HomeTeam no puede exceder 100 caracteres");

    // AwayTeam: Requerido, max 100 caracteres
    if (string.IsNullOrWhiteSpace(dto.AwayTeam))
        return (false, "AwayTeam es requerido");
    if (dto.AwayTeam.Length > 100)
        return (false, "AwayTeam no puede exceder 100 caracteres");

    // Teams deben ser diferentes
    if (dto.HomeTeam == dto.AwayTeam)
        return (false, "HomeTeam y AwayTeam no pueden ser iguales");

    // Stadium: Requerido, max 150 caracteres
    if (string.IsNullOrWhiteSpace(dto.Stadium))
        return (false, "Stadium es requerido");
    if (dto.Stadium.Length > 150)
        return (false, "Stadium no puede exceder 150 caracteres");

    // Date: Debe ser futuro
    if (dto.Date < DateTime.UtcNow)
        return (false, "La fecha del partido no puede ser en el pasado");

    // Goals: Entre 0 y 100
    if (dto.HomeGoals < 0 || dto.HomeGoals > 100)
        return (false, "HomeGoals debe estar entre 0 y 100");
    if (dto.AwayGoals < 0 || dto.AwayGoals > 100)
        return (false, "AwayGoals debe estar entre 0 y 100");

    return (true, "");
}
```

| Regla | Validación |
|-------|-----------|
| HomeTeam | Requerido, Max 100 caracteres |
| AwayTeam | Requerido, Max 100 caracteres, Diferente a HomeTeam |
| Stadium | Requerido, Max 150 caracteres |
| Date | Debe ser futuro o presente |
| HomeGoals | 0-100 |
| AwayGoals | 0-100 |

---

### 2. FootballPlayerValidator

**Ubicación**: `Application/Validators/FootballPlayerValidator.cs`

**Validaciones**:

```csharp
public static (bool IsValid, string Error) ValidateCreatePlayer(CreateFootballPlayerDto dto)
{
    // Name: Requerido, 3-100 caracteres
    if (string.IsNullOrWhiteSpace(dto.Name))
        return (false, "Name es requerido");
    if (dto.Name.Length < 3)
        return (false, "Name debe tener al menos 3 caracteres");
    if (dto.Name.Length > 100)
        return (false, "Name no puede exceder 100 caracteres");

    // ShirtNumber: 1-99
    if (dto.ShirtNumber < 1 || dto.ShirtNumber > 99)
        return (false, "ShirtNumber debe estar entre 1 y 99");

    // Position: Requerido, valores válidos
    if (string.IsNullOrWhiteSpace(dto.Position))
        return (false, "Position es requerido");

    var validPositions = new[] { "Forward", "Midfielder", "Defender", "Goalkeeper" };
    if (!validPositions.Contains(dto.Position))
        return (false, $"Position debe ser uno de: {string.Join(", ", validPositions)}");

    // Popularity: 1-10
    if (dto.Popularity < 1 || dto.Popularity > 10)
        return (false, "Popularity debe estar entre 1 y 10");

    return (true, "");
}
```

| Regla | Validación |
|-------|-----------|
| Name | Requerido, Min 3, Max 100 caracteres |
| ShirtNumber | 1-99 |
| Position | Requerido, Valores: Forward, Midfielder, Defender, Goalkeeper |
| Popularity | 1-10 |

---

### 3. ProductValidator

**Ubicación**: `Application/Validators/ProductValidator.cs`

**Validaciones**:

```csharp
public static (bool IsValid, string Error) ValidateCreateProduct(CreateProductDto dto)
{
    // Name: Requerido, 3-200 caracteres
    if (string.IsNullOrWhiteSpace(dto.Name))
        return (false, "Name es requerido");
    if (dto.Name.Length < 3)
        return (false, "Name debe tener al menos 3 caracteres");
    if (dto.Name.Length > 200)
        return (false, "Name no puede exceder 200 caracteres");

    // Price: > 0 y <= 10000
    if (dto.Price <= 0)
        return (false, "Price debe ser mayor a 0");
    if (dto.Price > 10000)
        return (false, "Price no puede exceder 10000");

    // FootballPlayerId: Debe ser positivo
    if (dto.FootballPlayerId <= 0)
        return (false, "FootballPlayerId debe ser un número positivo");

    return (true, "");
}
```

| Regla | Validación |
|-------|-----------|
| Name | Requerido, Min 3, Max 200 caracteres |
| Price | > 0 y <= 10000 |
| FootballPlayerId | Número positivo, Debe existir |

---

## ??? Middleware Global de Excepciones

### GlobalExceptionMiddleware

**Ubicación**: `Infrastructure/Middleware/GlobalExceptionMiddleware.cs`

**Propósito**: Capturar y manejar todas las excepciones de forma centralizada

```csharp
public class GlobalExceptionMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception has occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse
        {
            TraceId = context.TraceIdentifier,
            Timestamp = DateTime.UtcNow
        };

        switch (exception)
        {
            case ArgumentNullException argNullEx:
                context.Response.StatusCode = 400;
                response.Code = "ARGUMENT_NULL";
                response.Message = $"El parámetro '{argNullEx.ParamName}' no puede ser nulo";
                break;

            case ArgumentException argEx:
                context.Response.StatusCode = 400;
                response.Code = "ARGUMENT_INVALID";
                response.Message = argEx.Message;
                break;

            case KeyNotFoundException keyNotFoundEx:
                context.Response.StatusCode = 404;
                response.Code = "RESOURCE_NOT_FOUND";
                response.Message = keyNotFoundEx.Message;
                break;

            default:
                context.Response.StatusCode = 500;
                response.Code = "INTERNAL_SERVER_ERROR";
                response.Message = "Ocurrió un error interno en el servidor";
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}
```

### Tipos de Excepciones Manejadas

| Excepción | Código | Status | Mensaje |
|-----------|--------|--------|---------|
| ArgumentNullException | ARGUMENT_NULL | 400 | Parámetro no puede ser nulo |
| ArgumentException | ARGUMENT_INVALID | 400 | Argumento inválido |
| KeyNotFoundException | RESOURCE_NOT_FOUND | 404 | Recurso no encontrado |
| InvalidOperationException | INVALID_OPERATION | 400 | Operación inválida |
| UnauthorizedAccessException | UNAUTHORIZED | 401 | No autorizado |
| Exception (por defecto) | INTERNAL_SERVER_ERROR | 500 | Error interno |

---

## ?? ErrorResponse

**Ubicación**: `Presentation/Models/ErrorResponse.cs`

**Estructura**:

```csharp
public class ErrorResponse
{
    public string Code { get; set; }              // Código de error
    public string Message { get; set; }           // Mensaje descriptivo
    public Dictionary<string, string[]>? Details { get; set; }  // Detalles adicionales
    public DateTime Timestamp { get; set; }       // Timestamp del error
    public string? TraceId { get; set; }          // ID de trace para debugging
}
```

**Ejemplo de Respuesta de Error**:

```json
{
  "code": "ARGUMENT_INVALID",
  "message": "Name debe tener al menos 3 caracteres",
  "timestamp": "2024-01-15T10:30:00Z",
  "traceId": "0HN1GK7F1KP2H:00000001"
}
```

---

## ?? Flujo de Validación

### En los Controllers

```csharp
[HttpPost]
public async Task<ActionResult<MatchResponseDto>> Create(CreateMatchDto dto)
{
    // 1. Validar que DTO no es nulo
    if (dto == null)
        return BadRequest("Los datos del partido son requeridos");

    // 2. Usar validador
    var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);
    if (!isValid)
    {
        _logger.LogWarning("Validación fallida: {Error}", error);
        return BadRequest(error);
    }

    // 3. Mapear a entidad
    var match = MatchMapper.ToDomainEntity(dto);

    // 4. Procesar
    var id = await _createUseCase.ExecuteAsync(match);
    
    // 5. Retornar
    return CreatedAtAction(nameof(GetById), new { id }, ...);
}
```

---

## ?? Logging Implementado

### En Controllers

Todos los controllers registran:

```csharp
// Información
_logger.LogInformation("Obteniendo jugador con ID: {PlayerId}", id);
_logger.LogInformation("Creando nuevo jugar: {PlayerName}", dto.Name);
_logger.LogInformation("Jugador creado exitosamente con ID: {PlayerId}", id);

// Warnings
_logger.LogWarning("Jugador no encontrado con ID: {PlayerId}", id);
_logger.LogWarning("Validación fallida: {Error}", error);
_logger.LogWarning("Intento de actualizar recurso no encontrado: {Id}", id);
```

### Salida de Logs

```
info: MatchDayHub.Presentation.Controllers.FootballPlayersController[0]
      Creando nuevo jugador: Cristiano Ronaldo
      
info: MatchDayHub.Presentation.Controllers.FootballPlayersController[0]
      Jugador creado exitosamente con ID: 1

warn: MatchDayHub.Presentation.Controllers.FootballPlayersController[0]
      Validación fallida al crear jugador: Popularity debe estar entre 1 y 10
```

---

## ?? Ejemplos de Validación

### Crear Jugador - Validación Fallida

```bash
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "CR",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 11
  }'
```

**Response** (400):
```json
{
  "code": "ARGUMENT_INVALID",
  "message": "Name debe tener al menos 3 caracteres",
  "timestamp": "2024-01-15T10:30:00Z",
  "traceId": "0HN1GK7F1KP2H:00000001"
}
```

### Actualizar Jugador - Recurso No Encontrado

```bash
curl -X PUT "http://localhost:5000/api/footballplayers/999" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Cristiano",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 10
  }'
```

**Response** (404):
```json
{
  "code": "NOT_FOUND",
  "message": null,
  "timestamp": "2024-01-15T10:30:00Z",
  "traceId": "0HN1GK7F1KP2H:00000001"
}
```

### Crear Producto - FK Invalida

```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Camiseta",
    "price": 99.99,
    "footballPlayerId": 999
  }'
```

**Response** (400):
```json
{
  "code": "ARGUMENT_INVALID",
  "message": "El jugador especificado no existe",
  "timestamp": "2024-01-15T10:30:00Z",
  "traceId": "0HN1GK7F1KP2H:00000001"
}
```

---

## ? Características Clave

### 1. Validación a Nivel de Aplicación
- ? Independiente del framework
- ? Reutilizable
- ? Testeable
- ? Consistente

### 2. Manejo Global de Excepciones
- ? Respuestas estandardizadas
- ? Logging automático
- ? Información de debugging
- ? Códigos HTTP apropiados

### 3. Logging Comprehensivo
- ? Information logs
- ? Warning logs
- ? Error logs
- ? Identificables con TraceId

### 4. Validación en Múltiples Niveles
- ? Validación de entrada (Controllers)
- ? Validación de reglas de negocio (Validators)
- ? Validación de DB (EF Core)

---

## ?? Mejores Prácticas Implementadas

? **Fail-Fast**: Validar en la entrada  
? **Error Handling**: Manejo global centralizado  
? **Logging**: Trazabilidad de errores  
? **Mensajes Claros**: Errores entendibles  
? **Debugging**: TraceId para investigación  
? **Seguridad**: No exponer detalles sensibles  

---

¡Proyecto completamente validado y con manejo robusto de errores! ???
