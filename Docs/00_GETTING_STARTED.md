# ?? Getting Started - MatchDayHub API

Guía rápida para empezar a usar MatchDayHub.

## ?? Requisitos Previos

### Sistema Operativo
- Windows 10/11, macOS, o Linux

### Software Requerido
- **.NET 10.0 SDK** o superior
  - Descargar desde: https://dotnet.microsoft.com/download
  - Verificar: `dotnet --version`

### Herramientas Opcionales
- **Visual Studio 2024** (Community, Professional o Enterprise)
- **Visual Studio Code** con extensión C#
- **Postman** o **Insomnia** para testing de API
- **Git** para control de versiones

## ?? Instalación

### 1. Clonar el Repositorio
```bash
git clone https://github.com/yourusername/matchdayhub.git
cd matchdayhub
```

### 2. Restaurar Dependencias
```bash
dotnet restore
```

### 3. Compilar la Solución
```bash
dotnet build
```

## ?? Ejecutar la Aplicación

### Opción 1: Desde Terminal
```bash
dotnet run
```

### Opción 2: Desde Visual Studio
1. Abre `MatchDayHub.sln`
2. Presiona `F5` o click en **Start**

### Opción 3: Desde Visual Studio Code
1. Abre la carpeta del proyecto
2. Presiona `Ctrl+F5` (Run without debugging)

## ?? Acceder a la API

Una vez que la aplicación esté ejecutándose:

### URL Principal (Scalar UI)
```
http://localhost:5000/scalar/v1
```

### Especificación OpenAPI
```
http://localhost:5000/openapi/v1.json
```

### Endpoints Base
```
http://localhost:5000/api
```

## ?? Primeros Pasos

### 1. Crear un Jugador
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

### 2. Obtener Todos los Jugadores
```bash
curl -X GET "http://localhost:5000/api/footballplayers"
```

### 3. Crear un Producto
```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Camiseta CR7",
    "price": 99.99,
    "footballPlayerId": 1
  }'
```

## ?? Puertos por Defecto

| Protocolo | Puerto | URL |
|-----------|--------|-----|
| HTTP | 5000 | http://localhost:5000 |
| HTTPS | 7000 | https://localhost:7000 |

## ? Verificar Instalación

Para confirmar que todo funciona correctamente:

```bash
# 1. Compilar
dotnet build

# 2. Ejecutar
dotnet run

# 3. En otra terminal, hacer un request
curl http://localhost:5000/api/footballplayers

# 4. Deberías recibir un JSON []
```

## ?? Solución de Problemas Comunes

### Puerto ya en uso
```bash
# Windows
netstat -ano | findstr :5000
taskkill /PID <PID> /F

# Linux/Mac
lsof -i :5000
kill -9 <PID>
```

### .NET no está instalado
```bash
# Verificar versión
dotnet --version

# Instalar desde: https://dotnet.microsoft.com/download
```

### Errores de dependencias
```bash
# Limpiar y restaurar
dotnet clean
dotnet restore
dotnet build
```

## ?? Próximos Pasos

1. **Explorar la API**: Abre `http://localhost:5000/scalar/v1` y prueba los endpoints
2. **Leer la arquitectura**: Ve a [01_ARCHITECTURE.md](01_ARCHITECTURE.md)
3. **Ver ejemplos**: Consulta [04_EXAMPLES.md](04_EXAMPLES.md)
4. **Desarrollar**: Lee [05_DEVELOPMENT.md](05_DEVELOPMENT.md)

## ?? Tips

- Usa Scalar UI para exploración interactiva
- Consulta [02_API_REFERENCE.md](02_API_REFERENCE.md) para toda la referencia de API
- Revisa [CODING_STANDARDS.md](CODING_STANDARDS.md) para agregar nuevas funcionalidades

## ?? Ayuda

Si encuentras problemas:
1. Consulta [07_TROUBLESHOOTING.md](07_TROUBLESHOOTING.md)
2. Revisa los ejemplos en [04_EXAMPLES.md](04_EXAMPLES.md)
3. Abre un issue en el repositorio

---

¡Listo para empezar! Ejecuta `dotnet run` y abre `http://localhost:5000/scalar/v1` ??
