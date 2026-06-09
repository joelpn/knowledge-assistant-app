using KnowledgeAssistant.Application.DTOs;
using KnowledgeAssistant.Application.Interfaces;
using KnowledgeAssistant.Application.Services;
using KnowledgeAssistant.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace KnowledgeAssistant.Tests;

public class KnowledgeServiceTests
{
    private readonly Mock<IKnowledgeRecordRepository> _repository;
    private readonly Mock<IOllamaService> _ollamaService;
    private readonly Mock<ILogger<KnowledgeService>> _logger;
    private readonly KnowledgeService _sut;

    public KnowledgeServiceTests()
    {
        _repository = new Mock<IKnowledgeRecordRepository>();
        _ollamaService = new Mock<IOllamaService>();
        _logger = new Mock<ILogger<KnowledgeService>>();
        _sut = new KnowledgeService(_repository.Object, _ollamaService.Object, _logger.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRecordExists_ReturnsDto()
    {
        var record = new KnowledgeRecord { Id = 1, Title = "Test", Content = "Content", CreatedAt = DateTime.UtcNow };
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);

        var result = await _sut.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test", result.Title);
        Assert.Equal("Content", result.Content);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRecordNotFound_ReturnsNull()
    {
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((KnowledgeRecord?)null);

        var result = await _sut.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPaginatedRecords()
    {
        var records = new List<KnowledgeRecord>
        {
            new() { Id = 1, Title = "A", Content = "C1", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Title = "B", Content = "C2", CreatedAt = DateTime.UtcNow },
        };
        _repository.Setup(r => r.GetAllAsync(1, 10, null, null)).ReturnsAsync((records, 2));

        var (resultRecords, totalCount) = await _sut.GetAllAsync(1, 10, null, null);

        Assert.Equal(2, totalCount);
        Assert.Equal(2, resultRecords.Count());
    }

    [Fact]
    public async Task CreateAsync_AddsRecordAndReturnsDto()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "New Title", Content = "New Content" };
        KnowledgeRecord? captured = null;
        _repository.Setup(r => r.AddAsync(It.IsAny<KnowledgeRecord>()))
            .Callback<KnowledgeRecord>(r => captured = r)
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(dto);

        Assert.NotNull(captured);
        Assert.Equal("New Title", captured.Title);
        Assert.Equal("New Content", captured.Content);
        Assert.Equal("New Title", result.Title);
        Assert.Equal("New Content", result.Content);
    }

    [Fact]
    public async Task UpdateAsync_WhenRecordExists_UpdatesAndReturnsDto()
    {
        var existing = new KnowledgeRecord { Id = 1, Title = "Old", Content = "Old Content", CreatedAt = DateTime.UtcNow };
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        var dto = new UpdateKnowledgeRecordDto { Title = "Updated Title", Content = "Updated Content" };

        var result = await _sut.UpdateAsync(1, dto);

        Assert.Equal("Updated Title", existing.Title);
        Assert.Equal("Updated Content", existing.Content);
        Assert.Equal("Updated Title", result.Title);
        Assert.Equal("Updated Content", result.Content);
    }

    [Fact]
    public async Task UpdateAsync_WhenRecordNotFound_ThrowsKeyNotFoundException()
    {
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((KnowledgeRecord?)null);
        var dto = new UpdateKnowledgeRecordDto { Title = "Title", Content = "Content" };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.UpdateAsync(99, dto));
    }

    [Fact]
    public async Task DeleteAsync_WhenRecordExists_DeletesIt()
    {
        var record = new KnowledgeRecord { Id = 1, Title = "Test", Content = "C", CreatedAt = DateTime.UtcNow };
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);

        await _sut.DeleteAsync(1);

        _repository.Verify(r => r.DeleteAsync(record), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenRecordNotFound_ThrowsKeyNotFoundException()
    {
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((KnowledgeRecord?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.DeleteAsync(99));
    }

    [Fact]
    public async Task AnswerQuestionAsync_WhenRecordExists_ReturnsAnswer()
    {
        var record = new KnowledgeRecord
        {
            Id = 1, Title = "Test", Content = "Document content for answering questions.",
            CreatedAt = DateTime.UtcNow
        };
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);
        _ollamaService.Setup(o => o.GenerateTextAsync(It.IsAny<string>())).ReturnsAsync("The answer is 42.");

        var result = await _sut.AnswerQuestionAsync(1, "What is the answer?");

        Assert.Equal("The answer is 42.", result);
    }

    [Fact]
    public async Task AnswerQuestionAsync_WhenRecordNotFound_ThrowsKeyNotFoundException()
    {
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((KnowledgeRecord?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.AnswerQuestionAsync(99, "Question?"));
    }

    [Fact]
    public async Task AnswerQuestionAsync_SanitizesLongQuestion()
    {
        var record = new KnowledgeRecord { Id = 1, Title = "T", Content = "C", CreatedAt = DateTime.UtcNow };
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);
        var longQuestion = new string('x', 3000);
        _ollamaService.Setup(o => o.GenerateTextAsync(It.IsAny<string>())).ReturnsAsync("ok");

        await _sut.AnswerQuestionAsync(1, longQuestion);

        _ollamaService.Verify(o => o.GenerateTextAsync(
            It.Is<string>(p => p.Contains("[INICIO PREGUNTA USUARIO]") && p.Contains(new string('x', 2000)))), Times.Once);
    }
}
