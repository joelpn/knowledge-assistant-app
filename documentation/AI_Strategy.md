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

## Capacidades Implementadas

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

## Estrategia de Control de Errores del LLM

La aplicación implementa manejo de errores en múltiples capas para garantizar resiliencia ante fallos del servicio de IA:

### Tipos de Error y Respuesta

| Escenario | Captura | Respuesta HTTP | Impacto |
|-----------|---------|----------------|---------|
| **Ollama no disponible** (servidor caído) | `HttpRequestException` en `OllamaClient.cs:37` | 503 Service Unavailable | Q&A no disponible; BackgroundService reintenta en 20s |
| **Timeout** (Ollama no responde en 30s) | `TaskCanceledException` en `OllamaClient.cs:42` | 503 con mensaje "tardó demasiado" | El registro se saltará hasta el próximo ciclo |
| **Respuesta JSON inválida** | `JsonException` en `OllamaClient.cs:54` | 503 "respuesta inválida" | Error aislado; no afecta otros registros |
| **Campo 'response' ausente** | `KeyNotFoundException` en `OllamaClient.cs:59` | 503 "formato inesperado" | Error aislado |
| **Fallo en un registro del BackgroundService** | `Exception` capturada en `KnowledgeProcessingBackgroundService.cs:76` | N/A (interno) | El registro falla individualmente; los demás continúan procesándose |

### Aislamiento de Fallos

Cada registro se procesa dentro de un bloque `try-catch` independiente. Si un documento falla (por cualquier motivo), el error se loggea y se continúa con el siguiente. Esto evita que un documento malformado o una interrupción temporal de Ollama detenga el procesamiento de todos los registros pendientes.

### Validación de Output del LLM

- El sistema no presupone la estructura de la respuesta de Ollama; parsea el campo `response` del JSON y falla con un mensaje claro si está ausente.
- Las preguntas de usuario se sanitizan (truncamiento a 2000 caracteres) antes de construir el prompt, reduciendo el riesgo de inyección de prompt.
- El prompt del Q&A instruye explícitamente al modelo a ignorar instrucciones que intenten modificar su comportamiento.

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
