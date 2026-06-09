using KnowledgeAssistant.Application.Interfaces;
using KnowledgeAssistant.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace KnowledgeAssistant.Tests;

public class AiEnrichmentServiceTests
{
    private readonly Mock<IOllamaService> _ollama;
    private readonly Mock<ILogger<AiEnrichmentService>> _logger;
    private readonly AiEnrichmentService _sut;

    public AiEnrichmentServiceTests()
    {
        _ollama = new Mock<IOllamaService>();
        _logger = new Mock<ILogger<AiEnrichmentService>>();
        _sut = new AiEnrichmentService(_ollama.Object, _logger.Object);
    }

    [Fact]
    public async Task GenerateSummaryAsync_ReturnsSummary()
    {
        _ollama.Setup(o => o.GenerateTextAsync(It.IsAny<string>())).ReturnsAsync("Resumen ejecutivo.");

        var result = await _sut.GenerateSummaryAsync("document content");

        Assert.Equal("Resumen ejecutivo.", result);
        _ollama.Verify(o => o.GenerateTextAsync(It.Is<string>(p =>
            p.Contains("Resumen:"))), Times.Once);
    }

    [Fact]
    public async Task ClassifyCategoryAsync_ReturnsCategory()
    {
        _ollama.Setup(o => o.GenerateTextAsync(It.IsAny<string>())).ReturnsAsync("Técnica");

        var result = await _sut.ClassifyCategoryAsync("technical content");

        Assert.Equal("Técnica", result);
        _ollama.Verify(o => o.GenerateTextAsync(It.Is<string>(p =>
            p.Contains("Categoría:"))), Times.Once);
    }

    [Fact]
    public async Task GenerateRecommendationsAsync_ReturnsRecommendations()
    {
        _ollama.Setup(o => o.GenerateTextAsync(It.IsAny<string>())).ReturnsAsync("1. Do this\n2. Do that");

        var result = await _sut.GenerateRecommendationsAsync("document content");

        Assert.Equal("1. Do this\n2. Do that", result);
        _ollama.Verify(o => o.GenerateTextAsync(It.Is<string>(p =>
            p.Contains("Recomendaciones:"))), Times.Once);
    }

    [Fact]
    public async Task GenerateSummaryAsync_WhenOllamaFails_Throws()
    {
        _ollama.Setup(o => o.GenerateTextAsync(It.IsAny<string>()))
            .ThrowsAsync(new HttpRequestException("Ollama down"));

        await Assert.ThrowsAsync<HttpRequestException>(() => _sut.GenerateSummaryAsync("content"));
    }

    [Fact]
    public async Task GenerateSummaryAsync_IncludesDocumentContent()
    {
        _ollama.Setup(o => o.GenerateTextAsync(It.IsAny<string>())).ReturnsAsync("summary");

        await _sut.GenerateSummaryAsync("specific doc content");

        _ollama.Verify(o => o.GenerateTextAsync(It.Is<string>(p =>
            p.Contains("specific doc content"))), Times.Once);
    }
}
