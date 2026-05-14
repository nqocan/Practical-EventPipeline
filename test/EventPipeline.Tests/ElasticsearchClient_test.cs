using System.Net;
using EventPipeline.Data.Models;
using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;
using Microsoft.Extensions.Options;

namespace EventPipeline.Tests;

public class ElasticsearchClient_test
{
    private static OrderSnapshot MakeSnapshot(long id = 1) =>
        new()
        {
            Id = id,
            CustomerId = 42,
            Status = OrderStatus.Pending,
            TotalAmount = 99.99m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

    private static (ElasticsearchClient Client, List<HttpRequestMessage> Captured) MakeClient(
        HttpStatusCode status = HttpStatusCode.OK
    )
    {
        var captured = new List<HttpRequestMessage>();
        var handler = new StubHandler(req =>
        {
            captured.Add(req);
            return new HttpResponseMessage(status);
        });
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://es:9200/") };
        var options = Options.Create(
            new ElasticsearchOptions { Uri = "http://es:9200/", Index = "orders" }
        );
        return (new ElasticsearchClient(httpClient, options), captured);
    }

    [Fact]
    public async Task UpsertAsync_SendsPutToDocEndpoint()
    {
        // Arrange
        var (client, captured) = MakeClient();

        // Act
        await client.UpsertAsync(MakeSnapshot(id: 5), CancellationToken.None);

        // Assert
        Assert.Single(captured);
        Assert.Equal(HttpMethod.Put, captured[0].Method);
        Assert.Equal("http://es:9200/orders/_doc/5", captured[0].RequestUri!.ToString());
    }

    [Fact]
    public async Task UpsertAsync_ServerError_Throws()
    {
        // Arrange
        var (client, _) = MakeClient(HttpStatusCode.InternalServerError);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.UpsertAsync(MakeSnapshot(), CancellationToken.None)
        );
    }

    [Fact]
    public async Task DeleteAsync_SendsDeleteToDocEndpoint()
    {
        // Arrange
        var (client, captured) = MakeClient();

        // Act
        await client.DeleteAsync(7, CancellationToken.None);

        // Assert
        Assert.Single(captured);
        Assert.Equal(HttpMethod.Delete, captured[0].Method);
        Assert.Equal("http://es:9200/orders/_doc/7", captured[0].RequestUri!.ToString());
    }

    [Fact]
    public async Task DeleteAsync_NotFound_DoesNotThrow()
    {
        // Arrange
        var (client, _) = MakeClient(HttpStatusCode.NotFound);

        // Act & Assert (no exception expected)
        await client.DeleteAsync(7, CancellationToken.None);
    }

    [Fact]
    public async Task DeleteAsync_ServerError_Throws()
    {
        // Arrange
        var (client, _) = MakeClient(HttpStatusCode.InternalServerError);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.DeleteAsync(7, CancellationToken.None)
        );
    }

    private class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken ct
        ) => Task.FromResult(respond(request));
    }

}
