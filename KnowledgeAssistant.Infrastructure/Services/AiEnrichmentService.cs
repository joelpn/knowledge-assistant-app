using KnowledgeAssistant.Application.Interfaces;

namespace KnowledgeAssistant.Infrastructure.Services;

public class AiEnrichmentService : IAiEnrichmentService
{
    private readonly IOllamaService _ollamaService;

    public AiEnrichmentService(IOllamaService ollamaService)
    {
        _ollamaService = ollamaService;
    }

    public async Task<string> GenerateSummaryAsync(string content)
    {
        var prompt = $"""
            Eres un asistente que genera resúmenes ejecutivos.
            Responde ÚNICAMENTE en español, con 2-3 oraciones.

            Documento:
            {content}

            Resumen:
            """;
        return await _ollamaService.GenerateTextAsync(prompt);
    }

    public async Task<string> ClassifyCategoryAsync(string content)
    {
        var prompt = $"""
            Clasifica el siguiente texto en una de estas categorías:
            Técnica, Financiera, Legal, Recursos Humanos, Operaciones, Estrategia.
            Devuelve SOLO el nombre de la categoría, sin puntos ni explicaciones.

            Documento:
            {content}

            Categoría:
            """;
        return await _ollamaService.GenerateTextAsync(prompt);
    }

    public async Task<string> GenerateRecommendationsAsync(string content)
    {
        var prompt = $"""
            Eres un asesor estratégico.
            Basado en el siguiente documento, genera 3 recomendaciones prácticas y accionables.

            Documento:
            {content}

            Recomendaciones:
            """;
        return await _ollamaService.GenerateTextAsync(prompt);
    }
}
