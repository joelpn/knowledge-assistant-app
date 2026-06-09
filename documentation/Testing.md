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

## Proyectos de Prueba Propuestos

```
tests/
├── KnowledgeAssistant.Domain.Tests/      # Pruebas unitarias de entidades
├── KnowledgeAssistant.Application.Tests/ # Pruebas de casos de uso (mocked)
├── KnowledgeAssistant.Infrastructure.Tests/ # Pruebas de integración (DB, Ollama)
├── KnowledgeAssistant.API.Tests/         # Pruebas de integración de API
└── KnowledgeAssistant.Frontend.Tests/    # Pruebas de componentes Angular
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

- [ ] Proyectos de prueba creados (pendiente)
- [ ] Pruebas unitarias de `KnowledgeRecord` (pendiente)
- [ ] Pruebas de `ApplicationDbContext` (pendiente)
- [ ] Pruebas de integración con Ollama mockeado (pendiente)
- [ ] Pruebas de API controllers (pendiente)
- [ ] Pruebas de frontend Angular (pendiente)
