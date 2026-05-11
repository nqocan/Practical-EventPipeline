using EventPipeline.Worker.Models;

namespace EventPipeline.Worker.Handlers;

public interface IOrderEventHandler
{
    Task HandleAsync(CdcEvent<OrderSnapshot> evt, CancellationToken ct);
}
