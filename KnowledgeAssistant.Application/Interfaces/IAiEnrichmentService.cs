namespace KnowledgeAssistant.Application.Interfaces;

public interface IAiEnrichmentService
{
    Task<string> GenerateSummaryAsync(string content);
    Task<string> ClassifyCategoryAsync(string content);
    Task<string> GenerateRecommendationsAsync(string content);
}
