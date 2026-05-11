using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;

namespace EventPipeline.Worker.Handlers;

public class OrderAnalyticsHandler : IOrderEventHandler
{
    private readonly IClickHouseClient _client;

    public OrderAnalyticsHandler(IClickHouseClient client) => _client = client;

    public async Task HandleAsync(CdcEvent<OrderSnapshot> evt, CancellationToken ct)
    {
        var snapshot = evt.After ?? evt.Before!;
        await _client.InsertAsync(snapshot, evt.Op, evt.TsMs, ct);
    }
}
