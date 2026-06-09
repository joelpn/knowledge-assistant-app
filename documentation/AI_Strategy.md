# AI Strategy

## Visión General

Knowledge Assistant integra un **Large Language Model (LLM)** local mediante **Ollama** para enriquecer automáticamente los registros de conocimiento empresarial. La estrategia prioriza **privacidad total de datos**, **latencia controlada** y **costo cero por inferencia** al ejecutarse completamente en infraestructura local.

## Modelo Seleccionado: `qwen2.5-coder`

| Característica | Detalle |
|---------------|---------|
| **Modelo** | Qwen 2.5 Coder |
| **Parámetros** | ~7B |
| **Cuantización** | Q4_K_M (por defecto en Ollama) |
| **Caso de uso** | Resumen, clasificación, recomendaciones y Q&A sobre documentos |
| **Descarga** | `ollama pull qwen2.5-coder` |

## Endpoint de Inferencia

La comunicación se realiza mediante HTTP nativo (`HttpClient`) hacia la API local de Ollama:

```
POST http://localhost:11434/api/generate
Content-Type: application/json

{
  "model": "qwen2.5-coder",
  "prompt": "<instrucción específica>\n\n<contenido del documento>",
  "stream": false,
  "options": {
    "temperature": 0.3,
    "max_tokens": 1024
  }
}
```

## Capacidades Planificadas

| Capacidad | Prompt | Output esperado |
|-----------|--------|-----------------|
| **Resumen Automático** | *"Resume el siguiente texto en 3-5 líneas destacando los puntos clave:"* | Texto corto (máx 1000 chars) |
| **Clasificación Temática** | *"Clasifica el siguiente contenido en una de estas categorías: Técnica, Financiera, Legal, RRHH, Operaciones, Estrategia"* | Categoría única |
| **Recomendaciones** | *"Genera 3 recomendaciones accionables basadas en el siguiente texto:"* | Lista de recomendaciones (máx 2000 chars) |
| **Q&A** | *"Responde la siguiente pregunta basándote únicamente en el contenido del documento:"* | Respuesta contextual |

## Pipeline de Procesamiento Asíncrono

```
[Usuario] crea un KnowledgeRecord (Summary = null)
       │
       ▼
[Background Service - IHostedService]
  Ciclo cada 20 segundos:
       │
       1. Consulta registros con Summary IS NULL
       2. Por cada registro:
          a. Construye prompt con título + contenido
          b. Envía POST a Ollama /api/generate
          c. Parsea respuesta JSON
          d. Actualiza Summary, Category, Recommendations
          e. Setea UpdatedAt = DateTime.UtcNow
```

## Justificación de la Arquitectura

- **Privacidad Total:** Los datos jamás salen de la infraestructura local.
- **Latencia Controlada:** Sin dependencia de redes externas ni rate limiting.
- **Costo Cero por Token:** Sin costos variables de API cloud (OpenAI, etc.).
- **Personalización:** Posibilidad de fine-tuning del modelo base sobre datos del dominio.

## Verificación del Funcionamiento

```bash
# Verificar que el modelo esté disponible
ollama list

# Probar inferencia
curl http://localhost:11434/api/generate -d '{
  "model": "qwen2.5-coder",
  "prompt": "Resume en 1 línea: La inteligencia artificial es...",
  "stream": false
}'
```
