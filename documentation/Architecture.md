# Architecture

## Clean Architecture Overview

Knowledge Assistant sigue los principios de **Clean Architecture** (Robert C. Martin) con 4 capas desacopladas. La regla fundamental es que las dependencias apuntan **hacia adentro**: el Dominio no conoce nada externo, y las capas externas (Infrastructure, API) implementan contratos definidos por capas internas (Application).

```
┌─────────────────────────────────────────────────────┐
│                 KnowledgeAssistant.API               │
│           (ASP.NET Core Web API / Presentación)      │
│             Depende de: Infrastructure, Application  │
├─────────────────────────────────────────────────────┤
│           KnowledgeAssistant.Application             │
│          (Casos de uso / Puertos / DTOs)             │
│             Depende de: Domain                       │
├─────────────────────────────────────────────────────┤
│         KnowledgeAssistant.Infrastructure            │
│     (EF Core · SQL Server · Ollama Client · BG Svc)  │
│             Depende de: Application, Domain          │
├─────────────────────────────────────────────────────┤
│              KnowledgeAssistant.Domain               │
│        (Entidades / Value Objects / Reglas negocio)  │
│             Sin dependencias externas                │
└─────────────────────────────────────────────────────┘
```

## Proyectos y Referencias

| Proyecto | Tipo | Referencia a |
|----------|------|-------------|
| `KnowledgeAssistant.Domain` | Class Library | *(ninguno)* |
| `KnowledgeAssistant.Application` | Class Library | `Domain` |
| `KnowledgeAssistant.Infrastructure` | Class Library | `Application`, `Domain` |
| `KnowledgeAssistant.API` | ASP.NET Web API | `Infrastructure` (que arrastra `Application`, `Domain`) |

## Flujo de Datos

```
Cliente (Angular / Swagger / HttpClient)
        │  HTTP Request (JSON)
        ▼
KnowledgeAssistant.API (Controllers)
        │  Llama casos de uso / servicios de Application
        ▼
KnowledgeAssistant.Application (Use Cases / Interfaces)
        │
        ├──────────────────────────────────────────┐
        ▼                                          ▼
ApplicationDbContext (EF Core)        OllamaService (HttpClient)
        │                                          │
        ▼                                          ▼
   SQL Server 2022 (Docker)           Ollama Local API
   localhost:1433                     http://localhost:11434/api/generate
   Database: KnowledgeAssistantDb     Modelo: qwen2.5-coder
```

## Principios SOLID

| Principio | Aplicación |
|-----------|-----------|
| **S** — Single Responsibility | Cada proyecto tiene una responsabilidad única: Domain (modelado), Application (orquestación), Infrastructure (acceso a datos/IA), API (transporte HTTP). |
| **O** — Open/Closed | Las dependencias apuntan hacia adentro. Infrastructure implementa interfaces definidas en Application sin modificar su código. |
| **L** — Liskov Substitution | Los servicios de infraestructura (repositorios, cliente Ollama) sustituyen sus abstracciones sin alterar el comportamiento esperado. |
| **I** — Interface Segregation | Interfaces granuladas por caso de uso (`ISummaryService`, `IClassificationService`, etc.). |
| **D** — Dependency Inversion | API e Infrastructure dependen de abstracciones (interfaces en Application), no de implementaciones concretas. La inyección de dependencias en `Program.cs` resuelve el grafo en runtime. |

## Estado Actual

- [x] Scaffolding de los 4 proyectos con referencias cruzadas
- [x] Entidad `KnowledgeRecord` en Domain
- [x] `ApplicationDbContext` con configuración de entidad
- [x] Migraciones: InitialCreate, AddRowVersion, SeedData aplicadas a SQL Server
- [x] Casos de uso e interfaces en Application (IKnowledgeService, IAiEnrichmentService, IOllamaService, IKnowledgeRecordRepository)
- [x] Validadores con FluentValidation en Application
- [x] Controllers en API (KnowledgeController con CRUD + Q&A)
- [x] API Versioning (v1.0) implementado
- [x] OllamaClient + AiEnrichmentService en Infrastructure
- [x] BackgroundService con polling adaptativo (20s/60s)
- [x] Frontend funcional con Angular 18 standalone, Material UI, Dashboard, Detalle, CreateDialog
- [x] Pruebas unitarias backend (33 tests) y frontend (35 tests)
