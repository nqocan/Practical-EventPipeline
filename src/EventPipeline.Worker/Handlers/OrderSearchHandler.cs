using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;

namespace EventPipeline.Worker.Handlers;

public class OrderSearchHandler(IElasticsearchClient client) : IOrderEventHandler
{
    public async Task HandleAsync(CdcEvent<OrderSnapshot> evt, CancellationToken ct)
    {
        switch (evt.Op)
        {
            case "c" or "u" or "r":
                await client.UpsertAsync(evt.After!, ct);
                break;
            case "d":
                await client.DeleteAsync(evt.Before!.Id, ct);
                break;
            default:
                throw new InvalidOperationException($"Unrecognised CDC operation: '{evt.Op}'");
        }
    }
}
