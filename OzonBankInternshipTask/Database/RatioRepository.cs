using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using OzonBankInternshipTask.Utils;

namespace OzonBankInternshipTask.Database;

public class RatioRepository: IRepository<RatioModel, byte[], byte[], (byte[] hash, int ratio, int count)>
{
    private readonly DbContext _context;
    private DbSet<RatioModel> _values;
    public RatioRepository(DbContext context)
    {
        _context = context;
        _values = _context.Set<RatioModel>();        
    }

    public void Add(byte[] data)
    {
        _values.Add(new RatioModel
        {
            RequestHash = data,
            Status = ReportStatus.Pending
        });
        _context.SaveChanges();
    }
    public RatioModel GetByKey(byte[] id) => _values.FirstOrDefault(r => r.RequestHash == id);
    public void Update((byte[] hash, int ratio, int count) data)
    {
        var oldValue = _values.FirstOrDefault(r => r.RequestHash == data.hash);
        if (oldValue != null)
        {
            oldValue.Status = ReportStatus.Done;
            oldValue.Value = data.ratio;
            oldValue.PayCount = data.count;
            _context.SaveChanges();
        }
    }
}
