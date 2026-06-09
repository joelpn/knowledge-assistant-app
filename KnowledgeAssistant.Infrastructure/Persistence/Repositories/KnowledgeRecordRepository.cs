using Microsoft.EntityFrameworkCore;
using KnowledgeAssistant.Application.Interfaces;
using KnowledgeAssistant.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace KnowledgeAssistant.Infrastructure.Persistence.Repositories;

public class KnowledgeRecordRepository : IKnowledgeRecordRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<KnowledgeRecordRepository> _logger;

    public KnowledgeRecordRepository(ApplicationDbContext context, ILogger<KnowledgeRecordRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<KnowledgeRecord?> GetByIdAsync(int id)
    {
        return await _context.KnowledgeRecords.FindAsync(id);
    }

    public async Task<(IEnumerable<KnowledgeRecord> Records, int TotalCount)> GetAllAsync(
        int pageNumber, int pageSize, string? search, string? category)
    {
        var query = _context.KnowledgeRecords.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r =>
                r.Title.Contains(search) || r.Content.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(r => r.Category == category);
        }

        var totalCount = await query.CountAsync();

        var records = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (records, totalCount);
    }

    public async Task AddAsync(KnowledgeRecord record)
    {
        await _context.KnowledgeRecords.AddAsync(record);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(KnowledgeRecord record)
    {
        try
        {
            record.UpdatedAt = DateTime.UtcNow;
            _context.KnowledgeRecords.Update(record);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al actualizar registro {Id}", record.Id);
            throw;
        }
    }

    public async Task DeleteAsync(KnowledgeRecord record)
    {
        try
        {
            _context.KnowledgeRecords.Remove(record);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al eliminar registro {Id}", record.Id);
            throw;
        }
    }

    public async Task<IEnumerable<KnowledgeRecord>> GetUnprocessedRecordsAsync()
    {
        return await _context.KnowledgeRecords
            .Where(r => r.Summary == null || r.Category == null)
            .ToListAsync();
    }
}
