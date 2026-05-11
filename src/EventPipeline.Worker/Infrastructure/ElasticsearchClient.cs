using EventPipeline.Worker.Models;
using Microsoft.Extensions.Options;
using Nest;

namespace EventPipeline.Worker.Infrastructure;

public interface IElasticsearchClient
{
    Task UpsertAsync(OrderSnapshot order, CancellationToken ct);
    Task DeleteAsync(long orderId, CancellationToken ct);
}

public class ElasticsearchClient : IElasticsearchClient
{
    private readonly IElasticClient _nestClient;
    private readonly string _index;

    public ElasticsearchClient(IOptions<ElasticsearchOptions> options)
    {
        var settings = new ConnectionSettings(new Uri(options.Value.Uri))
            .DefaultIndex(options.Value.Index);
        _nestClient = new Nest.ElasticClient(settings);
        _index = options.Value.Index;
    }

    public async Task UpsertAsync(OrderSnapshot order, CancellationToken ct)
    {
        var response = await _nestClient.IndexAsync(
            order, i => i.Id(order.Id).Index(_index), ct);
        if (!response.IsValid)
            throw new InvalidOperationException(
                $"Elasticsearch upsert failed: {response.DebugInformation}");
    }

    public async Task DeleteAsync(long orderId, CancellationToken ct)
    {
        var response = await _nestClient.DeleteAsync<OrderSnapshot>(
            orderId, d => d.Index(_index), ct);
        if (!response.IsValid && response.Result != Result.NotFound)
            throw new InvalidOperationException(
                $"Elasticsearch delete failed: {response.DebugInformation}");
    }
}
