namespace KnowledgeAssistant.Application.Interfaces;

public interface IOllamaService
{
    Task<string> GenerateTextAsync(string prompt);
}
