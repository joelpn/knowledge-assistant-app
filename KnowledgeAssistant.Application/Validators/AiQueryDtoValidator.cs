using FluentValidation;
using KnowledgeAssistant.Application.DTOs;

namespace KnowledgeAssistant.Application.Validators;

public class AiQueryDtoValidator : AbstractValidator<AiQueryDto>
{
    public AiQueryDtoValidator()
    {
        RuleFor(x => x.Question)
            .NotEmpty().WithMessage("La pregunta es obligatoria")
            .MaximumLength(2000).WithMessage("La pregunta no puede exceder 2000 caracteres")
            .Must(NotContainControlChars).WithMessage("La pregunta contiene caracteres de control no permitidos")
            .Must(NotContainTripleQuotes).WithMessage("La pregunta contiene secuencias de caracteres no permitidas");
    }

    private static bool NotContainControlChars(string value)
    {
        if (string.IsNullOrEmpty(value)) return true;
        return !value.Any(c => char.IsControl(c) && c != '\n' && c != '\r' && c != '\t');
    }

    private static bool NotContainTripleQuotes(string value)
    {
        if (string.IsNullOrEmpty(value)) return true;
        return !value.Contains("\"\"\"");
    }
}
