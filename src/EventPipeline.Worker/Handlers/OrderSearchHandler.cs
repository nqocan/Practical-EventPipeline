using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;

namespace EventPipeline.Worker.Handlers;

public class OrderSearchHandler : IOrderEventHandler
{
    private readonly IElasticsearchClient _client;

    public OrderSearchHandler(IElasticsearchClient client) => _client = client;

    public async Task HandleAsync(CdcEvent<OrderSnapshot> evt, CancellationToken ct)
    {
        switch (evt.Op)
        {
            case "c" or "u" or "r":
                await _client.UpsertAsync(evt.After!, ct);
                break;
            case "d":
                await _client.DeleteAsync(evt.Before!.Id, ct);
                break;
        }
    }
}
