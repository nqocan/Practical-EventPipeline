using EventPipeline.Worker.Handlers;
using EventPipeline.Worker.Models;

namespace EventPipeline.Worker.Consumers;

public class OrderCdcConsumer(
    [FromKeyedServices("search")] IOrderEventHandler searchHandler,
    [FromKeyedServices("analytics")] IOrderEventHandler analyticsHandler
) : ICdcMessageHandler<OrderSnapshot>
{
    public async Task HandleAsync(
        CdcEvent<OrderSnapshot> evt,
        Func<CancellationToken, Task> publishToDlq,
        CancellationToken ct
    )
    {
        try
        {
            await searchHandler.HandleAsync(evt, ct);
            await analyticsHandler.HandleAsync(evt, ct);
        }
        catch (Exception)
        {
            await publishToDlq(ct);
        }
    }
}
