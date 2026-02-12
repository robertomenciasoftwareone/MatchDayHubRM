# ? VALIDACIONES Y GLOBAL EXCEPTION - RESUMEN COMPLETADO

## ?? Lo que se ha implementado

Se ha agregado un **sistema robusto de validaciones** y **manejo global de excepciones** al proyecto MatchDayHub.

---

## ?? Archivos Creados

### Validadores (3 archivos)

**Ubicación**: `Application/Validators/`

1. **MatchValidator.cs**
   - Valida: HomeTeam, AwayTeam, Stadium, Date, Goals
   - 6 validaciones principales
   - Reglas de negocio (equipos diferentes, fecha futura, etc.)

2. **FootballPlayerValidator.cs**
   - Valida: Name, ShirtNumber, Position, Popularity
   - 5 validaciones principales
   - Posiciones válidas: Forward, Midfielder, Defender, Goalkeeper
   - Rango de popularidad: 1-10

3. **ProductValidator.cs**
   - Valida: Name, Price, FootballPlayerId
   - 4 validaciones principales
   - Validación de FK (jugador debe existir)

### Middleware Global (2 archivos)

**Ubicación**: `Infrastructure/Middleware/`

1. **GlobalExceptionMiddleware.cs**
   - Captura todas las excepciones
   - Maneja 6 tipos de excepciones
   - Retorna respuestas estandardizadas
   - Logging automático de errores
   - TraceId para debugging

2. **ErrorResponse.cs** (Models)
   - Estructura estandardizada de errores
   - Propiedades: Code, Message, Details, Timestamp, TraceId

### Controllers Mejorados (3 archivos)

**Ubicación**: `Presentation/Controllers/`

1. **MatchesController.cs**
   - Validación de entrada
   - Logging en operaciones
   - Manejo de errores

2. **FootballPlayersController.cs**
   - Validación de entrada
   - Logging en operaciones
   - Validación de posiciones

3. **ProductsController.cs**
   - Validación de entrada
   - Validación de FK de jugador
   - Logging en operaciones

---

## ??? Validaciones por Entidad

### Match (6 validaciones)

| Validación | Regla | Código |
|-----------|-------|--------|
| HomeTeam | Requerido, Max 100 | ARGUMENT_INVALID |
| AwayTeam | Requerido, Max 100, != HomeTeam | ARGUMENT_INVALID |
| Stadium | Requerido, Max 150 | ARGUMENT_INVALID |
| Date | Futuro o presente | ARGUMENT_INVALID |
| HomeGoals | 0-100 | ARGUMENT_INVALID |
| AwayGoals | 0-100 | ARGUMENT_INVALID |

### FootballPlayer (5 validaciones)

| Validación | Regla | Código |
|-----------|-------|--------|
| Name | Requerido, 3-100 | ARGUMENT_INVALID |
| ShirtNumber | 1-99 | ARGUMENT_INVALID |
| Position | Válido (4 opciones) | ARGUMENT_INVALID |
| Popularity | 1-10 | ARGUMENT_INVALID |

### Product (4 validaciones + FK)

| Validación | Regla | Código |
|-----------|-------|--------|
| Name | Requerido, 3-200 | ARGUMENT_INVALID |
| Price | > 0, <= 10000 | ARGUMENT_INVALID |
| FootballPlayerId | Positivo, Debe existir | ARGUMENT_INVALID |

---

## ? Excepciones Manejadas

| Excepción | Código | Status | Acción |
|-----------|--------|--------|--------|
| ArgumentNullException | ARGUMENT_NULL | 400 | Log + Respuesta |
| ArgumentException | ARGUMENT_INVALID | 400 | Log + Respuesta |
| KeyNotFoundException | RESOURCE_NOT_FOUND | 404 | Log + Respuesta |
| InvalidOperationException | INVALID_OPERATION | 400 | Log + Respuesta |
| UnauthorizedAccessException | UNAUTHORIZED | 401 | Log + Respuesta |
| Exception (default) | INTERNAL_SERVER_ERROR | 500 | Log + Respuesta |

---

## ?? Logging Implementado

### Información (Information Level)

```
Obteniendo partido con ID: 1
Creando nuevo partido: Real Madrid vs Barcelona
Partido creado exitosamente con ID: 1
Actualizando partido con ID: 1
Eliminando partido con ID: 1
```

### Warnings (Warning Level)

```
Validación fallida al crear partido: HomeTeam es requerido
Partido no encontrado con ID: 999
Intento de actualizar partido no encontrado: 999
```

### Errors (Error Level)

```
ArgumentNullException: El parámetro 'match' no puede ser nulo
InvalidOperationException: No se puede actualizar un partido en el pasado
```

---

## ?? Flujo de Validación

```
Request HTTP
    ?
Global Exception Middleware
    ?
Controller (ValidateID)
    ?
Validate DTO (Validator)
    ?
Validate FK (if needed)
    ?
Mapper ? Entity
    ?
UseCase ? Business Logic
    ?
Repository ? EF Core
    ?
Response
    ?
(Si hay error) ? ErrorResponse + Log
```

---

## ? Características Clave

### 1. Validación Fail-Fast
- ? Validar antes de procesar
- ? Retornar error inmediatamente
- ? Evitar trabajo innecesario

### 2. Respuestas Estandarizadas
- ? Misma estructura de error siempre
- ? Códigos de error consistentes
- ? Mensajes claros y útiles

### 3. Debugging Mejorado
- ? TraceId en cada error
- ? Timestamp de error
- ? Logs detallados
- ? Correlación de requests

### 4. Seguridad
- ? No exponer detalles internos
- ? Mensajes genéricos en errores 500
- ? Validación en entrada

---

## ?? Ejemplos de Uso

### Creación válida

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

**Response** (201): ? Recurso creado

---

### Validación fallida - Nombre muy corto

```bash
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "CR",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 10
  }'
```

**Response** (400):
```json
{
  "code": "ARGUMENT_INVALID",
  "message": "Name debe tener al menos 3 caracteres",
  "timestamp": "2024-01-15T10:30:00.123Z",
  "traceId": "0HN1GK7F1KP2H:00000001"
}
```

---

### Validación fallida - Posición inválida

```bash
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Cristiano",
    "shirtNumber": 7,
    "position": "Legend",
    "popularity": 10
  }'
```

**Response** (400):
```json
{
  "code": "ARGUMENT_INVALID",
  "message": "Position debe ser uno de: Forward, Midfielder, Defender, Goalkeeper",
  "timestamp": "2024-01-15T10:30:00.123Z",
  "traceId": "0HN1GK7F1KP2H:00000001"
}
```

---

### Validación fallida - FK inexistente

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
  "timestamp": "2024-01-15T10:30:00.123Z",
  "traceId": "0HN1GK7F1KP2H:00000001"
}
```

---

## ?? Estructura de Directorios

```
MatchDayHub/
??? Application/
?   ??? Validators/
?       ??? MatchValidator.cs
?       ??? FootballPlayerValidator.cs
?       ??? ProductValidator.cs
?
??? Infrastructure/
?   ??? Middleware/
?       ??? GlobalExceptionMiddleware.cs
?
??? Presentation/
?   ??? Models/
?   ?   ??? ErrorResponse.cs
?   ??? Controllers/
?       ??? MatchesController.cs (actualizado)
?       ??? FootballPlayersController.cs (actualizado)
?       ??? ProductsController.cs (actualizado)
?
??? Program.cs (actualizado)
```

---

## ?? Configuración en Program.cs

```csharp
// Registrar middleware global
app.UseMiddleware<GlobalExceptionMiddleware>();

// El middleware se ejecuta ANTES de los controllers
// Captura excepciones no manejadas
```

---

## ? Beneficios

### Para Usuarios
- ? Mensajes de error claros
- ? Respuestas consistentes
- ? Fácil de debuggear con TraceId

### Para Desarrolladores
- ? Validación centralizada
- ? Manejo de excepciones consistente
- ? Fácil de mantener
- ? Fácil de extender

### Para Operaciones
- ? Logs automáticos
- ? Trazabilidad de errores
- ? Debugging más fácil
- ? Monitoreo simplificado

---

## ?? Documentación

Consulta: **`Docs/09_VALIDATIONS_AND_ERROR_HANDLING.md`**

---

## ?? Próximos Pasos (Opcional)

### Mejoras futuras
- [ ] Agregar FluentValidation para validaciones más complejas
- [ ] Implementar Custom Exceptions
- [ ] Agregar rate limiting
- [ ] Implementar request logging middleware
- [ ] Agregar validación de JWT tokens
- [ ] Implementar circuit breaker para servicios externos

---

## ?? Status

**? PRODUCTION READY**

- Compilación: ? Exitosa
- Validaciones: ? Completas
- Excepciones: ? Centralizadas
- Logging: ? Implementado
- Documentación: ? Completa

---

¡Tu API ahora es **robusta, segura y fácil de mantener**! ??
