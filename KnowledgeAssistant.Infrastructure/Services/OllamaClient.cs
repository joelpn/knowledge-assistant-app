using System.Text;
using System.Text.Json;
using KnowledgeAssistant.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace KnowledgeAssistant.Infrastructure.Services;

public class OllamaClient : IOllamaService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _model;
    private readonly ILogger<OllamaClient> _logger;

    public OllamaClient(HttpClient httpClient, IConfiguration configuration, ILogger<OllamaClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _baseUrl = configuration["Ollama:BaseUrl"]
            ?? throw new InvalidOperationException(
                "La configuración 'Ollama:BaseUrl' es obligatoria. Verifica appsettings.json o User Secrets.");
        _model = configuration["Ollama:Model"]
            ?? throw new InvalidOperationException(
                "La configuración 'Ollama:Model' es obligatoria. Verifica appsettings.json o User Secrets.");
    }

    public async Task<string> GenerateTextAsync(string prompt)
    {
        var requestBody = new { model = _model, prompt, stream = false };
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage? response = null;

        try
        {
            response = await _httpClient.PostAsync(_baseUrl, content);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de conexión con Ollama en {BaseUrl}", _baseUrl);
            throw;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout al llamar a Ollama");
            throw new HttpRequestException("El servicio de IA tardó demasiado en responder");
        }

        try
        {
            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);
            return doc.RootElement.GetProperty("response").GetString() ?? string.Empty;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Respuesta inválida de Ollama");
            throw new HttpRequestException("Respuesta inválida del servicio de IA");
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogError(ex, "Respuesta de Ollama sin campo 'response'");
            throw new HttpRequestException("Formato de respuesta inesperado del servicio de IA");
        }
    }
}
