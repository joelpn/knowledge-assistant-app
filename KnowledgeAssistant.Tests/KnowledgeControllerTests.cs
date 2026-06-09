using KnowledgeAssistant.API.Controllers;
using KnowledgeAssistant.Application.DTOs;
using KnowledgeAssistant.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace KnowledgeAssistant.Tests;

public class KnowledgeControllerTests
{
    private readonly Mock<IKnowledgeService> _service;
    private readonly Mock<ILogger<KnowledgeController>> _logger;
    private readonly KnowledgeController _sut;

    public KnowledgeControllerTests()
    {
        _service = new Mock<IKnowledgeService>();
        _logger = new Mock<ILogger<KnowledgeController>>();
        _sut = new KnowledgeController(_service.Object, _logger.Object);
    }

    private static KnowledgeRecordDto CreateDto(int id) => new(
        id, "Title", "Content", null, null, null, DateTime.UtcNow, null);

    [Fact]
    public async Task GetAll_ReturnsOkWithPagination()
    {
        var records = new[] { CreateDto(1), CreateDto(2) };
        _service.Setup(s => s.GetAllAsync(1, 10, null, null)).ReturnsAsync((records, 2));

        var result = await _sut.GetAll(1, 10, null, null);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetById_WhenRecordExists_ReturnsOk()
    {
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(CreateDto(1));

        var result = await _sut.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<KnowledgeRecordDto>(okResult.Value);
        Assert.Equal(1, dto.Id);
    }

    [Fact]
    public async Task GetById_WhenRecordNotFound_ReturnsNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((KnowledgeRecordDto?)null);

        var result = await _sut.GetById(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_WithValidDto_ReturnsCreatedAtAction()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "New", Content = "Content" };
        _service.Setup(s => s.CreateAsync(dto)).ReturnsAsync(CreateDto(1));

        var result = await _sut.Create(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(KnowledgeController.GetById), createdResult.ActionName);
        Assert.Equal(1, ((KnowledgeRecordDto)createdResult.Value!).Id);
    }

    [Fact]
    public async Task Update_WhenRecordExists_ReturnsOk()
    {
        var dto = new UpdateKnowledgeRecordDto { Title = "Updated", Content = "Updated Content" };
        _service.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(CreateDto(1));

        var result = await _sut.Update(1, dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var updated = Assert.IsType<KnowledgeRecordDto>(okResult.Value);
        Assert.Equal(1, updated.Id);
    }

    [Fact]
    public async Task Update_WhenRecordNotFound_ReturnsNotFound()
    {
        var dto = new UpdateKnowledgeRecordDto { Title = "Updated", Content = "Updated Content" };
        _service.Setup(s => s.UpdateAsync(99, dto)).ThrowsAsync(new KeyNotFoundException());

        var result = await _sut.Update(99, dto);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_WhenRecordExists_ReturnsNoContent()
    {
        _service.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);

        var result = await _sut.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_WhenRecordNotFound_ReturnsNotFound()
    {
        _service.Setup(s => s.DeleteAsync(99)).ThrowsAsync(new KeyNotFoundException());

        var result = await _sut.Delete(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Answer_WithValidQuery_ReturnsOk()
    {
        var query = new AiQueryDto { Question = "What is this?" };
        _service.Setup(s => s.AnswerQuestionAsync(1, "What is this?")).ReturnsAsync("The answer");

        var result = await _sut.Answer(1, query);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Answer_WhenRecordNotFound_ReturnsNotFound()
    {
        var query = new AiQueryDto { Question = "What?" };
        _service.Setup(s => s.AnswerQuestionAsync(99, "What?")).ThrowsAsync(new KeyNotFoundException());

        var result = await _sut.Answer(99, query);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Answer_WhenAiUnavailable_ReturnsServiceUnavailable()
    {
        var query = new AiQueryDto { Question = "What?" };
        _service.Setup(s => s.AnswerQuestionAsync(1, "What?")).ThrowsAsync(new HttpRequestException());

        var result = await _sut.Answer(1, query);

        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, statusCodeResult.StatusCode);
    }
}
