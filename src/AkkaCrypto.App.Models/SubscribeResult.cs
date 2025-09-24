using System.Text.Json.Serialization;
using AkkaCrypto.App.Models.Base;

namespace AkkaCrypto.App.Models;

public class SubscribeResultMessage : BaseResponseMessage
{
    [JsonPropertyName("method")]
    public string Method { get; set; } = string.Empty;

    [JsonPropertyName("result")]
    public SubscribeResultData Result { get; set; } = new();
}

public class SubscribeResultData
{
    [JsonPropertyName("channel")]
    public string Channel { get; set; } = string.Empty;

    [JsonPropertyName("snapshot")]
    public bool Snapshot { get; set; }

    [JsonPropertyName("warnings")]
    public List<string> Warnings { get; set; } = new();
}