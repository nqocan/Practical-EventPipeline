using EventPipeline.Worker.Consumers;
using EventPipeline.Worker.Handlers;
using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<KafkaOptions>(builder.Configuration.GetSection("Kafka"));
builder.Services.Configure<ElasticsearchOptions>(builder.Configuration.GetSection("Elasticsearch"));
builder.Services.Configure<ClickHouseOptions>(builder.Configuration.GetSection("ClickHouse"));

builder.Services.AddHttpClient<IElasticsearchClient, ElasticsearchClient>(
    (sp, client) =>
    {
        var opts = sp.GetRequiredService<IOptions<ElasticsearchOptions>>().Value;
        client.BaseAddress = new Uri(opts.Uri.TrimEnd('/') + '/');
    }
);
builder.Services.AddSingleton<IClickHouseClient, ClickHouseClient>();

builder.Services.AddKeyedScoped<IOrderEventHandler, OrderSearchHandler>("search");
builder.Services.AddKeyedScoped<IOrderEventHandler, OrderAnalyticsHandler>("analytics");
builder.Services.AddScoped<ICdcMessageHandler<OrderSnapshot>, OrderCdcConsumer>();

builder.Services.AddHostedService<KafkaCdcConsumerBase<OrderSnapshot>>();

var host = builder.Build();
host.Run();
