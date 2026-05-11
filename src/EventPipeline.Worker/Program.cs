using EventPipeline.Worker.Consumers;
using EventPipeline.Worker.Handlers;
using EventPipeline.Worker.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<KafkaOptions>(builder.Configuration.GetSection("Kafka"));
builder.Services.Configure<ElasticsearchOptions>(builder.Configuration.GetSection("Elasticsearch"));
builder.Services.Configure<ClickHouseOptions>(builder.Configuration.GetSection("ClickHouse"));

builder.Services.AddSingleton<IElasticsearchClient, ElasticsearchClient>();
builder.Services.AddSingleton<IClickHouseClient, ClickHouseClient>();
builder.Services.AddSingleton<RetryPolicy>();
builder.Services.AddSingleton<OrderSearchHandler>();
builder.Services.AddSingleton<OrderAnalyticsHandler>();

builder.Services.AddHostedService<OrderCdcConsumer>();

var host = builder.Build();
host.Run();
