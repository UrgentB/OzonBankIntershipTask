using Confluent.Kafka;
using Microsoft.Extensions.Options;
using OzonBankInternshipTask.Database;
using OzonBankInternshipTask.Utils;

namespace OzonBankInternshipTask.Workers;

public class KafkaWorker : BackgroundService
{
    private readonly IConsumer<Ignore, RatioRequest> _consumer;
    private readonly KafkaSettings _options;
    private readonly IRepository<RatioModel, byte[], (byte[] hash, Guid requestId), (Guid id, int ratio, int count)> _repository;

    public KafkaWorker(
        IConsumer<Ignore, RatioRequest> consumer,
        IOptions<KafkaSettings> options,
        IRepository<RatioModel, byte[], (byte[] hash, Guid requestId), (Guid id, int ratio, int count)> repository
    )
    {
        _consumer = consumer;
        _options = options.Value;
        _repository = repository;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_options.Topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            var result = _consumer.Consume(stoppingToken);
            
            if (result?.Message?.Value != null)
            {
                var request = result.Message.Value;

                var hash = HashHelper.ToSha256($"{request.PeriodBeginning}{request.PeriodEnd}{request.ProductId}{request.DesignId}");
                var existingRecord = _repository.GetByKey(hash);
                
                if (existingRecord == null)
                {
                    var requestId = Guid.NewGuid();
                    _repository.Add((hash, requestId));
                    //                 
                    //логика отправки запроса в систему расчёта рацио
                    //
                }
            }
        }
    }
}

