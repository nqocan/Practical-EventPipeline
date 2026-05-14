using System.Text.Json;
using Confluent.Kafka;
using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace EventPipeline.Worker.Consumers;

public class KafkaCdcConsumerBase<T>(
    IOptions<KafkaOptions> kafkaOptions,
    IServiceProvider sp,
    ILogger<KafkaCdcConsumerBase<T>> logger
) : BackgroundService
{
    private readonly KafkaOptions _kafkaOptions = kafkaOptions.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var consumer = new ConsumerBuilder<string, string>(
            new ConsumerConfig
            {
                BootstrapServers = _kafkaOptions.BootstrapServers,
                GroupId = _kafkaOptions.GroupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false,
            }
        ).Build();

        using var dlqProducer = new ProducerBuilder<Null, string>(
            new ProducerConfig { BootstrapServers = _kafkaOptions.BootstrapServers }
        ).Build();

        consumer.Subscribe(_kafkaOptions.Topic);
        logger.LogInformation("Subscribed to topic {Topic}", _kafkaOptions.Topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            ConsumeResult<string, string>? consumeResult = null;
            try
            {
                consumeResult = consumer.Consume(stoppingToken);

                CdcEvent<T>? evt;
                try
                {
                    evt = JsonSerializer.Deserialize<CdcEvent<T>>(consumeResult.Message.Value);
                }
                catch (JsonException ex)
                {
                    logger.LogError(ex, "Deserialisation failed — routing to DLQ");
                    await dlqProducer.ProduceAsync(
                        _kafkaOptions.DlqTopic,
                        new Message<Null, string> { Value = consumeResult.Message.Value },
                        stoppingToken
                    );
                    consumer.Commit(consumeResult);
                    continue;
                }

                if (evt is null)
                {
                    consumer.Commit(consumeResult);
                    continue;
                }

                var rawValue = consumeResult.Message.Value;
                Task PublishToDlqAsync(CancellationToken ct) =>
                    dlqProducer.ProduceAsync(
                        _kafkaOptions.DlqTopic,
                        new Message<Null, string> { Value = rawValue },
                        ct
                    );

                using var scope = sp.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<ICdcMessageHandler<T>>();
                await handler.HandleAsync(evt, PublishToDlqAsync, stoppingToken);
                consumer.Commit(consumeResult);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                // DLQ publish failed — do NOT commit offset so the message is reprocessed
                logger.LogCritical(ex, "Fatal error processing message — offset not committed");
            }
        }

        consumer.Close();
    }
}
