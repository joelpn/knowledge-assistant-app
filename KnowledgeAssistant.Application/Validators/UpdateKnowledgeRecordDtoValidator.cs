using FluentValidation;
using KnowledgeAssistant.Application.DTOs;

namespace KnowledgeAssistant.Application.Validators;

public class UpdateKnowledgeRecordDtoValidator : AbstractValidator<UpdateKnowledgeRecordDto>
{
    public UpdateKnowledgeRecordDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es obligatorio")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres")
            .Matches(@"^[^<>]*$").WithMessage("El título no puede contener caracteres '<' o '>'")
            .Must(NotContainControlChars).WithMessage("El título contiene caracteres de control no permitidos");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("El contenido es obligatorio")
            .MaximumLength(10000).WithMessage("El contenido no puede exceder 10000 caracteres")
            .Must(NotContainControlChars).WithMessage("El contenido contiene caracteres de control no permitidos")
            .Must(NotContainTripleQuotes).WithMessage("El contenido contiene secuencias de caracteres no permitidas");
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
