# Technical Documentation

## Stack Tecnológico

| Componente | Tecnología | Versión |
|------------|-----------|---------|
| Runtime | .NET SDK | 8.0 (fijado en `global.json`) |
| Backend Framework | ASP.NET Core | 8.0 |
| ORM | Entity Framework Core | 8.0.0 |
| Base de Datos | SQL Server 2022 (Docker) | latest (mcr.microsoft.com/mssql/server) |
| API Docs | Swashbuckle (Swagger) | 6.6.2 |
| OpenAPI | Microsoft.AspNetCore.OpenApi | 8.0.27 |
| Frontend | Angular (standalone) | 18.2.21 |
| LLM Local | Ollama | Modelo: qwen2.5-coder |
| Contenedores | Docker Engine | — |

## Configuración de Base de Datos

**Archivo:** `KnowledgeAssistant.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=KnowledgeAssistantDb;User Id=sa;Password=Knowledge@2024;TrustServerCertificate=True"
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434/api/generate",
    "Model": "qwen2.5-coder"
  }
}
```

**Script de migraciones:**
```bash
dotnet ef migrations add <NombreMigracion> \
    --project KnowledgeAssistant.Infrastructure \
    --startup-project KnowledgeAssistant.API

dotnet ef database update \
    --project KnowledgeAssistant.Infrastructure \
    --startup-project KnowledgeAssistant.API
```

## Entidad KnowledgeRecord

| Propiedad | Tipo | Requerido | Longitud Máx |
|-----------|------|-----------|--------------|
| Id | int (PK, identity) | Sí | — |
| Title | nvarchar | Sí | 200 |
| Content | nvarchar(max) | Sí | — |
| Summary | nvarchar | No | 1000 |
| Category | nvarchar | No | 100 |
| Recommendations | nvarchar | No | 2000 |
| CreatedAt | datetime2 | Sí | — |
| UpdatedAt | datetime2 | No | — |

## Perfiles de Ejecución (launchSettings.json)

| Perfil | URL | SSL |
|--------|-----|-----|
| `http` | `http://localhost:5021/swagger` | No |
| `https` | `https://localhost:7127/swagger` | Sí |

## Dependencias NuGet

### KnowledgeAssistant.API
- `Microsoft.AspNetCore.OpenApi` 8.0.27
- `Microsoft.EntityFrameworkCore.Design` 8.0.0
- `Swashbuckle.AspNetCore` 6.6.2

### KnowledgeAssistant.Infrastructure
- `Microsoft.EntityFrameworkCore` 8.0.0
- `Microsoft.EntityFrameworkCore.SqlServer` 8.0.0
- `Microsoft.EntityFrameworkCore.Tools` 8.0.0
- `Microsoft.Extensions.Hosting.Abstractions` 8.0.0

## Frontend (Angular 18)

- **Arquitectura:** Standalone components (sin NgModules)
- **Router:** Configurado con rutas vacías (pendiente de implementar)
- **Animaciones:** `provideAnimationsAsync('noop')`
- **HTTP Client:** No configurado aún (pendiente)

## Variables de Entorno

Archivo `.env` (solo como referencia, no usado en runtime):

```env
DB_CONNECTION="Server=localhost,1433;Database=KnowledgeDb;User Id=sa;Password=root;TrustServerCertificate=True"
AI_ENDPOINT="http://localhost:11434/api/generate"
AI_MODEL="qwen2.5-coder"
```

> **Nota:** La conexión real se toma de `appsettings.json` -> `ConnectionStrings:DefaultConnection` usando `KnowledgeAssistantDb`.
