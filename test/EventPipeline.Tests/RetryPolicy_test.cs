using EventPipeline.Worker.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace EventPipeline.Tests;

public class RetryPolicy_test
{
    private static RetryPolicy CreateFast() =>
        new(NullLogger<RetryPolicy>.Instance, (_, _) => Task.CompletedTask);

    [Fact]
    public async Task ExecuteAsync_SucceedsFirstAttempt_ReturnsTrueNoDlq()
    {
        // Arrange
        var policy = CreateFast();
        var dlqCalled = false;

        // Act
        var result = await policy.ExecuteAsync(
            _ => Task.CompletedTask,
            _ => { dlqCalled = true; return Task.CompletedTask; },
            CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.False(dlqCalled);
    }

    [Fact]
    public async Task ExecuteAsync_TransientThenSucceeds_ReturnsTrueNoDlq()
    {
        // Arrange
        var policy = CreateFast();
        var attempts = 0;
        var dlqCalled = false;

        // Act
        var result = await policy.ExecuteAsync(
            _ =>
            {
                attempts++;
                if (attempts < 3) throw new HttpRequestException("transient");
                return Task.CompletedTask;
            },
            _ => { dlqCalled = true; return Task.CompletedTask; },
            CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Equal(3, attempts);
        Assert.False(dlqCalled);
    }

    [Fact]
    public async Task ExecuteAsync_PermanentException_CallsDlqAfterOneAttempt()
    {
        // Arrange
        var policy = CreateFast();
        var attempts = 0;
        var dlqCalled = false;

        // Act
        var result = await policy.ExecuteAsync(
            _ => { attempts++; throw new ArgumentException("bad data"); },
            _ => { dlqCalled = true; return Task.CompletedTask; },
            CancellationToken.None);

        // Assert
        Assert.False(result);
        Assert.Equal(1, attempts);
        Assert.True(dlqCalled);
    }

    [Fact]
    public async Task ExecuteAsync_FiveTransientFailures_CallsDlqAfterFiveAttempts()
    {
        // Arrange
        var policy = CreateFast();
        var attempts = 0;
        var dlqCalled = false;

        // Act
        var result = await policy.ExecuteAsync(
            _ => { attempts++; throw new TimeoutException("timeout"); },
            _ => { dlqCalled = true; return Task.CompletedTask; },
            CancellationToken.None);

        // Assert
        Assert.False(result);
        Assert.Equal(5, attempts);
        Assert.True(dlqCalled);
    }
}
