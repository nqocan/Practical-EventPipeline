using System.Text.Json;
using Confluent.Kafka;
using EventPipeline.Worker.Handlers;
using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EventPipeline.Worker.Consumers;

public class OrderCdcConsumer : BackgroundService
{
    private readonly KafkaOptions _kafkaOptions;
    private readonly OrderSearchHandler _searchHandler;
    private readonly OrderAnalyticsHandler _analyticsHandler;
    private readonly RetryPolicy _retryPolicy;
    private readonly ILogger<OrderCdcConsumer> _logger;

    public OrderCdcConsumer(
        IOptions<KafkaOptions> kafkaOptions,
        OrderSearchHandler searchHandler,
        OrderAnalyticsHandler analyticsHandler,
        RetryPolicy retryPolicy,
        ILogger<OrderCdcConsumer> logger)
    {
        _kafkaOptions = kafkaOptions.Value;
        _searchHandler = searchHandler;
        _analyticsHandler = analyticsHandler;
        _retryPolicy = retryPolicy;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _kafkaOptions.BootstrapServers,
            GroupId = _kafkaOptions.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
        };

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = _kafkaOptions.BootstrapServers,
        };

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        using var dlqProducer = new ProducerBuilder<Null, string>(producerConfig).Build();

        consumer.Subscribe(_kafkaOptions.Topic);
        _logger.LogInformation("Subscribed to topic {Topic}", _kafkaOptions.Topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            ConsumeResult<string, string>? result = null;
            try
            {
                result = consumer.Consume(stoppingToken);

                CdcEvent<OrderSnapshot>? evt;
                try
                {
                    evt = JsonSerializer.Deserialize<CdcEvent<OrderSnapshot>>(result.Message.Value);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Deserialisation failed — routing to DLQ");
                    await dlqProducer.ProduceAsync(
                        _kafkaOptions.DlqTopic,
                        new Message<Null, string> { Value = result.Message.Value },
                        stoppingToken);
                    consumer.Commit(result);
                    continue;
                }

                if (evt is null)
                {
                    consumer.Commit(result);
                    continue;
                }

                var rawValue = result.Message.Value;

                Task PublishToDlqAsync(CancellationToken ct) =>
                    dlqProducer.ProduceAsync(
                        _kafkaOptions.DlqTopic,
                        new Message<Null, string> { Value = rawValue },
                        ct);

                var searchOk = await _retryPolicy.ExecuteAsync(
                    ct => _searchHandler.HandleAsync(evt, ct),
                    PublishToDlqAsync,
                    stoppingToken);

                if (!searchOk)
                {
                    consumer.Commit(result);
                    continue;
                }

                await _retryPolicy.ExecuteAsync(
                    ct => _analyticsHandler.HandleAsync(evt, ct),
                    PublishToDlqAsync,
                    stoppingToken);

                consumer.Commit(result);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                // DLQ publish failed — do NOT commit offset so the message is reprocessed
                _logger.LogCritical(ex, "Fatal error processing message — offset not committed");
            }
        }

        consumer.Close();
    }
}
