using KnowledgeAssistant.Application.DTOs;

namespace KnowledgeAssistant.Application.Interfaces;

public interface IKnowledgeService
{
    Task<KnowledgeRecordDto?> GetByIdAsync(int id);
    Task<(IEnumerable<KnowledgeRecordDto> Records, int TotalCount)> GetAllAsync(
        int pageNumber, int pageSize, string? search, string? category);
    Task<KnowledgeRecordDto> CreateAsync(CreateKnowledgeRecordDto dto);
    Task<KnowledgeRecordDto> UpdateAsync(int id, UpdateKnowledgeRecordDto dto);
    Task DeleteAsync(int id);
    Task<string> AnswerQuestionAsync(int id, string question);
}
