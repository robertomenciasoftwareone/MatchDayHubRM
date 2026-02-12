# ? MatchDayHub API

Una **API REST profesional y escalable** para gestionar partidos de fútbol, jugadores y productos relacionados.

## ?? Características

- ? **16 Endpoints RESTful** completamente funcionales
- ? **Arquitectura Hexagonal** + Domain-Driven Design
- ? **Entity Framework Core 10.0** con In-Memory Database
- ? **20+ Validaciones** robustas
- ? **Global Exception Handler** centralizado
- ? **Logging completo** en todos los endpoints
- ? **OpenAPI 3.0** + Scalar UI
- ? **76+ Tests Unitarios** con xUnit
- ? **Documentación exhaustiva** (17 documentos)

## ?? Stack Tecnológico

| Componente | Versión |
|-----------|---------|
| .NET | 10.0 |
| C# | 14.0 |
| ASP.NET Core | 10.0.1 |
| Entity Framework Core | 10.0.0 |
| xUnit | 2.7.0 |
| OpenAPI | 3.0 |
| Scalar UI | 1.2.41 |

## ?? Requisitos

- .NET 10.0 SDK
- Visual Studio 2022 (recomendado)
- Git

## ?? Inicio Rápido

### 1. Clonar el repositorio

```bash
git clone https://github.com/tuusuario/MatchDayHub.git
cd MatchDayHub
```

### 2. Restaurar dependencias

```bash
dotnet restore
```

### 3. Ejecutar la aplicación

```bash
dotnet run
```

### 4. Acceder a la API

- **Base URL**: http://localhost:5000
- **Scalar UI**: http://localhost:5000/scalar/v1
- **Swagger/OpenAPI**: http://localhost:5000/swagger/v1/swagger.json

## ?? Estructura del Proyecto

```
MatchDayHub/
??? Domain/                      # Lógica de negocio
?   ??? Entities/               # Match, Player, Product
?   ??? Ports/                  # Interfaces de repositorios
??? Application/                 # Casos de uso
?   ??? DTOs/                   # Data Transfer Objects
?   ??? Mappers/                # Mapeos DTO ? Entidad
?   ??? UseCases/               # 15 casos de uso
?   ??? Validators/             # 20+ validaciones
??? Infrastructure/              # Implementación
?   ??? Data/                   # DbContext
?   ??? Persistence/            # Repositorios (In-Memory + EF Core)
?   ??? Middleware/             # Global Exception Handler
?   ??? DependencyInjection/    # Configuración de inyección
??? Presentation/                # API
?   ??? Controllers/             # 3 controladores
?   ??? Models/                  # ErrorResponse
??? MatchDayHub.Tests/           # Tests unitarios
?   ??? Application/
?   ??? Domain/
?   ??? Infrastructure/
??? Docs/                        # Documentación (17 documentos)
```

## ?? API Endpoints

### Matches (Partidos)

```
GET    /api/matches              # Obtener todos
GET    /api/matches/{id}         # Obtener por ID
POST   /api/matches              # Crear
PUT    /api/matches/{id}         # Actualizar
DELETE /api/matches/{id}         # Eliminar
```

### Football Players (Jugadores)

```
GET    /api/footballplayers      # Obtener todos
GET    /api/footballplayers/{id} # Obtener por ID
POST   /api/footballplayers      # Crear
PUT    /api/footballplayers/{id} # Actualizar
DELETE /api/footballplayers/{id} # Eliminar
```

### Products (Productos)

```
GET    /api/products                      # Obtener todos
GET    /api/products/{id}                 # Obtener por ID
GET    /api/products/player/{playerId}    # Obtener por jugador
POST   /api/products                      # Crear
PUT    /api/products/{id}                 # Actualizar
DELETE /api/products/{id}                 # Eliminar
```

## ?? Documentación

Documentación completa disponible en la carpeta `Docs/`:

| Documento | Descripción |
|-----------|-------------|
| [INDICE_MAESTRO.md](Docs/INDICE_MAESTRO.md) | ?? Índice maestro de toda la documentación |
| [ENTREGA_FINAL.md](Docs/ENTREGA_FINAL.md) | ?? Resumen ejecutivo del proyecto |
| [00_GETTING_STARTED.md](Docs/00_GETTING_STARTED.md) | ?? Inicio rápido |
| [01_ARCHITECTURE.md](Docs/01_ARCHITECTURE.md) | ??? Arquitectura hexagonal |
| [02_API_REFERENCE.md](Docs/02_API_REFERENCE.md) | ?? Referencia de endpoints |
| [03_DATA_MODELS.md](Docs/03_DATA_MODELS.md) | ?? Modelos de datos |
| [04_EXAMPLES.md](Docs/04_EXAMPLES.md) | ?? Ejemplos de uso |
| [05_DEVELOPMENT.md](Docs/05_DEVELOPMENT.md) | ????? Guía de desarrollo |
| [06_DEPLOYMENT.md](Docs/06_DEPLOYMENT.md) | ?? Despliegue a producción |
| [07_TROUBLESHOOTING.md](Docs/07_TROUBLESHOOTING.md) | ?? Solución de problemas |
| [08_DBCONTEXT_EF_CORE.md](Docs/08_DBCONTEXT_EF_CORE.md) | ??? EF Core DbContext |
| [09_VALIDATIONS_AND_ERROR_HANDLING.md](Docs/09_VALIDATIONS_AND_ERROR_HANDLING.md) | ? Validaciones y manejo de errores |
| [10_UNIT_TESTS.md](Docs/10_UNIT_TESTS.md) | ?? Tests unitarios (76+ tests) |
| [COMO_CREAR_TESTS.md](Docs/COMO_CREAR_TESTS.md) | ?? Guía para crear tests |

## ?? Tests

### Ejecutar todos los tests

```bash
dotnet test
```

### Ver cobertura

```bash
dotnet test /p:CollectCoverage=true
```

### Tests disponibles

- ? **Validators**: 20+ tests
- ? **Mappers**: 12+ tests
- ? **Repositories**: 18+ tests
- ? **Entities**: 6+ tests
- **Total**: 76+ tests (~85% cobertura)

## ?? Compilación y Ejecución

### Debug

```bash
dotnet run
```

### Release

```bash
dotnet build --configuration Release
dotnet run --configuration Release
```

## ?? Métricas del Proyecto

```
Endpoints:              16 RESTful
Validaciones:           20+
Tests:                  76+
Documentación:          17 documentos (~5000 líneas)
Entidades:              3 (Match, Player, Product)
Repositorios:           6 (3 In-Memory + 3 EF Core)
UseCases:               15
Controllers:            3
```

## ?? Validaciones Implementadas

### Match
- HomeTeam: Requerido, Max 100 caracteres
- AwayTeam: Requerido, Max 100 caracteres, != HomeTeam
- Stadium: Requerido, Max 150 caracteres
- Date: Futuro
- HomeGoals: 0-100
- AwayGoals: 0-100

### FootballPlayer
- Name: Requerido, 3-100 caracteres
- ShirtNumber: 1-99
- Position: Forward, Midfielder, Defender, Goalkeeper
- Popularity: 1-10

### Product
- Name: Requerido, 3-200 caracteres
- Price: > 0 y <= 10000
- FootballPlayerId: Positivo y debe existir

## ??? Arquitectura

El proyecto implementa la **Arquitectura Hexagonal** (Ports & Adapters) con **Domain-Driven Design**:

```
Presentation Layer (Controllers)
    ? depende de
Application Layer (UseCases, DTOs, Mappers)
    ? depende de
Domain Layer (Entities, Ports/Interfaces)
    ? implementado por
Infrastructure Layer (Repositories, DbContext, Middleware)
```

## ?? Características de Seguridad

- ? Validación fail-fast
- ? No expone detalles internos
- ? Manejo centralizado de errores
- ? TraceId para auditoria
- ? Logging de operaciones
- ? Validación de FK

## ?? Próximos Pasos

### Corto Plazo
- [ ] Agregar autenticación JWT
- [ ] Implementar rate limiting
- [ ] Configurar CI/CD

### Mediano Plazo
- [ ] Migrar a SQL Server
- [ ] Dockerizar aplicación
- [ ] Agregar caching

### Largo Plazo
- [ ] Microservicios
- [ ] Event sourcing
- [ ] Real-time con SignalR

## ?? Soporte

- Consulta la documentación completa en `Docs/`
- Lee `INDICE_MAESTRO.md` para navegar
- Abre un issue en el repositorio

## ?? Licencia

MIT License - Ver LICENSE.md

## ????? Autor

Desarrollado como un proyecto profesional de **API REST** siguiendo las mejores prácticas de arquitectura y desarrollo.

**Versión**: 1.0.0  
**Última actualización**: 2024  
**Estado**: ?? PRODUCTION READY

---

¿Preguntas? Revisa la documentación o abre un issue.
