# Operational Guide — Manual de Usuario

## Flujo de Negocio

Knowledge Assistant es una plataforma de análisis inteligente de documentos que permite gestionar registros empresariales y enriquecerlos automáticamente con Inteligencia Artificial.

### Ciclo de Vida de un Registro

```
1. USUARIO crea un registro (título + contenido)
         │
         ▼
2. Sistema guarda en BD con Summary/Category/Recommendations = NULL
         │
         ▼
3. BACKGROUND SERVICE detecta registro pendiente (cada 20s)
         │
         ▼
4. OLLAMA procesa el contenido y genera:
   ├── Resumen inteligente
   ├── Clasificación automática (6 categorías)
   └── Recomendaciones estratégicas
         │
         ▼
5. USUARIO consulta el resultado en la UI
   ├── Dashboard con tabla paginada
   ├── Detalle con pestañas (Contenido, Resumen, Recomendaciones)
   └── Chat Q&A en lenguaje natural sobre el documento
```

---

## 2. Casos de Uso Principales

### CU-01: Crear un Registro

| Actor | Usuario registrado |
|-------|-------------------|
| Precondición | El usuario está en el Dashboard |
| Flujo Principal | 1. Click en "Nuevo registro" 2. Completa título y contenido 3. Click "Guardar" |
| Resultado | El registro aparece en la tabla con estado "Procesando en segundo plano..." |
| Validaciones | Título obligatorio (máx 200 chars), Contenido obligatorio (máx 10000 chars), sin HTML tags |

### CU-02: Consultar Registros (Dashboard)

| Actor | Usuario |
|-------|---------|
| Precondición | El usuario accede a `/dashboard` |
| Flujo Principal | 1. Visualiza tabla paginada 2. Puede buscar por título/contenido 3. Puede filtrar por categoría |
| Resultado | Tabla actualizada con registros filtrados |
| Paginación | 5, 10 o 25 registros por página |

### CU-03: Ver Detalle + Resultados IA

| Actor | Usuario |
|-------|---------|
| Precondición | Hay registros en el sistema |
| Flujo Principal | 1. Click en una fila del Dashboard 2. Visualiza el detalle con pestañas 3. Espera a que la IA procese (auto-refresh cada 10s) |
| Resultado | Pestañas: Contenido original, Resumen IA, Recomendaciones IA |
| Extensión | Chat Q&A: escribe una pregunta y recibe respuesta contextual |

### CU-04: Editar un Registro

| Actor | Usuario |
|-------|---------|
| Precondición | Usuario está en el Detalle del registro |
| Flujo Principal | 1. Click "Editar" 2. Modifica título y/o contenido 3. Click "Guardar" |
| Resultado | Registro actualizado en BD |

### CU-05: Eliminar un Registro

| Actor | Usuario |
|-------|---------|
| Precondición | Usuario está en Dashboard o Detalle |
| Flujo Principal | 1. Click en ícono/botón eliminar 2. Diálogo de confirmación 3. Confirmar |
| Resultado | Registro eliminado permanentemente |

### CU-06: Consultar con IA (Q&A)

| Actor | Usuario |
|-------|---------|
| Precondición | El registro tiene contenido y la IA está disponible |
| Flujo Principal | 1. Ir a Detalle del registro 2. En la sección "Consulta interactiva" 3. Escribir pregunta 4. Click "Enviar" o Enter |
| Resultado | La IA responde basándose en el contenido del documento |

---

## 3. Pantallas Principales

### 3.1 Dashboard (Base de Conocimiento)

```
┌─────────────────────────────────────────────────────────┐
│  Base de Conocimiento         [🔄 Refrescar] [+ Nuevo]  │
├─────────────────────────────────────────────────────────┤
│  [🔍 Buscar...]                [📁 Categoría: Todas ▼]  │
├─────────────────────────────────────────────────────────┤
│  Título           Categoría   IA         Creado      🗑️ │
│  ───────────────────────────────────────────────────── │
│  Buenas Práct...  Técnica    ✅ Procesado  09/06/2026  🗑️ │
│  CQRS con Med...  —          ⏳ Proces...  09/06/2026  🗑️ │
│  Angular Sign...  —          ⏳ Proces...  09/06/2026  🗑️ │
│  ───────────────────────────────────────────────────── │
│  < 1 2 3 ... >                                        │
└─────────────────────────────────────────────────────────┘
```

**Elementos:**
- Indicador de procesamiento IA (spinning cuando hay registros pendientes)
- Campo de búsqueda con debounce (400ms)
- Filtro por categoría (6 opciones + "Todas")
- Tabla paginada con columnas: Título, Categoría, Estado IA, Fecha, Acciones
- Botón "Nuevo registro" abre diálogo de creación
- Filas clickeables navegan al Detalle

### 3.2 Detalle de Registro

```
┌─────────────────────────────────────────────────────────┐
│  ← Volver al listado     [🔄] [✏️ Editar] [🗑️ Eliminar]  │
├─────────────────────────────────────────────────────────┤
│  📄 Título del Documento                                │
│  🏷️ Categoría | 📅 Creado: 09/06/2026                  │
├─────────────────────────────────────────────────────────┤
│  ┌─────────────────────────────────────────────────┐    │
│  │ [Contenido original] [Resumen] [Recomendaciones]│    │
│  │                                                 │    │
│  │  Texto completo del documento...                │    │
│  │                                                 │    │
│  └─────────────────────────────────────────────────┘    │
├─────────────────────────────────────────────────────────┤
│  🤖 Consulta interactiva                                │
│  ¿Qué quieres saber sobre este documento?               │
│  [Escribe tu pregunta..._____________] [📤 Enviar]      │
└─────────────────────────────────────────────────────────┘
```

**Elementos:**
- Botones de acción: Refrescar, Editar (inline), Eliminar (con confirmación)
- Pestañas: Contenido original, Resumen IA, Recomendaciones IA
- Auto-refresh cada 10s mientras la IA procesa
- Sección Q&A con input y respuesta contextual

### 3.3 Diálogo de Creación

```
┌─────────────────────────────────┐
│  Nuevo registro                  │
├─────────────────────────────────┤
│  Título                          │
│  ┌─────────────────────────────┐│
│  │ Ej: ¿Qué es Angular?        ││
│  └─────────────────────────────┘│
│  Contenido                      │
│  ┌─────────────────────────────┐│
│  │ Describe el contenido...    ││
│  │                             ││
│  │                             ││
│  └─────────────────────────────┘│
├─────────────────────────────────┤
│  [Cancelar]          [💾 Guardar]│
└─────────────────────────────────┘
```

**Elementos:**
- Campos con validación en tiempo real
- Botón Guardar con spinner de carga
- Manejo de errores con mensaje visible

---

## 4. Automatización (Background Service)

El sistema incluye un servicio background que procesa automáticamente los registros no enriquecidos:

| Aspecto | Detalle |
|---------|---------|
| **Intervalo activo** | Cada 20 segundos (si hay registros pendientes) |
| **Intervalo inactivo** | Cada 60 segundos (si no hay registros pendientes) |
| **Procesamiento** | Por cada registro: genera resumen, clasificación y recomendaciones |
| **Aislamiento** | Cada registro en try-catch independiente; un fallo no detiene el lote |
| **Concurrencia** | Utiliza RowVersion ([Timestamp]) para control de concurrencia optimista |
| **Visualización** | La UI muestra "Procesando en segundo plano..." con spinner |

---

## 5. Solución de Problemas

| Problema | Causa | Solución |
|----------|-------|----------|
| Error 503 en Q&A | Ollama no disponible o timeout | Verificar `ollama list` y que el servidor esté corriendo |
| Tabla vacía | Sin registros o filtro muy restrictivo | Limpiar búsqueda/filtros o crear nuevo registro |
| "Procesando..." permanente | BackgroundService no ejecutándose | Verificar que el contenedor Docker de SQL Server esté activo |
| Error de conexión BD | SQL Server no iniciado o credenciales incorrectas | `docker ps` y verificar `ConnectionStrings__DefaultConnection` |
| CORS bloqueado | Backend no iniciado o puerto incorrecto | Verificar que la API corra en `http://localhost:5021` |
