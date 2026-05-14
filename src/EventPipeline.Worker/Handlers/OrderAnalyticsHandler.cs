using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;

namespace EventPipeline.Worker.Handlers;

public class OrderAnalyticsHandler(IClickHouseClient client) : IOrderEventHandler
{
    public async Task HandleAsync(CdcEvent<OrderSnapshot> evt, CancellationToken ct)
    {
        var snapshot = evt.After ?? evt.Before!;
        await client.InsertAsync(snapshot, evt.Op, evt.TsMs, ct);
    }
}
