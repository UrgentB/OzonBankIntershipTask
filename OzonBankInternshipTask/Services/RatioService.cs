using Grpc.Core;
using OzonBankInternshipTask.Database;
using OzonBankInternshipTask.Utils;

namespace OzonBankInternshipTask.Services;

public class RatioService(
    ILogger<RatioService> logger,
    IRepository<RatioModel, byte[], (byte[] hash, Guid requestId), (Guid id, int ratio, int count)> repository
) : RatioProvider.RatioProviderBase
{
    public override Task<RatioReply> GetRatio(RatioRequest request, ServerCallContext context)
    {
        try
        {

            var hash = HashHelper.ToSha256($"{request.PeriodBeginning}{request.PeriodEnd}{request.ProductId}{request.DesignId}");
            
            var record = repository.GetByKey(hash);
            
            if (record == null)
            {
                return Task.FromResult(new RatioReply
                {
                    Status = ReportStatus.NotFound
                });
            }
            
            return Task.FromResult(new RatioReply
            {
                Status = record.Status,
                Ratio = record.Status == ReportStatus.Done ? record.Value : 0,
                Count = record.Status == ReportStatus.Done ? record.PayCount : 0
            });
        }
        catch (InvalidOperationException)
        {
            logger.LogWarning("Запрос не найден");
            return Task.FromResult(new RatioReply
            {
                Status = ReportStatus.NotFound
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при обработке запроса");
            return Task.FromResult(new RatioReply
            {
                Status = ReportStatus.Error
            });
        }
    }
}
