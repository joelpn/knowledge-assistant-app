using System.ComponentModel.DataAnnotations;

namespace KnowledgeAssistant.Application.DTOs;

public record AiQueryDto
{
    [Required(ErrorMessage = "La pregunta es obligatoria")]
    [MaxLength(2000, ErrorMessage = "La pregunta no puede exceder 2000 caracteres")]
    [MinLength(1, ErrorMessage = "La pregunta no puede estar vacía")]
    public string Question { get; init; } = null!;
};
