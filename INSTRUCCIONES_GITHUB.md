# ?? INSTRUCCIONES PARA SUBIR A GITHUB

El proyecto **MatchDayHub** está listo para subirse a GitHub. Sigue estos pasos:

## ?? Pasos para Subir a GitHub

### 1?? Crear un repositorio en GitHub

1. Accede a https://github.com/new
2. Nombre del repositorio: `MatchDayHub` (o el que prefieras)
3. Descripción: `? REST API profesional para gestionar partidos, jugadores y productos de fútbol`
4. Selecciona: **Public** (para que otros puedan verlo)
5. **NO** inicialices con README, .gitignore, o LICENSE (ya los tenemos)
6. Click en **Create repository**

### 2?? Conectar el repositorio local a GitHub

Después de crear el repositorio, GitHub te mostrará comandos. Usa estos:

```bash
cd "C:\Users\roberto.mencia\source\repos\Real Madrid\MatchDayHub"
git branch -M main
git remote add origin https://github.com/TU_USUARIO/MatchDayHub.git
git push -u origin main
```

?? **IMPORTANTE**: Reemplaza `TU_USUARIO` con tu nombre de usuario de GitHub.

### 3?? Autenticación con GitHub

Tienes dos opciones:

#### Opción A: Token de Acceso Personal (Recomendado)

1. En GitHub: Settings ? Developer settings ? Personal access tokens ? Tokens (classic)
2. Click en **Generate new token (classic)**
3. Selecciona permisos: `repo` (full control)
4. Copia el token
5. Al hacer push, cuando pida contraseña, usa el token

#### Opción B: SSH Key

```bash
# Genera una clave SSH
ssh-keygen -t ed25519 -C "tu_email@gmail.com"

# Copia la clave pública a GitHub
cat ~/.ssh/id_ed25519.pub
# Luego en GitHub: Settings ? SSH and GPG keys ? New SSH key

# Usa SSH en vez de HTTPS
git remote set-url origin git@github.com:TU_USUARIO/MatchDayHub.git
```

### 4?? Hacer Push (Subir)

```bash
git push -u origin main
```

O si ya lo configuraste:

```bash
git push
```

## ? Verificar que se subió correctamente

Accede a: `https://github.com/TU_USUARIO/MatchDayHub`

Deberías ver:
- ? Todos los archivos del proyecto
- ? README_GITHUB.md en la raíz
- ? Carpetas: Domain, Application, Infrastructure, Presentation, Docs, MatchDayHub.Tests
- ? Archivo LICENSE
- ? Commits en el historial

## ?? Contenido que se sube

```
? Código fuente (6 carpetas)
? Tests unitarios (76+ tests)
? Documentación (17 documentos)
? Configuración (.gitignore, LICENSE)
? README con instrucciones
```

## ?? Hacer Cambios Futuros

Una vez subido, para hacer cambios:

```bash
# 1. Hacer cambios locales
# 2. Agregar cambios
git add .

# 3. Hacer commit
git commit -m "descripcion del cambio"

# 4. Subir a GitHub
git push
```

## ?? Ejemplo de Cambios Futuros

```bash
# Si agregas un nuevo test
git add MatchDayHub.Tests/
git commit -m "test: Add new validation tests"
git push

# Si actualizas documentación
git add Docs/
git commit -m "docs: Update API reference"
git push

# Si haces cambios de código
git add Application/
git commit -m "feat: Add new feature"
git push
```

## ??? Crear Tags (Versiones)

Para marcar versiones importantes:

```bash
git tag -a v1.0.0 -m "Release version 1.0.0"
git push origin v1.0.0
```

## ?? URLs Útiles

Una vez subido, tendrás:

- **Repositorio**: `https://github.com/TU_USUARIO/MatchDayHub`
- **Issues**: `https://github.com/TU_USUARIO/MatchDayHub/issues`
- **Pull Requests**: `https://github.com/TU_USUARIO/MatchDayHub/pulls`
- **Releases**: `https://github.com/TU_USUARIO/MatchDayHub/releases`

## ?? Consejos

### Configurar README correcto

En GitHub aparecerá `README_GITHUB.md` en la raíz. Si prefieres que aparezca como `README.md`:

```bash
git mv README_GITHUB.md README.md
git commit -m "docs: Rename to README.md"
git push
```

### Agregar Topics (Etiquetas)

En GitHub, en la página principal del repositorio:
1. Click en ?? **Settings**
2. Baja a **Topics**
3. Agrega: `dotnet`, `csharp`, `api`, `rest-api`, `xunit`, `entity-framework`

### Agregar Descripción

En la página principal:
1. Click en el lápiz de edición junto al nombre
2. Agrega descripción y website

## ?? Status Actual

```
? Repositorio local inicializado
? Commits creados
? README preparado
? LICENSE incluida
? .gitignore configurado
? Pendiente: Crear repo en GitHub y hacer push
```

## ? Problemas Comunes

### Error: "fatal: 'origin' does not appear to be a 'git' repository"

```bash
# Solución: Verifica que hayas agregado origin correctamente
git remote -v
# Si no aparece, agrégalo:
git remote add origin https://github.com/TU_USUARIO/MatchDayHub.git
```

### Error: "Permission denied (publickey)"

```bash
# Solución: Configura SSH correctamente o usa HTTPS con token
git remote set-url origin https://github.com/TU_USUARIO/MatchDayHub.git
git push
```

### Error: "The requested URL returned error: 403"

```bash
# Solución: El token/contraseña es incorrecto
# Verifica que tengas permisos en el repositorio
```

## ? Siguiente Paso

Una vez subido, puedes:

1. Agregar colaboradores
2. Crear Issues
3. Configurar CI/CD (GitHub Actions)
4. Crear Releases
5. Habilitar Discussions

---

**¡Listo para subir a GitHub!** ??

Sigue los pasos anteriores y estarás en línea en minutos.
