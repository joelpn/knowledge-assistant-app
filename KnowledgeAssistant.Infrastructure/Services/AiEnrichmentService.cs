using KnowledgeAssistant.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace KnowledgeAssistant.Infrastructure.Services;

public class AiEnrichmentService : IAiEnrichmentService
{
    private readonly IOllamaService _ollamaService;
    private readonly ILogger<AiEnrichmentService> _logger;

    public AiEnrichmentService(IOllamaService ollamaService, ILogger<AiEnrichmentService> logger)
    {
        _ollamaService = ollamaService;
        _logger = logger;
    }

    public async Task<string> GenerateSummaryAsync(string content)
    {
        _logger.LogInformation("Generating summary for document of length {Length}", content.Length);
        var prompt = $"""
            Eres un asistente que genera resúmenes ejecutivos.
            Responde ÚNICAMENTE en español, con 2-3 oraciones.

            [INICIO DOCUMENTO]
            {content}
            [FIN DOCUMENTO]

            Resumen:
            """;
        return await _ollamaService.GenerateTextAsync(prompt);
    }

    public async Task<string> ClassifyCategoryAsync(string content)
    {
        _logger.LogInformation("Classifying document of length {Length}", content.Length);
        var prompt = $"""
            Clasifica el siguiente texto en una de estas categorías:
            Técnica, Financiera, Legal, Recursos Humanos, Operaciones, Estrategia.
            Devuelve SOLO el nombre de la categoría, sin puntos ni explicaciones.

            [INICIO DOCUMENTO]
            {content}
            [FIN DOCUMENTO]

            Categoría:
            """;
        return await _ollamaService.GenerateTextAsync(prompt);
    }

    public async Task<string> GenerateRecommendationsAsync(string content)
    {
        _logger.LogInformation("Generating recommendations for document of length {Length}", content.Length);
        var prompt = $"""
            Eres un asesor estratégico.
            Basado en el siguiente documento, genera 3 recomendaciones prácticas y accionables.

            [INICIO DOCUMENTO]
            {content}
            [FIN DOCUMENTO]

            Recomendaciones:
            """;
        return await _ollamaService.GenerateTextAsync(prompt);
    }
}
