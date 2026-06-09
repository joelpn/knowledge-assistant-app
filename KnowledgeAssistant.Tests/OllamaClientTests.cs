using System.Net;
using System.Text;
using System.Text.Json;
using KnowledgeAssistant.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace KnowledgeAssistant.Tests;

public class OllamaClientTests
{
    private readonly Mock<HttpMessageHandler> _handler;
    private readonly HttpClient _httpClient;
    private readonly Mock<ILogger<OllamaClient>> _logger;
    private readonly IConfiguration _config;

    public OllamaClientTests()
    {
        _handler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_handler.Object) { Timeout = TimeSpan.FromSeconds(30) };
        _logger = new Mock<ILogger<OllamaClient>>();
        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Ollama:BaseUrl"] = "http://localhost:11434/api/generate",
                ["Ollama:Model"] = "qwen2.5-coder",
            })
            .Build();
    }

    [Fact]
    public async Task GenerateTextAsync_ReturnsResponseText()
    {
        var json = JsonSerializer.Serialize(new { response = "Hello from Ollama" });
        SetupResponse(HttpStatusCode.OK, json);

        var client = new OllamaClient(_httpClient, _config, _logger.Object);
        var result = await client.GenerateTextAsync("test prompt");

        Assert.Equal("Hello from Ollama", result);
    }

    [Fact]
    public async Task GenerateTextAsync_WhenResponseHasNoResponseField_ThrowsHttpRequestException()
    {
        var json = JsonSerializer.Serialize(new { foo = "bar" });
        SetupResponse(HttpStatusCode.OK, json);

        var client = new OllamaClient(_httpClient, _config, _logger.Object);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GenerateTextAsync("test prompt"));
    }

    [Fact]
    public async Task GenerateTextAsync_WhenHttpError_ThrowsHttpRequestException()
    {
        SetupResponse(HttpStatusCode.InternalServerError, "{}");

        var client = new OllamaClient(_httpClient, _config, _logger.Object);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GenerateTextAsync("test prompt"));
    }

    [Fact]
    public async Task GenerateTextAsync_WhenInvalidJson_ThrowsHttpRequestException()
    {
        SetupResponse(HttpStatusCode.OK, "not valid json");

        var client = new OllamaClient(_httpClient, _config, _logger.Object);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GenerateTextAsync("test prompt"));
    }

    [Fact]
    public async Task GenerateTextAsync_SendsCorrectPayload()
    {
        SetupResponse(HttpStatusCode.OK, JsonSerializer.Serialize(new { response = "ok" }));

        var client = new OllamaClient(_httpClient, _config, _logger.Object);
        await client.GenerateTextAsync("my prompt");

        _handler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.Content!.ReadAsStringAsync().Result.Contains("\"model\":\"qwen2.5-coder\"") &&
                req.Content!.ReadAsStringAsync().Result.Contains("\"prompt\":\"my prompt\"")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GenerateTextAsync_UsesConfiguredBaseUrl()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Ollama:BaseUrl"] = "http://custom:8080/api/generate",
                ["Ollama:Model"] = "custom-model",
            })
            .Build();
        SetupResponse(HttpStatusCode.OK, JsonSerializer.Serialize(new { response = "ok" }));

        var client = new OllamaClient(_httpClient, config, _logger.Object);
        await client.GenerateTextAsync("prompt");

        _handler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString().StartsWith("http://custom:8080/")),
            ItExpr.IsAny<CancellationToken>());
    }

    private void SetupResponse(HttpStatusCode statusCode, string content)
    {
        _handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(content, Encoding.UTF8, "application/json"),
            });
    }
}
