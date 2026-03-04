using CompraProgramada.Domain.Interfaces.Services;
using CompraProgramada.Domain.Exceptions;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CompraProgramada.Infrastructure.Messaging;

public class KafkaPublisher : IKafkaPublisher
{
    private readonly IProducer<Null, string> _producer;
    private readonly ILogger<KafkaPublisher> _logger;

    private const string TopicIRDedoDuro = "ir-dedo-duro";
    private const string TopicIRVenda = "ir-venda";

    public KafkaPublisher(IConfiguration config, ILogger<KafkaPublisher> logger)
    {
        _logger = logger;
        var cfg = new ProducerConfig
        {
            BootstrapServers = config["Kafka:BootstrapServers"] ?? "localhost:9092",
            Acks = Acks.All,
            MessageSendMaxRetries = 3
        };
        _producer = new ProducerBuilder<Null, string>(cfg).Build();
    }

    public async Task PublicarIRDedoDuroAsync(IRDedoDuroMessage msg, CancellationToken ct = default)
        => await PublicarAsync(TopicIRDedoDuro, msg, ct);

    public async Task PublicarIRVendaAsync(IRVendaMessage msg, CancellationToken ct = default)
        => await PublicarAsync(TopicIRVenda, msg, ct);

    private async Task PublicarAsync<T>(string topic, T msg, CancellationToken ct)
    {
        try
        {
            var json = JsonSerializer.Serialize(msg);
            await _producer.ProduceAsync(topic, new Message<Null, string> { Value = json }, ct);
            _logger.LogDebug("Kafka publicado em {Topic}", topic);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao publicar no Kafka. Topic: {Topic}", topic);
            throw new DomainException("Erro ao publicar no tópico Kafka.", "KAFKA_INDISPONIVEL");
        }
    }
}