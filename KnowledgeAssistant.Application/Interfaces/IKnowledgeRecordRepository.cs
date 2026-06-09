using KnowledgeAssistant.Domain.Entities;

namespace KnowledgeAssistant.Application.Interfaces;

public interface IKnowledgeRecordRepository
{
    Task<KnowledgeRecord?> GetByIdAsync(int id);
    Task<(IEnumerable<KnowledgeRecord> Records, int TotalCount)> GetAllAsync(
        int pageNumber, int pageSize, string? search, string? category);
    Task AddAsync(KnowledgeRecord record);
    Task UpdateAsync(KnowledgeRecord record);
    Task DeleteAsync(KnowledgeRecord record);
    Task<IEnumerable<KnowledgeRecord>> GetUnprocessedRecordsAsync();
}
