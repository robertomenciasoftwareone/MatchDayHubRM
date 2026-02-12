# ?? GUÍA RÁPIDA - GITHUB EN 5 MINUTOS

## ? Comandos Directos

### 1. Crea el repo en GitHub
https://github.com/new ? `MatchDayHub` ? Public ? Create

### 2. Conecta y sube (ejecuta en orden)

```bash
cd "C:\Users\roberto.mencia\source\repos\Real Madrid\MatchDayHub"

git branch -M main

git remote add origin https://github.com/TU_USUARIO/MatchDayHub.git

git push -u origin main
```

?? **REEMPLAZA**: `TU_USUARIO` con tu usuario de GitHub

### 3. Autenticación

Cuando pida contraseña:
- **Usuario**: Tu usuario de GitHub
- **Contraseña**: Tu Personal Access Token

#### Obtener Token:
1. GitHub ? Settings ? Developer settings ? Personal access tokens ? Generate new token
2. Selecciona: `repo` (todos los permisos)
3. Copia el token y úsalo como contraseña

---

## ? Verificar que Funcionó

Abre en navegador:
```
https://github.com/TU_USUARIO/MatchDayHub
```

Deberías ver todos los archivos. ¡Listo! ??

---

## ?? Cambios Futuros

```bash
# 1. Hacer cambios locales en archivos

# 2. Agregar cambios
git add .

# 3. Commit
git commit -m "descripcion breve del cambio"

# 4. Subir
git push
```

---

## ?? Más Información

Lee: `INSTRUCCIONES_GITHUB.md` para detalles completos

---

**¡Eso es todo!** Tu proyecto estará en GitHub en 5 minutos. ??
