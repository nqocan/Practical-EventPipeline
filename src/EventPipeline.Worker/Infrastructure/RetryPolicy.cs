using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;

namespace EventPipeline.Worker.Infrastructure;

public class RetryPolicy
{
    private const int MaxAttempts = 5;
    private readonly ILogger<RetryPolicy> _logger;
    private readonly Func<TimeSpan, CancellationToken, Task> _delay;

    public RetryPolicy(ILogger<RetryPolicy> logger)
        : this(logger, Task.Delay) { }

    public RetryPolicy(ILogger<RetryPolicy> logger, Func<TimeSpan, CancellationToken, Task> delay)
    {
        _logger = logger;
        _delay = delay;
    }

    // Returns true if operation succeeded, false if routed to DLQ.
    // Throws only if onExhausted itself throws (DLQ publish failed).
    public async Task<bool> ExecuteAsync(
        Func<CancellationToken, Task> operation,
        Func<CancellationToken, Task> onExhausted,
        CancellationToken ct)
    {
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await operation(ct);
                return true;
            }
            catch (Exception ex) when (IsTransient(ex))
            {
                _logger.LogWarning(ex, "Transient failure on attempt {Attempt}/{Max}", attempt, MaxAttempts);
                if (attempt == MaxAttempts)
                    break;
                await _delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)), ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Permanent failure — routing to DLQ immediately");
                await onExhausted(ct);
                return false;
            }
        }

        _logger.LogError("Exhausted {Max} attempts — routing to DLQ", MaxAttempts);
        await onExhausted(ct);
        return false;
    }

    private static bool IsTransient(Exception ex) =>
        ex is HttpRequestException or SocketException or TimeoutException or IOException;
}
