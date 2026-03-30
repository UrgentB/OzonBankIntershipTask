using Xunit;
using Moq;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using OzonBankInternshipTask.Services;
using OzonBankInternshipTask.Database;
using OzonBankInternshipTask.Utils;
using Google.Protobuf.WellKnownTypes;
using System.Threading.Tasks;
using System;

namespace OzonBankInternshipTask.Tests.Services;

public class RatioServiceTests
{
    private readonly Mock<IRepository<RatioModel, byte[], byte[], (byte[] hash, int ratio, int count)>> _mockRepository;
    private readonly Mock<ILogger<RatioService>> _mockLogger;
    private readonly RatioService _service;

    public RatioServiceTests()
    {
        _mockRepository = new Mock<IRepository<RatioModel, byte[], byte[], (byte[] hash, int ratio, int count)>>();
        _mockLogger = new Mock<ILogger<RatioService>>();
        _service = new RatioService(_mockLogger.Object, _mockRepository.Object);
    }

    [Fact]
    public async Task GetRatio_WithExistingRequest_ReturnsRequestWithStatus()
    {
        var now = Timestamp.FromDateTime(DateTime.UtcNow);
        var request = new RatioRequest
        {
            PeriodBeginning = now,
            PeriodEnd = now,
            ProductId = "product-123",
            DesignId = "design-456"
        };

        var hash = HashHelper.ToSha256(
            $"{request.PeriodBeginning}{request.PeriodEnd}{request.ProductId}{request.DesignId}"
        );

        var model = new RatioModel
        {
            RequestHash = hash,
            Status = ReportStatus.Pending,
            Value = 0,
            PayCount = 0
        };

        _mockRepository.Setup(r => r.GetByKey(hash)).Returns(model);

        var result = await _service.GetRatio(request, new Mock<ServerCallContext>().Object);

        Assert.NotNull(result);
        Assert.Equal(ReportStatus.Pending, result.Status);
    }

    [Fact]
    public async Task GetRatio_WithNonExistingRequest_ReturnsNotFound()
    {

        var now = Timestamp.FromDateTime(DateTime.UtcNow);
        var request = new RatioRequest
        {
            PeriodBeginning = now,
            PeriodEnd = now,
            ProductId = "product-123",
            DesignId = "design-456"
        };

        var hash = HashHelper.ToSha256(
            $"{request.PeriodBeginning}{request.PeriodEnd}{request.ProductId}{request.DesignId}"
        );

        _mockRepository.Setup(r => r.GetByKey(hash)).Returns((RatioModel)null!);

        var result = await _service.GetRatio(request, new Mock<ServerCallContext>().Object);

        Assert.NotNull(result);
        Assert.Equal(ReportStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task GetRatio_WithCompletedRequest_ReturnsResultWithValues()
    {
        var now = Timestamp.FromDateTime(DateTime.UtcNow);
        var request = new RatioRequest
        {
            PeriodBeginning = now,
            PeriodEnd = now,
            ProductId = "product-123",
            DesignId = "design-456"
        };

        var hash = HashHelper.ToSha256(
            $"{request.PeriodBeginning}{request.PeriodEnd}{request.ProductId}{request.DesignId}"
        );

        var model = new RatioModel
        {
            RequestHash = hash,
            Status = ReportStatus.Done,
            Value = 75,
            PayCount = 100
        };

        _mockRepository.Setup(r => r.GetByKey(hash)).Returns(model);

        var result = await _service.GetRatio(request, new Mock<ServerCallContext>().Object);

        Assert.NotNull(result);
        Assert.Equal(ReportStatus.Done, result.Status);
        Assert.Equal(75, result.Ratio);
        Assert.Equal(100, result.Count);
    }

    [Fact]
    public async Task GetRatio_WhenRepositoryThrowsException_ReturnsError()
    {
        var now = Timestamp.FromDateTime(DateTime.UtcNow);
        var request = new RatioRequest
        {
            PeriodBeginning = now,
            PeriodEnd = now,
            ProductId = "product-123",
            DesignId = "design-456"
        };

        var hash = HashHelper.ToSha256(
            $"{request.PeriodBeginning}{request.PeriodEnd}{request.ProductId}{request.DesignId}"
        );

        _mockRepository.Setup(r => r.GetByKey(hash)).Throws(new Exception("Database error"));

        var result = await _service.GetRatio(request, new Mock<ServerCallContext>().Object);

        Assert.NotNull(result);
        Assert.Equal(ReportStatus.Error, result.Status);
    }
}
