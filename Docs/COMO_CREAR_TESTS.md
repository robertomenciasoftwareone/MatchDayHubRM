# ?? GUÍA: CÓMO CREAR Y EJECUTAR TESTS UNITARIOS

Este documento proporciona instrucciones claras para crear y ejecutar los **76+ tests unitarios** del proyecto MatchDayHub.

---

## ?? Información sobre Tests

### Cobertura Planeada

| Categoría | Tests | Cobertura |
|-----------|-------|----------|
| Validators | 20+ | 95% |
| Mappers | 12+ | 90% |
| Repositories | 18+ | 95% |
| UseCases | 20+ | 90% |
| Entities | 6+ | 100% |
| **TOTAL** | **76+** | **~85%** |

### Documentación Completa

Ver: `Docs/10_UNIT_TESTS.md` para especificaciones detalladas de cada test.

---

## ?? Paso 1: Crear Proyecto de Tests

### Opción A: Línea de Comandos (Recomendado)

```bash
cd "C:\Users\roberto.mencia\source\repos\Real Madrid\MatchDayHub"
dotnet new xunit -n MatchDayHub.Tests
```

### Opción B: Visual Studio

1. Click derecho en Solution
2. Agregar ? Nuevo Proyecto
3. Buscar "xUnit"
4. Seleccionar "xUnit Test Project (.NET)"
5. Nombre: `MatchDayHub.Tests`
6. Framework: `.NET 10`

---

## ?? Paso 2: Agregar Dependencias

Abrir `MatchDayHub.Tests/MatchDayHub.Tests.csproj` y reemplazar el contenido:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.9.1" />
    <PackageReference Include="xunit" Version="2.7.0" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.4">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Moq" Version="4.20.70" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../MatchDayHub.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>

</Project>
```

Guardar y restaurar paquetes:
```bash
dotnet restore
```

---

## ?? Paso 3: Crear Tests

### Estructura de Directorio

```
MatchDayHub.Tests/
??? Application/
?   ??? Mappers/
?   ??? UseCases/
?   ??? Validators/
??? Domain/
?   ??? Entities/
??? Infrastructure/
?   ??? Persistence/
??? Usings.cs
```

### Crear Usings.cs

```csharp
global using Xunit;
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading.Tasks;
```

### Ejemplo: Test Simple

Archivo: `MatchDayHub.Tests/Application/Validators/MatchValidatorTests.cs`

```csharp
namespace MatchDayHub.Tests.Application.Validators;

using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Validators;

public class MatchValidatorTests
{
    [Fact]
    public void ValidateCreateMatch_WithValidData_ShouldReturnTrue()
    {
        // Arrange
        var dto = new CreateMatchDto(
            "Real Madrid",
            "Barcelona",
            DateTime.UtcNow.AddDays(7),
            "Santiago Bernabéu",
            0,
            0
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.True(isValid);
        Assert.Empty(error);
    }

    [Fact]
    public void ValidateCreateMatch_WithNullHomeTeam_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateMatchDto(
            null!,
            "Barcelona",
            DateTime.UtcNow.AddDays(7),
            "Stadium",
            0,
            0
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("HomeTeam", error);
    }
}
```

---

## ?? Paso 4: Ejecutar Tests

### Opción 1: Línea de Comandos

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar con verbosity
dotnet test --verbosity normal

# Ejecutar clase específica
dotnet test --filter "NamespaceName.ClassName"

# Ver cobertura
dotnet test /p:CollectCoverage=true
```

### Opción 2: Visual Studio

1. Menú: Test ? Explorador de Pruebas
2. Click en "Ejecutar todo"
3. Ver resultados

### Opción 3: Watch Mode

```bash
dotnet watch test
```

---

## ?? Paso 5: Ver Resultados

### Salida Exitosa

```
Iniciado:     MatchDayHub.Tests
Información:
  MatchDayHub.Tests.Application.Validators.MatchValidatorTests.ValidateCreateMatch_WithValidData_ShouldReturnTrue [PASSED]
  MatchDayHub.Tests.Application.Validators.MatchValidatorTests.ValidateCreateMatch_WithNullHomeTeam_ShouldReturnFalse [PASSED]
  ...
  
Resumen de pruebas:
  Total: 76
  Pasadas: 76
  Fallidas: 0
  Omitidas: 0
```

---

## ?? Paso 6: Escribir Más Tests

### Estructura de Test (AAA Pattern)

```csharp
[Fact]
public async Task CreateAsync_WithValidEntity_ShouldReturnId()
{
    // Arrange (Preparar datos)
    var entity = new Entity { };
    var repository = new SomeRepository();

    // Act (Ejecutar)
    var result = await repository.CreateAsync(entity);

    // Assert (Verificar)
    Assert.NotNull(result);
    Assert.True(result > 0);
}
```

### Tipos de Tests

#### 1. Fact (Un escenario)

```csharp
[Fact]
public void TestName()
{
    // Un solo escenario
}
```

#### 2. Theory (Múltiples escenarios)

```csharp
[Theory]
[InlineData(1)]
[InlineData(50)]
[InlineData(99)]
public void TestName(int value)
{
    // Múltiples valores
}
```

#### 3. Async

```csharp
[Fact]
public async Task TestName()
{
    var result = await SomeAsyncMethod();
    Assert.NotNull(result);
}
```

---

## ?? Documentación de Referencia

### Tests Especificados en el Proyecto

Ver archivo: `Docs/10_UNIT_TESTS.md`

Contiene:
- ? 20+ Validator Tests
- ? 12+ Mapper Tests
- ? 18+ Repository Tests
- ? 20+ UseCase Tests
- ? 6+ Entity Tests

Puedes copiar las especificaciones y adaptarlas.

---

## ?? Ejemplos Completos

### Test de Validador

```csharp
[Theory]
[InlineData(1)]
[InlineData(50)]
[InlineData(99)]
public void ShirtNumber_WithValidValues_ShouldBeValid(int number)
{
    // Arrange
    var dto = new CreateFootballPlayerDto("John", number, "Forward", 5);

    // Act
    var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

    // Assert
    Assert.True(isValid);
}
```

### Test de Repositorio

```csharp
[Fact]
public async Task CreateAsync_WithValidEntity_ShouldReturnId()
{
    // Arrange
    var repository = new InMemoryFootballPlayerRepository();
    var player = new FootballPlayer 
    { 
        Name = "Cristiano", 
        ShirtNumber = 7, 
        Position = "Forward", 
        Popularity = 10 
    };

    // Act
    var id = await repository.CreateAsync(player);

    // Assert
    Assert.True(id > 0);
}
```

### Test de UseCase

```csharp
[Fact]
public async Task CreateFootballPlayerUseCase_ShouldReturnId()
{
    // Arrange
    var repository = new InMemoryFootballPlayerRepository();
    var useCase = new CreateFootballPlayerUseCase(repository);
    var player = new FootballPlayer { Name = "Messi", ... };

    // Act
    var id = await useCase.ExecuteAsync(player);

    // Assert
    Assert.True(id > 0);
}
```

---

## ?? Debugging de Tests

### Ver logs detallados

```bash
dotnet test --verbosity detailed
```

### Ejecutar un test específico

```bash
dotnet test --filter "ClassName.MethodName"
```

### Parar en breakpoint

1. Poner breakpoint en el test
2. Ejecutar en Debug: `dotnet test --debug`
3. O desde Visual Studio: Test ? Debug All Tests

---

## ? Checklist de Implementación

- [ ] Crear proyecto xUnit
- [ ] Actualizar .csproj con dependencias
- [ ] Crear Usings.cs
- [ ] Crear directorio structure
- [ ] Implementar Validator Tests (20+)
- [ ] Implementar Mapper Tests (12+)
- [ ] Implementar Repository Tests (18+)
- [ ] Implementar UseCase Tests (20+)
- [ ] Implementar Entity Tests (6+)
- [ ] Ejecutar todos los tests
- [ ] Verificar cobertura ~85%
- [ ] Configurar CI/CD

---

## ?? Integración CI/CD

### GitHub Actions

```yaml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '10.0'
      - run: dotnet test
```

### Azure Pipelines

```yaml
pool:
  vmImage: 'ubuntu-latest'

steps:
  - task: UseDotNet@2
    inputs:
      version: '10.x'
  - script: dotnet test
    displayName: 'Run tests'
```

---

## ?? Soporte

Problemas comunes:

### "xunit not found"
```bash
dotnet restore
```

### Tests no se descubren
- Verificar namespace: `MatchDayHub.Tests.*`
- Verificar class termina en `Tests`
- Verificar métodos tienen `[Fact]` o `[Theory]`

### Tests muy lento
```bash
dotnet test --configuration Release
```

### Necesito ver salida
```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## ?? Recuros

- [xUnit Oficial](https://xunit.net/)
- [xUnit Samples](https://github.com/xunit/xunit/tree/main/samples)
- [Testing Best Practices](https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)

---

¡Tests listos para implementar! ??
