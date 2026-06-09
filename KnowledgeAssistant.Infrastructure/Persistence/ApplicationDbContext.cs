using Microsoft.EntityFrameworkCore;
using KnowledgeAssistant.Domain.Entities;

namespace KnowledgeAssistant.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<KnowledgeRecord> KnowledgeRecords => Set<KnowledgeRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<KnowledgeRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.Summary).HasMaxLength(1000);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Recommendations).HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasData(
                new KnowledgeRecord
                {
                    Id = 1,
                    Title = "Buenas Prácticas de Docker para Aplicaciones .NET",
                    Content = """
                    Docker ha revolucionado la forma en que desplegamos aplicaciones .NET al proporcionar entornos consistentes desde desarrollo hasta producción. Una imagen Docker bien construida no solo acelera los despliegues, sino que también reduce la superficie de ataque y mejora la eficiencia del registro de contenedores.

                    La primera buena práctica es utilizar multi-stage builds. En un Dockerfile para una aplicación ASP.NET Core, el primer stage usa la imagen base mcr.microsoft.com/dotnet/sdk:8.0 para restaurar dependencias y compilar el proyecto. El segundo stage usa la imagen más ligera mcr.microsoft.com/dotnet/aspnet:8.0 y solo copia el binario publicado. Esto reduce el tamaño final de la imagen de varios cientos de MB a aproximadamente 200 MB.

                    La segunda práctica es evitar ejecutar contenedores como root. .NET 8 ya configura el usuario app por defecto en las imágenes aspnet, pero es crucial verificar que el Dockerfile no sobrescriba este comportamiento. Ejecutar como root dentro del contenedor expone la aplicación a escalamiento de privilegios si un atacante logra comprometer el proceso.

                    La tercera práctica es el uso de health checks. Tanto Docker como Kubernetes pueden monitorear la salud de los contenedores mediante instrucciones HEALTHCHECK en el Dockerfile o mediante liveness y readiness probes en los manifiestos de Kubernetes. En .NET, se recomienda usar el middleware de health checks que viene incluido en ASP.NET Core y exponer un endpoint como /health que el orquestador pueda consultar periódicamente.

                    Otra práctica esencial es el manejo adecuado de secretos. Nunca deben incluirse contraseñas o cadenas de conexión directamente en el Dockerfile. En su lugar, se deben usar variables de entorno inyectadas en tiempo de ejecución, o mejor aún, usar secretos de Docker Swarm o Kubernetes Secrets. En desarrollo, Docker Compose con un archivo .env es aceptable, pero en producción se deben usar soluciones como HashiCorp Vault o Azure Key Vault.

                    Finalmente, es importante etiquetar las imágenes correctamente. Usar la etiqueta latest es una mala práctica porque no permite rastrear qué versión está desplegada. En su lugar, se deben usar etiquetas semánticas como 1.2.3 o el hash del commit de Git. Combinado con un registro de contenedores privado como Azure Container Registry o Docker Hub, esto permite rollbacks rápidos y trazabilidad completa.
                    """,
                    CreatedAt = new DateTime(2026, 6, 9, 12, 0, 0, DateTimeKind.Utc),
                },
                new KnowledgeRecord
                {
                    Id = 2,
                    Title = "Implementación de CQRS con MediatR en .NET 8",
                    Content = """
                    CQRS (Command Query Responsibility Segregation) es un patrón arquitectónico que separa las operaciones de lectura de las operaciones de escritura en un sistema. En lugar de usar un único modelo de dominio para ambas operaciones, CQRS define dos modelos distintos: el modelo de comandos para mutations y el modelo de consultas para lecturas. Esta separación permite optimizar cada lado de forma independiente y es especialmente útil en dominios complejos.

                    En el ecosistema .NET, la implementación más común de CQRS utiliza la librería MediatR, creada por Jimmy Bogard. MediatR implementa el patrón Mediator, actuando como un bus que desacopla los emisores de comandos y queries de sus manejadores. Cada comando o query es una clase simple que implementa IRequest<TResponse>, y cada manejador es una clase que implementa IRequestHandler<TRequest, TResponse>.

                    Un ejemplo típico es un comando CreateOrderCommand que contiene los datos necesarios para crear un pedido. Su manejador CreateOrderCommandHandler valida el comando, aplica las reglas de negocio, persiste la entidad y publica eventos de dominio. Por otro lado, una query GetOrderQuery simplemente consulta la base de datos y devuelve un DTO optimizado para la vista, sin lógica de negocio.

                    Los beneficios de CQRS incluyen: escalabilidad independiente (los reads pueden escalar de forma distinta a los writes), modelos de datos optimizados (tablas desnormalizadas para lecturas rápidas), y seguridad granular (se pueden aplicar políticas diferentes a comandos y queries). La desventaja principal es la complejidad adicional, por lo que CQRS no debe aplicarse a CRUD simples.

                    En una aplicación real, se combina CQRS con el patrón Repository para abstraer el almacenamiento, y con FluentValidation para la validación de comandos. Los pipelines de MediatR permiten añadir behavior cross-cutting como logging, validación, transacciones y caching sin modificar los manejadores individuales, siguiendo el principio de decorador.
                    """,
                    CreatedAt = new DateTime(2026, 6, 9, 12, 1, 0, DateTimeKind.Utc),
                },
                new KnowledgeRecord
                {
                    Id = 3,
                    Title = "Angular Signals: Reactividad Moderna en Angular 18",
                    Content = """
                    Angular Signals es el nuevo sistema de reactividad introducido en Angular 16 como developer preview y consolidado en Angular 17 y 18. Reemplaza el enfoque tradicional de Zone.js para la detección de cambios con un modelo basado en dependencias explícitas y pull-based, ofreciendo mejor rendimiento y un flujo de datos más predecible.

                    Un Signal es un wrapper alrededor de un valor que notifica a los consumidores cuando el valor cambia. Se crea con la función signal() y se actualiza con .set() o .update(). Los computed signals derivan su valor de otros signals y se recalculan automáticamente solo cuando sus dependencias cambian, gracias a un grafo de dependencias que Angular mantiene internamente.

                    El mayor beneficio de Signals es la detección de cambios más eficiente. Con Zone.js, Angular debía verificar todo el árbol de componentes ante cualquier evento asíncrono. Con Signals, solo los componentes que consumen signals modificados se marcan para verificación, eliminando verificaciones innecesarias. En componentes con OnPush, la integración es aún más natural.

                    En la práctica, un componente Angular con Signals se ve así: en lugar de usar propiedades simples y depender de Zone.js para detectar cambios, se declaran signals como contadores o estados. El template accede al signal llamándolo como función: {{ contador() }}. Cuando el signal cambia mediante set(), Angular actualiza solo las partes del DOM que dependen de ese signal específico.

                    Angular 18 ha mejorado significativamente la integración de Signals con el resto del framework. Ahora es posible usar signals en lugar de BehaviorSubject para compartir estado entre componentes mediante servicios, y la nueva función input() permite crear inputs basados en signals. Los effects reemplazan a los ngOnChanges para reaccionar a cambios en signals, y el nuevo modelo de formularios reactivos con signals está en desarrollo.

                    La migración desde RxJS a Signals no debe ser total ni inmediata. RxJS sigue siendo la mejor opción para flujos de eventos asíncronos como peticiones HTTP, timers o WebSockets, mientras que Signals brillan para el estado síncrono y la reactividad del template. La combinación de ambos mediante toSignal() y toObservable() permite una transición gradual y lo mejor de ambos mundos.
                    """,
                    CreatedAt = new DateTime(2026, 6, 9, 12, 2, 0, DateTimeKind.Utc),
                }
            );
        });
    }
}
