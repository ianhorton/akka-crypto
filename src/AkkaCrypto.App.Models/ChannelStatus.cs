using System.Text.Json.Serialization;
using AkkaCrypto.App.Models.Base;

namespace AkkaCrypto.App.Models;

public class ChannelStatusMessage : BaseChannelMessage
{
    [JsonPropertyName("data")]
    public List<ChannelStatusData> Data { get; set; } = new();
}

public class ChannelStatusData
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    [JsonPropertyName("system")]
    public string System { get; set; } = string.Empty;

    [JsonPropertyName("api_version")]
    public string ApiVersion { get; set; } = string.Empty;

    [JsonPropertyName("connection_id")]
    public ulong ConnectionId { get; set; }
}