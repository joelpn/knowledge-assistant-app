# Technical Documentation

## Stack Tecnológico

| Componente | Tecnología | Versión |
|------------|-----------|---------|
| Runtime | .NET SDK | 8.0 (fijado en `global.json`) |
| Backend Framework | ASP.NET Core | 8.0 |
| ORM | Entity Framework Core | 8.0.0 |
| Base de Datos | SQL Server 2022 Express (Docker) | express (mcr.microsoft.com/mssql/server) |
| API Docs | Swashbuckle (Swagger) | 6.6.2 |
| OpenAPI | Microsoft.AspNetCore.OpenApi | 8.0.27 |
| Frontend | Angular (standalone) | 18.2.21 |
| LLM Local | Ollama | Modelo: qwen2.5-coder |
| Contenedores | Docker Engine | — |

## Configuración de Base de Datos

La cadena de conexión NO está almacenada en `appsettings.json` (archivo comiteado). Debes configurarla mediante:

### Opción A: User Secrets (recomendado para desarrollo)

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
    "Server=localhost,1433;Database=KnowledgeAssistantDb;User Id=sa;Password=TuPassword;TrustServerCertificate=True"
```

### Opción B: Variable de entorno

```bash
# Linux/macOS
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=KnowledgeAssistantDb;User Id=sa;Password=TuPassword;TrustServerCertificate=True"

# Windows PowerShell
$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=KnowledgeAssistantDb;User Id=sa;Password=TuPassword;TrustServerCertificate=True"
```

### Opción C: Archivo .env (excluido del repo)

Crear archivo `.env` en la raíz del proyecto con la variable de entorno y ejecutar con un cargador de dotenv.

**Configuración de Ollama** (en `appsettings.json` — no contiene secretos):

```json
{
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
- **Router:** Configurado con rutas /dashboard y /knowledge/:id
- **Animaciones:** `provideAnimationsAsync('noop')`
- **HTTP Client:** Configurado con provideHttpClient(withFetch()) y consume environment.apiBaseUrl

## Variables de Entorno

| Variable | Propósito | Ejemplo |
|----------|-----------|---------|
| `ConnectionStrings__DefaultConnection` | Cadena de conexión a SQL Server | `Server=localhost,1433;Database=KnowledgeAssistantDb;User Id=sa;Password=MiPass;TrustServerCertificate=True` |
| `Ollama:BaseUrl` | URL del endpoint de Ollama | `http://localhost:11434/api/generate` |
| `Ollama:Model` | Modelo de IA a utilizar | `qwen2.5-coder` |

> **Nota:** El archivo `.env` está incluido en `.gitignore`. Puedes usarlo localmente pero no está soportado nativamente por .NET; se recomienda `dotnet user-secrets` para desarrollo.
