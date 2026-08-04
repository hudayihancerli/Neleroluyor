using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Models;

namespace NelerOluyor.Backend.BackgroundWorkers;

public class OutboxProcessorBackgroundWorker(
    IServiceProvider serviceProvider,
    ILogger<OutboxProcessorBackgroundWorker> logger)
    : BackgroundService
{
    private const int BatchSize = 100;
    private const int MaxRetryCount = 3;
    private const int IdleDelayMilliseconds = 5000;
    private const int MaxDegreeOfParallelism = 10;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("OutboxProcessorBackgroundWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var processedCount = await ProcessOutboxMessagesAsync(stoppingToken);

                // Eğer kuyruk boşsa veritabanını yormamak için bekle
                if (processedCount == 0)
                {
                    await Task.Delay(IdleDelayMilliseconds, stoppingToken);
                }
                // Eğer batch limiti kadar kayıt işlendiyse (kuyruk dolu demek), hiç beklemeden sıradaki partiye geç!
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "A critical error occurred while fetching outbox messages.");
                await Task.Delay(IdleDelayMilliseconds, stoppingToken); // Kritik hatada DB'yi boğmamak için bekle
            }
        }
    }

    private async Task<int> ProcessOutboxMessagesAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IEventDispatcher>();

        // Henüz işlenmemiş veya hata alıp tekrar deneme hakkı dolmamış olanları al
        var messages = await dbContext.OutboxMessages
            .Where(m => m.ProcessedAt == null && m.RetryCount < MaxRetryCount)
            .OrderBy(m => m.CreatedAt)
            .Take(BatchSize)
            .ToListAsync(stoppingToken);

        if (messages.Count == 0)
        {
            return 0; // İşlenecek mesaj yok
        }

        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = MaxDegreeOfParallelism,
            CancellationToken = stoppingToken
        };

        await Parallel.ForEachAsync(messages, parallelOptions, async (message, token) =>
        {
            try
            {
                logger.LogInformation(
                    "Processing outbox event {EventType} (Id: {MessageId})",
                    message.EventType, message.Id);

                // Gerçek dispatcher ile mesajı işle (SignalR broadcast veya ileride Broker)
                await dispatcher.DispatchAsync(message, token);

                message.ProcessedAt = DateTime.UtcNow;
                message.Error = null; // Daha önce hata aldıysa temizle
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Error = ex.Message;
                logger.LogError(ex,
                    "Failed to process outbox message {MessageId}. Retry count: {RetryCount}",
                    message.Id, message.RetryCount);
            }
        });

        // Değişiklikleri kaydet (Sadece değişenleri update eder)
        await dbContext.SaveChangesAsync(stoppingToken);

        return messages.Count;
    }
}
