using System.Text.Json.Serialization;

namespace AkkaCrypto.App.Models.Base;

public interface IMessage
{
}

public abstract class BaseMessage : IMessage
{
    [JsonPropertyName("channel")]
    public string Channel { get; set; } = string.Empty;
}

public abstract class BaseChannelMessage : BaseMessage
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
}

public abstract class BaseChannelMessage<TData> : BaseChannelMessage where TData : class, new()
{
    [JsonPropertyName("data")]
    public TData Data { get; set; } = new();
}

public abstract class BaseResponseMessage : IMessage
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    [JsonPropertyName("time_in")]
    public DateTime TimeIn { get; set; }
    
    [JsonPropertyName("time_out")]
    public DateTime TimeOut { get; set; }
}

public interface IStatusModel
{
    [JsonPropertyName("status")]
    string Status { get; set; }
}