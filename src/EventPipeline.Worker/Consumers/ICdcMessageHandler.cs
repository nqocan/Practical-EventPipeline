using EventPipeline.Worker.Models;

namespace EventPipeline.Worker.Consumers;

public interface ICdcMessageHandler<T>
{
    Task HandleAsync(
        CdcEvent<T> evt,
        Func<CancellationToken, Task> publishToDlq,
        CancellationToken ct
    );
}
