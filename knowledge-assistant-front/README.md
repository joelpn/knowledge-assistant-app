# KnowledgeAssistantFront

Frontend Angular 18 del proyecto Knowledge Assistant — interfaz de gestión y consulta de documentos con enriquecimiento por IA (Ollama).

## Requisitos

- Node.js 20+
- Angular CLI 18 (`npm install -g @angular/cli`)

## Desarrollo

```bash
npm install
ng serve
```

La aplicación se sirve en `http://localhost:4200` y se comunica con la API en `http://localhost:5021/api/knowledge` (configurado en `src/environments/`).

## Build

```bash
ng build
```

Los artefactos se generan en `dist/`.

## Tests unitarios

```bash
ng test
```

Ejecuta los tests via Karma (requiere ChromeHeadless).
