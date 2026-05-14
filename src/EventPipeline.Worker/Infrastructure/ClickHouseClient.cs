using ClickHouse.Client.ADO;
using ClickHouse.Client.ADO.Parameters;
using EventPipeline.Worker.Models;
using Microsoft.Extensions.Options;

namespace EventPipeline.Worker.Infrastructure;

public interface IClickHouseClient
{
    Task InsertAsync(OrderSnapshot order, string op, long tsMs, CancellationToken ct);
}

public class ClickHouseClient : IClickHouseClient
{
    private readonly string _connectionString;

    public ClickHouseClient(IOptions<ClickHouseOptions> options)
    {
        _connectionString = options.Value.ConnectionString;
    }

    public async Task InsertAsync(OrderSnapshot order, string op, long tsMs, CancellationToken ct)
    {
        await using var connection = new ClickHouseConnection(_connectionString);
        await connection.OpenAsync(ct);
        using var command = connection.CreateCommand();
        command.CommandText =
            @"
            INSERT INTO order_events
                (Id, CustomerId, Status, TotalAmount, CreatedAt, UpdatedAt, Op, TsMs)
            SELECT @Id, @CustomerId, @Status, @TotalAmount, @CreatedAt, @UpdatedAt, @Op, @TsMs";
        command.Parameters.Add(
            new ClickHouseDbParameter { ParameterName = "Id", Value = order.Id }
        );
        command.Parameters.Add(
            new ClickHouseDbParameter { ParameterName = "CustomerId", Value = order.CustomerId }
        );
        command.Parameters.Add(
            new ClickHouseDbParameter { ParameterName = "Status", Value = (int)order.Status }
        );
        command.Parameters.Add(
            new ClickHouseDbParameter { ParameterName = "TotalAmount", Value = order.TotalAmount }
        );
        command.Parameters.Add(
            new ClickHouseDbParameter { ParameterName = "CreatedAt", Value = order.CreatedAt }
        );
        command.Parameters.Add(
            new ClickHouseDbParameter { ParameterName = "UpdatedAt", Value = order.UpdatedAt }
        );
        command.Parameters.Add(new ClickHouseDbParameter { ParameterName = "Op", Value = op });
        command.Parameters.Add(new ClickHouseDbParameter { ParameterName = "TsMs", Value = tsMs });
        await command.ExecuteNonQueryAsync(ct);
    }
}
