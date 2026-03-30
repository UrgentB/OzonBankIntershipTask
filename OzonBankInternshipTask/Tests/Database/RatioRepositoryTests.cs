using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using OzonBankInternshipTask.Database;
using System.Linq;
using System;

namespace OzonBankInternshipTask.Tests.Database;

public class TestDbContext : DbContext
{
    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }
    public DbSet<RatioModel> Ratios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RatioModel>().HasKey(r => r.RequestHash);
    }
}

public class RatioRepositoryTests
{
    private TestDbContext _context;
    private RatioRepository _repository;

    public RatioRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new TestDbContext(options);
        _repository = new RatioRepository(_context);
    }

    [Fact]
    public void Add_WithValidData_AddsModelToDatabase()
    {
        var hash = new byte[] { 1, 2, 3, 4, 5 };
        
        _repository.Add(hash);
        
        var added = _context.Ratios.FirstOrDefault(r => r.RequestHash.SequenceEqual(hash));
        Assert.NotNull(added);
        Assert.Equal(ReportStatus.Pending, added.Status);
    }

    [Fact]
    public void GetByKey_WithExistingHash_ReturnsRatioModel()
    {
        var hash = new byte[] { 1, 2, 3, 4, 5 };
        var model = new RatioModel 
        { 
            RequestHash = hash,
            Status = ReportStatus.Pending
        };
        _context.Ratios.Add(model);
        _context.SaveChanges();

        var result = _repository.GetByKey(hash);
        
        Assert.NotNull(result);
        Assert.True(result.RequestHash.SequenceEqual(hash));
    }

    [Fact]
    public void Update_WithValidData_UpdatesModelStatus()
    {
        // Arrange
        var hash = new byte[] { 1, 2, 3, 4, 5 };
        var model = new RatioModel 
        { 
            RequestHash = hash,
            Status = ReportStatus.Pending,
            Value = 0,
            PayCount = 0
        };
        _context.Ratios.Add(model);
        _context.SaveChanges();

        _repository.Update((hash, 50, 100));
        
        var updated = _context.Ratios.FirstOrDefault(r => r.RequestHash.SequenceEqual(hash));
        Assert.NotNull(updated);
        Assert.Equal(ReportStatus.Done, updated.Status);
        Assert.Equal(50, updated.Value);
        Assert.Equal(100, updated.PayCount);
    }
}
