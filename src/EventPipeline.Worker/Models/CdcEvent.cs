using System.Text.Json.Serialization;

namespace EventPipeline.Worker.Models;

public class CdcEvent<T>
{
    [JsonPropertyName("op")]
    public string Op { get; set; } = "";

    [JsonPropertyName("before")]
    public T? Before { get; set; }

    [JsonPropertyName("after")]
    public T? After { get; set; }

    [JsonPropertyName("ts_ms")]
    public long TsMs { get; set; }
}
