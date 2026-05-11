namespace EventPipeline.Worker.Infrastructure;

public class KafkaOptions
{
    public string BootstrapServers { get; set; } = "";
    public string GroupId { get; set; } = "";
    public string Topic { get; set; } = "";
    public string DlqTopic { get; set; } = "";
}

public class ElasticsearchOptions
{
    public string Uri { get; set; } = "";
    public string Index { get; set; } = "";
}

public class ClickHouseOptions
{
    public string ConnectionString { get; set; } = "";
}
