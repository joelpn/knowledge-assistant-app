# AI Assistance

Este documento registra cómo se utilizó inteligencia artificial (asistentes de código) durante el desarrollo del proyecto.

## Herramientas Utilizadas

- **OpenCode** — Asistente de código en terminal para scaffolding, debugging y generación de documentación.
- **Ollama (qwen2.5-coder)** — Modelo local utilizado para tareas auxiliares de generación y revisión de código.

## Tareas Asistidas por IA

| Tarea | Herramienta | Descripción |
|-------|-----------|-------------|
| Scaffolding de Clean Architecture | OpenCode | Generación de proyectos, referencias cruzadas y estructura de capas |
| Configuración de Docker (SQL Server) | OpenCode | Comandos para levantar contenedor, solución de conflictos de puertos/nombres |
| Migraciones EF Core | OpenCode | Generación y aplicación de migración inicial |
| Documentación técnica | OpenCode | Generación y actualización de archivos de documentación |
| Debugging | OpenCode | Identificación de errores de conexión Docker, configuración de PATH para `dotnet-ef` |

## Validación de Calidad del Código Generado

Para asegurar que el código generado por IA cumple con los estándares del proyecto, se aplicaron los siguientes controles:

| Control | Método | Herramienta |
|---------|--------|-------------|
| **Compilación** | Verificar que `dotnet build` y `ng build` produzcan 0 errores | .NET SDK, Angular CLI |
| **Análisis estático** | Ejecutar `npx tsc --noEmit` para detectar errores de tipos | TypeScript Compiler |
| **Pruebas unitarias** | Ejecutar `dotnet test` para validar comportamiento | xUnit + Moq |
| **Convenciones del proyecto** | Revisión manual de patrones (records, inyección funcional, Clean Architecture) | Revisión por pares |
| **Seguridad** | Verificación de que no se hardcodeen secretos ni se expongan configuraciones sensibles | dotnet user-secrets |

## Notas

- Toda la asistencia se realizó sobre código local; ningún dato sensible se compartió con servicios cloud.
- El asistente OpenCode operó exclusivamente en entorno local (terminal + herramientas del sistema).
- No se utilizaron asistentes basados en cloud (GitHub Copilot, ChatGPT) para este proyecto.
