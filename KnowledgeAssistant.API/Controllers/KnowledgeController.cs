using KnowledgeAssistant.Application.DTOs;
using KnowledgeAssistant.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeAssistant.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/knowledge")]
public class KnowledgeController : ControllerBase
{
    private readonly IKnowledgeService _knowledgeService;
    private readonly ILogger<KnowledgeController> _logger;

    public KnowledgeController(IKnowledgeService knowledgeService, ILogger<KnowledgeController> logger)
    {
        _knowledgeService = knowledgeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? category = null)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        try
        {
            var (records, totalCount) = await _knowledgeService.GetAllAsync(pageNumber, pageSize, search, category);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            return Ok(new
            {
                records,
                totalCount,
                totalPages,
                hasNextPage = pageNumber < totalPages,
                hasPreviousPage = pageNumber > 1,
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener registros");
            return StatusCode(500, new { error = "Error interno al obtener los registros" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var record = await _knowledgeService.GetByIdAsync(id);
            if (record is null)
                return NotFound();

            return Ok(record);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener registro {Id}", id);
            return StatusCode(500, new { error = "Error interno al obtener el registro" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateKnowledgeRecordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var record = await _knowledgeService.UpdateAsync(id, dto);
            return Ok(record);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Registro no encontrado" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar registro {Id}", id);
            return StatusCode(500, new { error = "Error interno al actualizar el registro" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _knowledgeService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Registro no encontrado" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar registro {Id}", id);
            return StatusCode(500, new { error = "Error interno al eliminar el registro" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateKnowledgeRecordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var record = await _knowledgeService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear registro");
            return StatusCode(500, new { error = "Error interno al crear el registro" });
        }
    }

    [HttpPost("{id}/answer")]
    public async Task<IActionResult> Answer(int id, [FromBody] AiQueryDto query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var answer = await _knowledgeService.AnswerQuestionAsync(id, query.Question);
            return Ok(new { answer });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Registro no encontrado" });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { error = "El servicio de IA no está disponible" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al responder pregunta para registro {Id}", id);
            return StatusCode(500, new { error = "Error interno al procesar la pregunta" });
        }
    }
}
