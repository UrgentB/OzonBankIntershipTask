using OzonBankInternshipTask;
using OzonBankInternshipTask.Services;
using OzonBankInternshipTask.Database;
using Confluent.Kafka;
using OzonBankInternshipTask.Utils;
using Microsoft.Extensions.Options;
using Confluent.SchemaRegistry.Serdes.Protobuf;
using Confluent.SchemaRegistry.Serdes;
using Confluent.Kafka.SyncOverAsync;

var builder = WebApplication.CreateBuilder(args);

// Настройка Grpc
builder.Services.AddGrpc();
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddGrpcReflection();
}

// Настройка базы данных и репозитория
builder.Services.AddDbContext<PostgresContext>();
builder.Services.AddScoped<IRepository<RatioModel, byte[], 
    (byte[] hash, Guid requestId), (Guid id, int ratio, int count)>, 
    RatioRepository>();
builder.Services.AddScoped<RatioService>();

//Настройка Kafka
builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("Kafka"));
builder.Services.AddSingleton<IConsumer<Ignore, RatioRequest>>(sp =>
{
    var options = sp.GetRequiredService<IOptions<KafkaSettings>>().Value;
    var config = new ConsumerConfig
    {
        BootstrapServers = options.BootstrapServers,
        GroupId = options.GroupId
    };

    return new ConsumerBuilder<Ignore, RatioRequest>(config)
        .SetValueDeserializer(new ProtobufDeserializer<RatioRequest>().AsSyncOverAsync())
        .Build();
});

var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.MapGrpcReflectionService();
}

// Маршруты gRPC сервисов
app.MapGrpcService<RatioService>();

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
