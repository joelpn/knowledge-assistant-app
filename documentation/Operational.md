# Operational Guide

## Requisitos del Sistema

- **.NET SDK 8.0** — [Descargar](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 20+** — [Descargar](https://nodejs.org/)
- **Docker Engine** — [Instalar](https://docs.docker.com/engine/install/)
- **Angular CLI 18** — `npm install -g @angular/cli`
- **Ollama** — [Instalar](https://ollama.ai/) + modelo `qwen2.5-coder`

## Inicio Rápido

### 1. Base de Datos (SQL Server en Docker)

```bash
docker run -e "ACCEPT_EULA=Y" \
           -e "MSSQL_SA_PASSWORD=Knowledge@2024" \
           -p 1433:1433 \
           --name sqlserver-knowledge \
           -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Backend (.NET 8)

```bash
# Herramienta EF (si no está instalada)
dotnet tool install --global dotnet-ef

# Migraciones
dotnet ef database update \
    --project KnowledgeAssistant.Infrastructure \
    --startup-project KnowledgeAssistant.API

# Ejecutar API (perfil HTTP)
dotnet run --project KnowledgeAssistant.API
```

API disponible en `http://localhost:5021/swagger`.

### 3. Frontend (Angular 18)

```bash
cd knowledge-assistant-front
npm install
ng serve
```

Frontend disponible en `http://localhost:4200`.

### 4. Ollama

```bash
ollama pull qwen2.5-coder
```

## Comandos Útiles

### Docker

```bash
# Ver contenedores activos
docker ps

# Ver logs de SQL Server
docker logs sqlserver-knowledge

# Detener y eliminar contenedor
docker stop sqlserver-knowledge && docker rm sqlserver-knowledge
```

### Migraciones EF

```bash
# Crear nueva migración
dotnet ef migrations add <Nombre> \
    --project KnowledgeAssistant.Infrastructure \
    --startup-project KnowledgeAssistant.API

# Revertir última migración
dotnet ef migrations remove \
    --project KnowledgeAssistant.Infrastructure \
    --startup-project KnowledgeAssistant.API

# Generar script SQL
dotnet ef migrations script \
    --project KnowledgeAssistant.Infrastructure \
    --startup-project KnowledgeAssistant.API
```

### .NET

```bash
# Restaurar paquetes
dotnet restore

# Compilar
dotnet build

# Ejecutar con perfil específico
dotnet run --project KnowledgeAssistant.API --launch-profile https
```

## Solución de Problemas

| Problema | Causa | Solución |
|----------|-------|----------|
| `dotnet-ef` no encontrado | Herramienta global no instalada o no en PATH | `dotnet tool install --global dotnet-ef` y `export PATH="$PATH:$HOME/.dotnet/tools"` |
| `Conflict. The container name is already in use` | Contenedor previo no eliminado | `docker rm sqlserver-knowledge` |
| `Permission denied while trying to connect to Docker API` | Usuario sin permisos Docker | `sudo usermod -aG docker $USER && newgrp docker` |
| No se puede conectar a SQL Server | Contenedor no iniciado o contraseña incorrecta | Verificar `docker ps` y credenciales en `appsettings.json` |

## Variables de Conexión

| Propósito | Valor |
|-----------|-------|
| SQL Server | `Server=localhost,1433;Database=KnowledgeAssistantDb;User Id=sa;Password=Knowledge@2024;TrustServerCertificate=True` |
| Ollama API | `http://localhost:11434/api/generate` |
| Modelo Ollama | `qwen2.5-coder` |
