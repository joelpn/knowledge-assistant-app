namespace KnowledgeAssistant.Application.DTOs;

public record KnowledgeRecordDto(
    int Id,
    string Title,
    string Content,
    string? Summary,
    string? Category,
    string? Recommendations,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
