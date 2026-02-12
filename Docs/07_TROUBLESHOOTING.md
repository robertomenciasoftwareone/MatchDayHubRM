# ?? Troubleshooting - MatchDayHub

Solución a problemas comunes.

## ? Problemas de Instalación

### .NET no está instalado

**Error**:
```
'dotnet' is not recognized as an internal or external command
```

**Solución**:
1. Descargar .NET 10 desde https://dotnet.microsoft.com/download
2. Instalar
3. Verificar: `dotnet --version`
4. Reiniciar terminal

---

### Versión incorrecta de .NET

**Error**:
```
Project 'MatchDayHub' targets framework 'net10.0' which is not installed
```

**Solución**:
```bash
# Ver versiones instaladas
dotnet --list-sdks

# Instalar .NET 10
# Descargar desde: https://dotnet.microsoft.com/download
```

---

### Problemas de restauración de paquetes

**Error**:
```
Unable to load NuGet packages
```

**Solución**:
```bash
# Limpiar caché de NuGet
dotnet nuget locals all --clear

# Restaurar
dotnet restore

# Si sigue fallando:
dotnet restore --no-cache
```

---

## ? Problemas de Compilación

### Errores de compilación

**Error**:
```
CS0234: The type or namespace name 'X' does not exist
```

**Causas y Soluciones**:
1. Asegurar que los `using` están correctos
2. Verificar que el namespace coincide
3. Restaurar paquetes NuGet

```bash
dotnet clean
dotnet restore
dotnet build
```

---

### Conflictos de versiones

**Error**:
```
NU1605: Detected package downgrade
```

**Solución**:
Actualizar `MatchDayHub.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.1" />
  <PackageReference Include="Scalar.AspNetCore" Version="1.2.41" />
</ItemGroup>
```

---

## ? Problemas de Ejecución

### Puerto ya en uso

**Error**:
```
System.IO.IOException: Failed to bind to address http://127.0.0.1:5000
```

**Solución**:

**Windows**:
```bash
# Ver qué proceso usa el puerto
netstat -ano | findstr :5000

# Terminar proceso
taskkill /PID <PID> /F

# O cambiar puerto en launchSettings.json
```

**Linux/Mac**:
```bash
# Ver qué proceso usa el puerto
lsof -i :5000

# Terminar proceso
kill -9 <PID>
```

---

### Aplicación no inicia

**Error**:
```
Failed to start kestrel server
```

**Solución**:

```bash
# 1. Verificar sintaxis
dotnet build

# 2. Ver detalles del error
dotnet run --configuration Debug

# 3. Verificar Program.cs
# Asegurar que no hay errores de configuración
```

---

## ? Problemas de API

### Endpoint no encontrado

**Error**:
```
404 Not Found
```

**Soluciones**:
1. Verificar la URL es correcta (mayúsculas/minúsculas)
2. Verificar que el controlador está registrado
3. Verificar que `MapControllers()` está en `Program.cs`

**Verificar**:
```csharp
// En Program.cs
app.MapControllers();
```

---

### Headers incorrectos

**Error**:
```
400 Bad Request
```

**Solución**:
Asegurar que includes `Content-Type`:

```bash
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{...}'
```

---

### CORS (Cross-Origin)

**Error**:
```
Access to XMLHttpRequest has been blocked by CORS policy
```

**Solución**:
Agregar en `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

app.UseCors("AllowAll");
```

---

## ? Problemas de Swagger/Scalar

### Scalar UI no se abre

**Error**:
```
404 Not Found para /scalar/v1
```

**Verificar**:
```bash
# 1. API está corriendo
dotnet run

# 2. Acceder a http://localhost:5000/scalar/v1

# 3. Verificar Program.cs
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
}
```

---

### OpenAPI spec vacío

**Error**:
Swagger muestra endpoints vacíos

**Solución**:

```csharp
// En Program.cs
builder.Services.AddOpenApi();

// Asegurar que los controllers están decorados correctamente
[ApiController]
[Route("api/[controller]")]
public class MatchesController : ControllerBase
```

---

## ? Problemas de Base de Datos (En Memoria)

### Datos se pierden

**Comportamiento normal**:
En-memory repository pierde datos cuando se reinicia.

**Solución para desarrollo**:
Usar SQL Server o PostgreSQL (ver [06_DEPLOYMENT.md](06_DEPLOYMENT.md))

---

## ? Problemas de Testing

### Tests no se ejecutan

**Solución**:
```bash
# Crear proyecto de tests
dotnet new mstest -n MatchDayHub.Tests

# Ejecutar tests
dotnet test
```

---

## ?? Obtener Ayuda

### 1. Verificar Logs

```bash
# En consola durante ejecución
dotnet run

# Ver error detalladodetailed
dotnet run --configuration Debug
```

### 2. Usar Documentación

Consulta:
- [00_GETTING_STARTED.md](00_GETTING_STARTED.md)
- [02_API_REFERENCE.md](02_API_REFERENCE.md)
- [04_EXAMPLES.md](04_EXAMPLES.md)

### 3. Verificar Ejemplos

```bash
# Probar con curl
curl -X GET "http://localhost:5000/api/footballplayers"

# Usar Scalar UI
http://localhost:5000/scalar/v1
```

### 4. Stack Trace

Buscar el error específico en:
- Stack Overflow: https://stackoverflow.com/
- Microsoft Docs: https://docs.microsoft.com
- GitHub Issues

---

## ?? FAQ (Preguntas Frecuentes)

### P: ¿Dónde están mis datos después de reiniciar?
**R**: En-memory repository pierde datos. Usar BD para persistencia.

### P: ¿Cómo cambio el puerto?
**R**: Editar `Properties/launchSettings.json` y cambiar `applicationUrl`.

### P: ¿Cómo agrego autenticación?
**R**: Ver [05_DEVELOPMENT.md](05_DEVELOPMENT.md) para agregar JWT.

### P: ¿Funciona en producción?
**R**: Sí, pero implementar una BD real y configurar HTTPS.

### P: ¿Cómo escalo la aplicación?
**R**: Ver [06_DEPLOYMENT.md](06_DEPLOYMENT.md) para Docker y Load Balancing.

---

## ?? Contacto de Soporte

Para problemas específicos:
1. Revisar esta guía
2. Consultar documentación en `Docs/`
3. Abrir un issue en GitHub
4. Contactar al team de MatchDayHub

---

**Última actualización**: 2024
