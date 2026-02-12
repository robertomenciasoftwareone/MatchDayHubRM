# ?? MatchDayHub Documentation

Bienvenido a la documentación completa de **MatchDayHub API**.

Esta carpeta contiene toda la información necesaria para entender, usar y desarrollar con esta API REST.

## ?? Estructura de Documentación

```
Docs/
??? 00_GETTING_STARTED.md           # Inicio rápido
??? 01_ARCHITECTURE.md              # Arquitectura hexagonal
??? 02_API_REFERENCE.md             # Referencia de endpoints
??? 03_DATA_MODELS.md               # Modelos de datos
??? 04_EXAMPLES.md                  # Ejemplos de uso
??? 05_DEVELOPMENT.md               # Guía de desarrollo
??? 06_DEPLOYMENT.md                # Despliegue
??? 07_TROUBLESHOOTING.md           # Solución de problemas
??? README.md                       # Este archivo
```

## ?? Acceso Rápido

### Para Empezar Rápido
1. Lee: [00_GETTING_STARTED.md](00_GETTING_STARTED.md)
2. Ejecuta: `dotnet run`
3. Abre: `http://localhost:5000/scalar/v1`

### Para Entender la Arquitectura
- Lee: [01_ARCHITECTURE.md](01_ARCHITECTURE.md)
- Visualiza la estructura del proyecto en [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)

### Para Usar la API
- Referencia: [02_API_REFERENCE.md](02_API_REFERENCE.md)
- Ejemplos: [04_EXAMPLES.md](04_EXAMPLES.md)

### Para Desarrollar
- Guía: [05_DEVELOPMENT.md](05_DEVELOPMENT.md)
- Convenciones: [CODING_STANDARDS.md](CODING_STANDARDS.md)

## ?? Contenido por Sección

### ?? Getting Started
- Requisitos del sistema
- Instalación
- Ejecución de la aplicación
- Acceso a Swagger/Scalar UI

### ??? Architecture
- Patrón Hexagonal (Ports & Adapters)
- Descripción de capas
- Domain-Driven Design
- Flujo de datos

### ?? API Reference
- Endpoints disponibles
- Métodos HTTP
- Códigos de respuesta
- Headers requeridos

### ?? Data Models
- Estructuras de datos
- DTOs
- Relaciones entre entidades
- Validaciones

### ?? Examples
- Requests/Responses
- Casos de uso comunes
- Errores y cómo manejarlos
- Scripts curl

### ????? Development
- Configuración de desarrollo
- Estructura del código
- Cómo agregar nuevas entidades
- Testing

### ?? Deployment
- Producción
- Docker
- Configuración de variables de entorno
- Escalabilidad

### ?? Troubleshooting
- Problemas comunes
- FAQ
- Logs y debugging
- Contacto de soporte

## ?? Stack Tecnológico

| Componente | Versión |
|-----------|---------|
| .NET | 10.0 |
| C# | 14.0 |
| ASP.NET Core | 10.0.1 |
| OpenAPI | 3.0 |
| Scalar UI | 1.2.41 |

## ?? API Overview

**Base URL**: `http://localhost:5000`

### Recursos Principales
- ? **Matches** (`/api/matches`) - Partidos
- ?? **Football Players** (`/api/footballplayers`) - Jugadores
- ??? **Products** (`/api/products`) - Productos

**Total**: 16 endpoints RESTful

## ?? Características Principales

? Arquitectura Hexagonal  
? OpenAPI 3.0 + Scalar UI  
? Inyección de Dependencias  
? Domain-Driven Design  
? CRUD completo  
? Relaciones entre entidades  
? Repositorios en memoria  
? Documentación automática  

## ?? Enlaces Útiles

- [Microsoft Learn - OpenAPI](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi)
- [Scalar GitHub](https://github.com/scalar/scalar)
- [OpenAPI Spec](https://www.openapis.org/)
- [Architectural Patterns](https://en.wikipedia.org/wiki/Hexagonal_architecture)

## ?? Support

Para preguntas, errores o sugerencias:
- Abre un issue en el repositorio
- Consulta [TROUBLESHOOTING.md](07_TROUBLESHOOTING.md)
- Revisa los ejemplos en [04_EXAMPLES.md](04_EXAMPLES.md)

## ?? License

MIT License - Ver LICENSE.md

---

**Última actualización**: 2024  
**Versión**: 1.0.0  
**Maintainers**: MatchDayHub Team
