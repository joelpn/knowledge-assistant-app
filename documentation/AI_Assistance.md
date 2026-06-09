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

## Notas

- Toda la asistencia se realizó sobre código local; ningún dato sensible se compartió con servicios cloud.
- El asistente OpenCode operó exclusivamente en entorno local (terminal + herramientas del sistema).
- No se utilizaron asistentes basados en cloud (GitHub Copilot, ChatGPT) para este proyecto.
