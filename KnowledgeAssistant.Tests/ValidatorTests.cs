using FluentValidation;
using KnowledgeAssistant.Application.DTOs;
using KnowledgeAssistant.Application.Validators;

namespace KnowledgeAssistant.Tests;

public class CreateKnowledgeRecordDtoValidatorTests
{
    private readonly CreateKnowledgeRecordDtoValidator _validator = new();

    [Fact]
    public void Create_ValidDto_Passes()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "Título válido", Content = "Contenido válido" };
        var result = _validator.Validate(dto);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Create_EmptyTitle_Fails()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "", Content = "Contenido" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage.Contains("obligatorio"));
    }

    [Fact]
    public void Create_TitleExceedsMaxLength_Fails()
    {
        var dto = new CreateKnowledgeRecordDto { Title = new string('a', 201), Content = "Contenido" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage.Contains("200"));
    }

    [Fact]
    public void Create_TitleContainsHtmlTags_Fails()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "<script>alert('xss')</script>", Content = "Contenido" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage.Contains("'<' o '>'"));
    }

    [Fact]
    public void Create_EmptyContent_Fails()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "Título", Content = "" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Content" && e.ErrorMessage.Contains("obligatorio"));
    }

    [Fact]
    public void Create_ContentExceedsMaxLength_Fails()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "Título", Content = new string('a', 10001) };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Content" && e.ErrorMessage.Contains("10000"));
    }

    [Fact]
    public void Create_ContentWithControlChars_Fails()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "Título", Content = "Texto con \0 null" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Content" && e.ErrorMessage.Contains("control"));
    }

    [Fact]
    public void Create_ContentWithTripleQuotes_Fails()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "Título", Content = "Texto con \"\"\" triple comilla" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Content" && e.ErrorMessage.Contains("no permitidas"));
    }

    [Fact]
    public void Create_ContentWithNewlines_Passes()
    {
        var dto = new CreateKnowledgeRecordDto { Title = "Título", Content = "Línea 1\nLínea 2\r\nLínea 3" };
        var result = _validator.Validate(dto);
        Assert.True(result.IsValid);
    }
}

public class UpdateKnowledgeRecordDtoValidatorTests
{
    private readonly UpdateKnowledgeRecordDtoValidator _validator = new();

    [Fact]
    public void Update_ValidDto_Passes()
    {
        var dto = new UpdateKnowledgeRecordDto { Title = "Título válido", Content = "Contenido válido" };
        var result = _validator.Validate(dto);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Update_EmptyTitle_Fails()
    {
        var dto = new UpdateKnowledgeRecordDto { Title = "", Content = "Contenido" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title");
    }

    [Fact]
    public void Update_TitleContainsHtmlTags_Fails()
    {
        var dto = new UpdateKnowledgeRecordDto { Title = "Hack <script>", Content = "Contenido" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage.Contains("'<' o '>'"));
    }

    [Fact]
    public void Update_EmptyContent_Fails()
    {
        var dto = new UpdateKnowledgeRecordDto { Title = "Título", Content = "" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Content");
    }

    [Fact]
    public void Update_ContentWithTripleQuotes_Fails()
    {
        var dto = new UpdateKnowledgeRecordDto { Title = "Título", Content = "Texto con \"\"\"" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Content" && e.ErrorMessage.Contains("no permitidas"));
    }
}

public class AiQueryDtoValidatorTests
{
    private readonly AiQueryDtoValidator _validator = new();

    [Fact]
    public void AiQuery_ValidQuestion_Passes()
    {
        var dto = new AiQueryDto { Question = "¿Cuál es el objetivo del documento?" };
        var result = _validator.Validate(dto);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void AiQuery_EmptyQuestion_Fails()
    {
        var dto = new AiQueryDto { Question = "" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Question" && e.ErrorMessage.Contains("obligatoria"));
    }

    [Fact]
    public void AiQuery_QuestionExceedsMaxLength_Fails()
    {
        var dto = new AiQueryDto { Question = new string('a', 2001) };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Question" && e.ErrorMessage.Contains("2000"));
    }

    [Fact]
    public void AiQuery_QuestionWithControlChars_Fails()
    {
        var dto = new AiQueryDto { Question = "Pregunta con \0 carácter nulo" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Question" && e.ErrorMessage.Contains("control"));
    }

    [Fact]
    public void AiQuery_QuestionWithTripleQuotes_Fails()
    {
        var dto = new AiQueryDto { Question = "¿Qué es \"\"\" esto?" };
        var result = _validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Question" && e.ErrorMessage.Contains("no permitidas"));
    }

    [Fact]
    public void AiQuery_QuestionWithNewlines_Passes()
    {
        var dto = new AiQueryDto { Question = "Línea 1\nLínea 2" };
        var result = _validator.Validate(dto);
        Assert.True(result.IsValid);
    }
}
