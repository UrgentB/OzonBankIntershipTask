using System;
using Microsoft.EntityFrameworkCore;

namespace OzonBankInternshipTask.Database;

public class PostgresContext : Microsoft.EntityFrameworkCore.DbContext
{
    private readonly string _connectionString;

    public PostgresContext(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("PostgressConnection") 
            ?? throw new ArgumentNullException($"Конфигурация не содержит строки подключения к базе данных. Проверьте наличие переменной окружения PostgressConnection");
        Database.EnsureCreated();
    }

    public DbSet<RatioModel> Values {get;}

    public string HashText(string? input)
    {
        throw new NotImplementedException();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RatioModel>(entity =>
        {
            entity.ToTable("Ratio", t => t.HasCheckConstraint(
                "CK_Report_NoNotFoundStatus",
                "\"Status\" <> 'NOT_FOUND'"
            ));

            entity.HasKey(e => e.RequestHash);

            entity.HasIndex(e => e.RequestId)
                .IsUnique();

            entity.HasIndex(e=>e.Status);

            entity.Property(e => e.Status)
                .IsRequired();
                
            entity.Property(e => e.RequestHash)
                .HasColumnType("bytea");
        });
        
    }
    
}
