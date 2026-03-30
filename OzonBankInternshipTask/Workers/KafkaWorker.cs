using Confluent.Kafka;
using Microsoft.Extensions.Options;
using OzonBankInternshipTask.Database;
using OzonBankInternshipTask.Utils;

namespace OzonBankInternshipTask.Workers;

public class KafkaWorker : BackgroundService
{
    private readonly IConsumer<Ignore, RatioRequest> _consumer;
    private readonly KafkaSettings _options;
    private readonly IRepository<RatioModel, byte[], byte[], (byte[] hash, int ratio, int count)> _repository;
    private readonly ILogger<KafkaWorker> _logger;

    public KafkaWorker(
        IConsumer<Ignore, RatioRequest> consumer,
        IOptions<KafkaSettings> options,
        IRepository<RatioModel, byte[], byte[], (byte[] hash, int ratio, int count)> repository,
        ILogger<KafkaWorker> logger
    )
    {
        _consumer = consumer;
        _options = options.Value;
        _repository = repository;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _consumer.Subscribe(_options.Topic);
            _logger.LogInformation($"Kafka worker started, subscribed to topic: {_options.Topic}");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = _consumer.Consume(stoppingToken);
                    
                    if (result?.Message?.Value != null)
                    {
                        try
                        {
                            var request = result.Message.Value;
                            _logger.LogDebug($"Получено сообщение для ProductId: {request.ProductId}, DesignId: {request.DesignId}");

                            var hash = HashHelper.ToSha256($"{request.PeriodBeginning}{request.PeriodEnd}{request.ProductId}{request.DesignId}");
                            var existingRecord = _repository.GetByKey(hash);
                            
                            if (existingRecord == null)
                            {
                                _repository.Add(hash);
                                _logger.LogInformation($"Новый запрос добавлен");
                                //                 
                                //логика отправки запроса в систему расчёта рацио
                                //
                            }
                            else
                            {
                                _logger.LogDebug($"Запрос уже существует со статусом: {existingRecord.Status}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Ошибка при обработке сообщения из Kafka");
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при поступлении из Kafka");
                    // Ждём перед следующей попыткой
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Фатальная ошибка в KafkaWorker");
            throw;
        }
        finally
        {
            _consumer?.Dispose();
            _logger.LogInformation("KafkaWorker остановился");
        }
    }
}

