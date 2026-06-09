using System.ComponentModel.DataAnnotations;

namespace KnowledgeAssistant.Application.DTOs;

public record CreateKnowledgeRecordDto
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [MaxLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
    [MinLength(1, ErrorMessage = "El título no puede estar vacío")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El título no puede contener caracteres '<' o '>'")]
    public string Title { get; init; } = null!;

    [Required(ErrorMessage = "El contenido es obligatorio")]
    [MinLength(1, ErrorMessage = "El contenido no puede estar vacío")]
    [MaxLength(10000, ErrorMessage = "El contenido no puede exceder 10000 caracteres")]
    public string Content { get; init; } = null!;
};
