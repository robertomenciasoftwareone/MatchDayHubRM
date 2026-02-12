# ?? Deployment - MatchDayHub

Guía de despliegue a producción.

## ?? Requisitos de Producción

### Servidor

- **OS**: Windows Server, Linux, o macOS
- **.NET Runtime**: 10.0 o superior
- **RAM**: Mínimo 512MB, Recomendado 1GB+
- **Almacenamiento**: Mínimo 1GB

### Dependencias Externas

Actualmente: Ninguna (API standalone)

### Certificados (HTTPS)

- Certificado SSL/TLS válido
- Generado por Let's Encrypt (gratuito)

---

## ?? Opción 1: Docker

### Crear Dockerfile

**Archivo**: `Dockerfile`

```dockerfile
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["MatchDayHub.csproj", "."]
RUN dotnet restore "MatchDayHub.csproj"
COPY . .
RUN dotnet build "MatchDayHub.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MatchDayHub.csproj" -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "MatchDayHub.dll"]
```

### Crear docker-compose.yml

```yaml
version: '3.8'

services:
  matchdayhub:
    build: .
    ports:
      - "5000:5000"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
    volumes:
      - ./logs:/app/logs
```

### Ejecutar con Docker

```bash
# Build
docker build -t matchdayhub:latest .

# Run
docker run -p 5000:5000 matchdayhub:latest

# Con docker-compose
docker-compose up -d
```

---

## ??? Opción 2: IIS (Windows)

### Requisitos

- Windows Server 2019+ con IIS
- .NET Hosting Bundle instalado

### Pasos

1. **Publicar la aplicación**
```bash
dotnet publish -c Release -o ./publish
```

2. **Copiar archivos a servidor**
```powershell
Copy-Item -Path "./publish/*" -Destination "C:\inetpub\wwwroot\matchdayhub" -Recurse
```

3. **Configurar en IIS**
   - Crear Application Pool (.NET CLR 10.0)
   - Crear Website pointing a carpeta publicada
   - Configurar binding (HTTP/HTTPS)

4. **Inicio**
   - IIS Manager > Start Website

---

## ?? Opción 3: Linux (Nginx + Systemd)

### Requisitos

```bash
# Ubuntu/Debian
sudo apt-get update
sudo apt-get install -y aspnetcore-runtime-10.0
```

### Pasos

1. **Publicar**
```bash
dotnet publish -c Release -o ./publish
```

2. **Copiar a servidor**
```bash
scp -r ./publish/* user@server:/opt/matchdayhub/
```

3. **Crear servicio systemd**

**Archivo**: `/etc/systemd/system/matchdayhub.service`

```ini
[Unit]
Description=MatchDayHub API
After=network.target

[Service]
Type=notify
User=matchdayhub
WorkingDirectory=/opt/matchdayhub
ExecStart=/usr/bin/dotnet /opt/matchdayhub/MatchDayHub.dll
Restart=always
RestartSec=10

[Install]
WantedBy=multi-user.target
```

4. **Habilitar servicio**
```bash
sudo systemctl enable matchdayhub
sudo systemctl start matchdayhub
```

5. **Configurar Nginx**

**Archivo**: `/etc/nginx/sites-available/matchdayhub`

```nginx
server {
    listen 80;
    server_name api.matchdayhub.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

```bash
sudo ln -s /etc/nginx/sites-available/matchdayhub /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

---

## ?? Configuración de Seguridad

### Variables de Entorno (Production)

**Archivo**: `.env.production`

```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=https://+:7000;http://+:5000
ASPNETCORE_Kestrel__Certificates__Default__Path=/app/certs/certificate.pfx
ASPNETCORE_Kestrel__Certificates__Default__Password=your_password
LOG_LEVEL=Warning
```

### Program.cs para Producción

```csharp
if (!app.Environment.IsDevelopment())
{
    // Deshabilitar Swagger en producción
    // Solo mapear endpoints esenciales
    app.UseExceptionHandler("/error");
    app.UseHsts();
}
```

### HTTPS (Let's Encrypt)

```bash
# Certbot en Linux
sudo apt-get install certbot python3-certbot-nginx
sudo certbot certonly --nginx -d api.matchdayhub.com

# Configurar renovación automática
sudo systemctl enable certbot.timer
```

---

## ?? Monitoreo y Logs

### Estructura de Logs

```csharp
// En Program.cs
builder.Logging.AddConsole();
builder.Logging.AddFile("logs/app-{Date}.txt");
```

### Salud de la Aplicación

```csharp
// Health Check
builder.Services.AddHealthChecks();
app.MapHealthChecks("/health");
```

**URL**: `http://api.matchdayhub.com/health`

---

## ?? Escala y Performance

### Sugerencias

1. **Caché**
   - Implementar Redis para datos frecuentes

2. **Base de Datos**
   - Migrar de en-memoria a SQL Server/PostgreSQL

3. **CDN**
   - Usar Cloudflare para assets estáticos

4. **Load Balancing**
   - NGINX o Azure Load Balancer

### Ejemplo: Múltiples Instancias

```yaml
version: '3.8'

services:
  matchdayhub-1:
    build: .
    ports:
      - "5001:5000"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production

  matchdayhub-2:
    build: .
    ports:
      - "5002:5000"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production

  nginx:
    image: nginx:latest
    ports:
      - "80:80"
    volumes:
      - ./nginx.conf:/etc/nginx/nginx.conf
    depends_on:
      - matchdayhub-1
      - matchdayhub-2
```

---

## ?? CI/CD Pipeline

### GitHub Actions

**Archivo**: `.github/workflows/deploy.yml`

```yaml
name: Deploy

on:
  push:
    branches: [ main ]

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v2
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v1
      with:
        dotnet-version: '10.0.x'
    
    - name: Restore
      run: dotnet restore
    
    - name: Build
      run: dotnet build --configuration Release
    
    - name: Publish
      run: dotnet publish -c Release -o ./publish
    
    - name: Deploy to Server
      run: |
        scp -r ./publish/* user@server:/opt/matchdayhub/
        ssh user@server 'sudo systemctl restart matchdayhub'
```

---

## ? Checklist de Despliegue

- [ ] Aplicación compilada en Release
- [ ] Variables de entorno configuradas
- [ ] HTTPS/Certificados configurados
- [ ] Base de datos migrada (si aplica)
- [ ] Logs configurados
- [ ] Health checks funcionando
- [ ] Tests pasando
- [ ] Documentación actualizada
- [ ] Backups configurados
- [ ] Monitoreo configurado
- [ ] Plan de rollback preparado

---

## ?? Troubleshooting Despliegue

### Aplicación no inicia

```bash
# Ver logs
journalctl -u matchdayhub -f

# Verificar puerto
netstat -tuln | grep 5000

# Verificar .NET
dotnet --version
```

### Puerto en uso

```bash
# Windows
netstat -ano | findstr :5000
taskkill /PID <PID> /F

# Linux
lsof -i :5000
kill -9 <PID>
```

### Certificado SSL vencido

```bash
# Renovar Let's Encrypt
sudo certbot renew --force-renewal
```

---

## ?? Recursos Recomendados

- [Microsoft - Deploy ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/)
- [Docker Best Practices](https://docs.docker.com/develop/dev-best-practices/)
- [Let's Encrypt](https://letsencrypt.org/)
- [NGINX](https://nginx.org/)

---

¡Listo para producción! ??
