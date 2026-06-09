# Knowledge Assistant

**Desarrollador:** Ing. Joel Palma Núñez — Systems Engineer & Full Stack Developer  
**Fecha:** Junio 2026  
**Stack:** .NET 8 · Angular 18 · SQL Server 2022 · Ollama (qwen2.5-coder)

Plataforma interna de análisis inteligente de documentos que integra un LLM local (Ollama) para enriquecer registros empresariales con resúmenes automáticos, clasificación temática, recomendaciones contextuales y问答 en lenguaje natural.

---

## Resumen Ejecutivo

Las organizaciones manejan volúmenes crecientes de información no estructurada (reportes, minutas, manuales, correos) que requieren horas de lectura y análisis manual. **Knowledge Assistant** resuelve este problema mediante una arquitectura moderna de software que combina **Clean Architecture** en el backend con un **motor de inferencia local de IA** (Ollama), eliminando la dependencia de servicios cloud y garantizando la privacidad de los datos empresariales.

El sistema permite a los usuarios registrar documentos de conocimiento, procesarlos de forma asíncrona mediante un **Background Service** que consume un LLM local, y obtener enriquecimiento automático en cuatro dimensiones: resumen ejecutivo, clasificación por categorías, recomendaciones estratégicas y un asistente conversacional de preguntas y respuestas sobre el contenido.

---

## Arquitectura del Sistema

La solución sigue los principios de **Clean Architecture** con 4 capas desacopladas, garantizando separación de responsabilidades, testabilidad y mantenibilidad.

```
┌─────────────────────────────────────────────────────┐
│                 KnowledgeAssistant.API               │
│           (ASP.NET Core Web API / Presentación)      │
├─────────────────────────────────────────────────────┤
│           KnowledgeAssistant.Application             │
│          (Casos de uso / Puertos / DTOs)             │
├─────────────────────────────────────────────────────┤
│         KnowledgeAssistant.Infrastructure            │
│    (EF Core · SQL Server · Ollama Client · BG Service)│
├─────────────────────────────────────────────────────┤
│              KnowledgeAssistant.Domain               │
│        (Entidades / Value Objects / Reglas de negocio)│
└─────────────────────────────────────────────────────┘
```

### Principios SOLID Aplicados

| Principio | Implementación |
|-----------|---------------|
| **S** — Single Responsibility | Cada proyecto tiene una responsabilidad única: Domain (modelado), Application (orquestación), Infrastructure (acceso a datos/IA), API (transporte HTTP). |
| **O** — Open/Closed | Las dependencias apuntan hacia adentro (Domain no conoce a nadie). Infrastructure implementa interfaces definidas en Application sin modificar su código. |
| **L** — Liskov Substitution | Los servicios de infraestructura (repositorios, cliente Ollama) sustituyen sus abstracciones sin alterar el comportamiento esperado por Application. |
| **I** — Interface Segregation | Las interfaces en Application están granuladas por caso de uso (ej. `ISummaryService`, `IClassificationService`). |
| **D** — Dependency Inversion | API e Infrastructure dependen de abstracciones (interfaces) definidas en Application, no de implementaciones concretas. La inyección de dependencias en `Program.cs` resuelve el grafo en tiempo de ejecución. |

### Flujo de Datos

```
Cliente Angular (HttpClient)
        │
        ▼
KnowledgeAssistant.API (Controllers)
        │
        ▼
KnowledgeAssistant.Application (Use Cases / Services)
        │
        ├──────────────────────────────┐
        ▼                              ▼
ApplicationDbContext (EF Core)    OllamaService (HttpClient)
        │                              │
        ▼                              ▼
   SQL Server 2022              Ollama Local (qwen2.5-coder)
   (Docker)                     http://localhost:11434/api/generate
```

---

## Guía de Instalación y Configuración Técnica

### Prerrequisitos

- .NET SDK 8.0
- Node.js 20+
- Docker Engine
- Angular CLI 18 (`npm install -g @angular/cli`)
- Ollama instalado localmente con modelo `qwen2.5-coder`

### 1. Clonar el Repositorio

```bash
git clone https://github.com/tu-organizacion/knowledge-assistant.git
cd knowledge-assistant
```

### 2. Levantar SQL Server con Docker

```bash
docker run -e "ACCEPT_EULA=Y" \
           -e "MSSQL_SA_PASSWORD=Knowledge@2024" \
           -p 1433:1433 \
           --name sqlserver-knowledge \
           -d mcr.microsoft.com/mssql/server:2022-latest
```

### 3. Configurar y Ejecutar el Backend (.NET 8)

```bash
# Restaurar paquetes y aplicar migraciones
dotnet restore
dotnet ef database update --project KnowledgeAssistant.Infrastructure \
                          --startup-project KnowledgeAssistant.API

# Ejecutar la API
dotnet run --project KnowledgeAssistant.API
```

La API estará disponible en `http://localhost:5021/swagger` (perfil HTTP) o `https://localhost:7127/swagger` (perfil HTTPS).

### 4. Configurar y Ejecutar el Frontend (Angular 18)

```bash
cd knowledge-assistant-front
npm install
ng serve
```

La aplicación estará disponible en `http://localhost:4200`.

### 5. Verificar Ollama

```bash
# Asegurarse de que el modelo esté descargado
ollama pull qwen2.5-coder

# Verificar que el servidor responda
curl http://localhost:11434/api/generate -d '{
  "model": "qwen2.5-coder",
  "prompt": "Hola",
  "stream": false
}'
```

---

## Estrategia e Integración de IA

El sistema integra un **Large Language Model (LLM)** local mediante **Ollama**, eliminando la dependencia de servicios cloud y garantizando la privacidad y soberanía de los datos empresariales.

### Mecanismo de Consumo

La comunicación con el LLM se realiza mediante **llamadas HTTP nativas** con `HttpClient` hacia el endpoint local de Ollama:

```
POST http://localhost:11434/api/generate
Content-Type: application/json

{
  "model": "qwen2.5-coder",
  "prompt": "Instrucción específica + contenido del documento",
  "stream": false,
  "options": {
    "temperature": 0.3,
    "max_tokens": 1024
  }
}
```

### Background Service (IHostedService)

Un servicio de background nativo de .NET ejecuta un ciclo cada **20 segundos** para procesar registros pendientes:

1. Consulta los registros en la base de datos cuyo campo `Summary` sea `NULL`.
2. Para cada registro pendiente, construye un prompt contextualizado con el título y contenido del documento.
3. Envía la solicitud al LLM local y parsea la respuesta JSON.
4. Actualiza el registro en la base de datos con el resultado del enriquecimiento.

### Capacidades de IA Implementadas

| Capacidad | Descripción | Prompt Estratégico |
|-----------|-------------|--------------------|
| **Resumen Automático** | Genera un resumen ejecutivo conciso del contenido del documento. | *"Resume el siguiente texto en 3-5 líneas destacando los puntos clave:"* |
| **Clasificación Temática** | Asigna una categoría (Técnica, Financiera, Legal, Recursos Humanos, Operaciones, Estrategia). | *"Clasifica el siguiente contenido en una de estas categorías: ..."* |
| **Recomendaciones** | Sugiere acciones basadas en el análisis del contenido. | *"Genera 3 recomendaciones accionables basadas en el siguiente texto:"* |
| **Preguntas y Respuestas** | Asistente conversacional que responde preguntas del usuario sobre el documento. | *"Responde la siguiente pregunta basándote únicamente en el contenido del documento:"* |

### Justificación de la Arquitectura de IA

- **Privacidad Total:** Los datos nunca salen de la infraestructura local.
- **Latencia Controlada:** Sin dependencia de redes externas ni límites de rate limiting.
- **Costo Cero por Token:** Sin costos variables de API cloud.
- **Personalización:** Posibilidad de ajustar el modelo base con fine-tuning sobre datos del dominio.

---

## Estructura del Repositorio

```
knowledge-assistant/
│
├── KnowledgeAssistant.sln              # Solución de Visual Studio / .NET
├── KnowledgeAssistant.slnx             # Formato de solución compatible con VS
├── global.json                         # Fijación de versión del SDK (8.0)
│
├── KnowledgeAssistant.Domain/          # Capa de Dominio
│   └── Entities/
│       └── KnowledgeRecord.cs          # Entidad principal (Id, Title, Content, Summary, Category, Recommendations, CreatedAt, UpdatedAt, RowVersion)
│
├── KnowledgeAssistant.Application/     # Capa de Aplicación
│   ├── DTOs/                           # CreateKnowledgeRecordDto, UpdateKnowledgeRecordDto, KnowledgeRecordDto, AiQueryDto
│   ├── Interfaces/                     # IKnowledgeService, IKnowledgeRecordRepository, IAiEnrichmentService, IOllamaService
│   └── Services/                       # KnowledgeService
│
├── KnowledgeAssistant.Infrastructure/  # Capa de Infraestructura
│   ├── BackgroundServices/             # KnowledgeProcessingBackgroundService
│   ├── Persistence/
│   │   ├── ApplicationDbContext.cs     # DbContext de EF Core (DbSet<KnowledgeRecord>)
│   │   └── Repositories/              # KnowledgeRecordRepository
│   ├── Migrations/
│   │   ├── 20260609184704_InitialCreate.cs
│   │   ├── 20260609184704_InitialCreate.Designer.cs
│   │   └── ApplicationDbContextModelSnapshot.cs
│   └── Services/                       # OllamaClient, AiEnrichmentService
│
├── KnowledgeAssistant.API/             # Capa de Presentación (Web API)
│   ├── Controllers/                    # KnowledgeController (GET, POST, PUT, DELETE)
│   ├── Program.cs                      # Punto de entrada, DI, Swagger, EF Core, CORS
│   ├── KnowledgeAssistant.API.csproj
│   ├── appsettings.json                # ConnectionStrings, Ollama config, CORS
│   ├── appsettings.Development.json
│   └── Properties/
│       └── launchSettings.json         # Perfiles HTTP (:5021) y HTTPS (:7127)
│
├── knowledge-assistant-front/          # Frontend Angular 18 (standalone, routing)
│   ├── angular.json
│   ├── package.json
│   ├── tsconfig.json
│   └── src/
│       ├── index.html
│       ├── main.ts
│       ├── environments/
│       │   ├── environment.ts
│       │   └── environment.development.ts
│       └── app/
│           ├── app.component.ts
│           ├── app.component.html
│           ├── app.component.scss
│           ├── app.component.spec.ts
│           ├── app.config.ts
│           ├── app.routes.ts
│           ├── components/
│           │   ├── dashboard/
│           │   ├── knowledge-detail/
│           │   └── create-dialog/
│           ├── models/
│           │   └── knowledge-record.model.ts
│           └── services/
│               └── knowledge.service.ts
│
├── documentation/                      # Documentación del proyecto
│   ├── Architecture.md                 # Clean Architecture, SOLID, flujo de datos
│   ├── Technical.md                    # Stack tecnológico, configuraciones, dependencias
│   ├── AI_Strategy.md                  # Estrategia de integración con LLM local (Ollama)
│   ├── AI_Assistance.md               # Asistencia de IA durante el desarrollo
│   ├── Operational.md                  # Operación: Docker, deployment, monitoreo
│   └── Testing.md                      # Estrategia de pruebas
│
└── README.md                           # Este archivo
```

---

## Licencia

Uso interno — Todos los derechos reservados © 2026 Ing. Joel Palma Núñez.
