using KnowledgeAssistant.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KnowledgeAssistant.Infrastructure.BackgroundServices;

public class KnowledgeProcessingBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<KnowledgeProcessingBackgroundService> _logger;

    public KnowledgeProcessingBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<KnowledgeProcessingBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    private static readonly TimeSpan FastPollInterval = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan SlowPollInterval = TimeSpan.FromSeconds(60);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Knowledge processing background service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var delay = await ProcessRecordsAsync(stoppingToken);
                await Task.Delay(delay, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error in knowledge processing cycle.");
                await Task.Delay(FastPollInterval, stoppingToken);
            }
        }

        _logger.LogInformation("Knowledge processing background service stopped.");
    }

    private async Task<TimeSpan> ProcessRecordsAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IKnowledgeRecordRepository>();
        var enrichment = scope.ServiceProvider.GetRequiredService<IAiEnrichmentService>();

        var unprocessed = await repository.GetUnprocessedRecordsAsync();

        _logger.LogInformation("Found {Count} unprocessed records.", unprocessed.Count());

        if (!unprocessed.Any())
            return SlowPollInterval;

        foreach (var record in unprocessed)
        {
            if (stoppingToken.IsCancellationRequested) break;

            try
            {
                record.Summary = await enrichment.GenerateSummaryAsync(record.Content);

                var rawCategory = await enrichment.ClassifyCategoryAsync(record.Content);
                record.Category = rawCategory?.Trim().TrimEnd('.').Trim();

                record.Recommendations = await enrichment.GenerateRecommendationsAsync(record.Content);

                await repository.UpdateAsync(record);

                _logger.LogInformation("Processed record {Id}: {Title}", record.Id, record.Title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process record {Id}: {Title}", record.Id, record.Title);
            }
        }

        return FastPollInterval;
    }
}
