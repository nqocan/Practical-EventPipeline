using System.Net;
using System.Net.Http.Json;
using EventPipeline.Worker.Models;
using Microsoft.Extensions.Options;

namespace EventPipeline.Worker.Infrastructure;

public interface IElasticsearchClient
{
    Task UpsertAsync(OrderSnapshot order, CancellationToken ct);
    Task DeleteAsync(long orderId, CancellationToken ct);
}

public class ElasticsearchClient(HttpClient httpClient, IOptions<ElasticsearchOptions> options)
    : IElasticsearchClient
{
    private readonly string _index = options.Value.Index;

    public async Task UpsertAsync(OrderSnapshot order, CancellationToken ct)
    {
        var response = await httpClient.PutAsJsonAsync($"{_index}/_doc/{order.Id}", order, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(long orderId, CancellationToken ct)
    {
        var response = await httpClient.DeleteAsync($"{_index}/_doc/{orderId}", ct);
        if (response.StatusCode != HttpStatusCode.NotFound)
            response.EnsureSuccessStatusCode();
    }
}
