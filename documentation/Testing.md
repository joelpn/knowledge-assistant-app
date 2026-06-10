# Testing Strategy

## Enfoque General

El proyecto sigue la pirámide de pruebas clásica para aplicaciones .NET, priorizando pruebas unitarias rápidas sobre las de integración y e2e.

## Niveles de Prueba

### 1. Pruebas Unitarias (Dominio + Aplicación)

- **Framework:** xUnit (recomendado)
- **Cobertura:** Entidades del dominio, reglas de negocio, casos de uso
- **Mocking:** Moq / NSubstitute para aislar dependencias de infraestructura

```bash
# Ejecutar pruebas unitarias
dotnet test --filter "Category=Unit"
```

### 2. Pruebas de Integración (Infrastructure)

- **Base de datos:** SQL Server en Docker + `Microsoft.EntityFrameworkCore.InMemory` para pruebas rápidas
- **Ollama:** Mock de `HttpClient` para simular respuestas del LLM
- **Background Service:** Pruebas con `IHostedService` usando `CancellationToken` controlado

```bash
# Ejecutar pruebas de integración
dotnet test --filter "Category=Integration"
```

### 3. Pruebas de API (Controllers)

- **Herramienta:** `Microsoft.AspNetCore.Mvc.Testing` (TestServer / WebApplicationFactory)
- **Autenticación:** No implementada aún (fase inicial)
- **Validación:** Pruebas de contratos (status codes, formato JSON, schemas)

```bash
# Ejecutar pruebas de API
dotnet test --filter "Category=Api"
```

### 4. Pruebas End-to-End (Frontend + Backend)

- **Frontend:** Karma + Jasmine (configuración por defecto de Angular CLI)
- **E2E:** Playwright o Cypress (pendiente de configurar)

```bash
# Pruebas unitarias de Angular
cd knowledge-assistant-front
ng test

# Build de producción
ng build
```

## Proyectos de Prueba

```
tests/
├── KnowledgeAssistant.Tests/             # Tests unificados (existente)
│   ├── KnowledgeServiceTests.cs          # Servicios de aplicación
│   ├── OllamaClientTests.cs              # Cliente HTTP de Ollama (mockeado)
│   ├── AiEnrichmentServiceTests.cs       # Servicios de enriquecimiento IA
│   └── KnowledgeControllerTests.cs       # Controladores de API
└── knowledge-assistant-front/src/app/    # Tests in-line junto a componentes
    ├── services/knowledge.service.spec.ts
    ├── components/dashboard/dashboard.component.spec.ts
    ├── components/knowledge-detail/knowledge-detail.component.spec.ts
    └── components/create-dialog/create-dialog.component.spec.ts
```

## Configuración de Pruebas en CI/CD

- **Comando único para todas las pruebas:**
  ```bash
  dotnet test
  ```
- **Parámetros recomendados:**
  ```bash
  dotnet test --configuration Release --verbosity normal --logger "trx;LogFileName=test_results.trx"
  ```

## Estado Actual

### Backend (53 tests — xUnit + Moq)
- [x] Proyecto `KnowledgeAssistant.Tests` creado con 5 test classes
- [x] `KnowledgeServiceTests` (11 tests): CRUD, AnswerQuestion, sanitización, errores
- [x] `OllamaClientTests` (6 tests): respuesta OK, HTTP error, JSON inválido, payload, configuración
- [x] `AiEnrichmentServiceTests` (5 tests): summary, classification, recommendations, error propagation
- [x] `KnowledgeControllerTests` (11 tests): GetAll, GetById, Create, Update, Delete, Answer, errores HTTP
- [x] `ValidatorTests` (20 tests) — CreateKnowledgeRecordDtoValidator (9), UpdateKnowledgeRecordDtoValidator (5), AiQueryDtoValidator (6): reglas de negocio, sanitización, control chars, XSS

```bash
# Ejecutar todas las pruebas backend
dotnet test KnowledgeAssistant.Tests

# Resultado: 53 passed, 0 failed
```

### Frontend (Karma + Jasmine — pendiente de entorno ChromeHeadless)
- [x] `knowledge.service.spec.ts` (8 tests): getAll con paginación/búsqueda, CRUD, answerQuestion
- [x] `dashboard.component.spec.ts` (10 tests): init, load, pagination, delete, AI status, error handling
- [x] `knowledge-detail.component.spec.ts` (10 tests): load, edit, delete, Q&A, error states
- [x] `create-dialog.component.spec.ts` (6 tests): form validation, save, error, trim

> ⚠️ Los tests frontend están escritos y compilan correctamente (`tsc --noEmit` sin errores), pero requieren ChromeHeadless para ejecutarse en CI.
