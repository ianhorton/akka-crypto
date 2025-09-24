using System.Text.Json;
using System.Text.Json.Serialization;
using AkkaCrypto.App.Models.Base;

namespace AkkaCrypto.App.Models.Serializers;

public static class JsonSerializerService
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true,
        Converters = 
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        }
    };

    private static readonly JsonSerializerOptions _prettyOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true,
        Converters = 
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        }
    };

    public static string Serialize<T>(T obj, bool prettyPrint = false)
    {
        return JsonSerializer.Serialize(obj, prettyPrint ? _prettyOptions : _options);
    }

    public static T? Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, _options);
    }

    public static async Task<T?> DeserializeAsync<T>(Stream stream, CancellationToken cancellationToken = default)
    {
        return await JsonSerializer.DeserializeAsync<T>(stream, _options, cancellationToken);
    }

    public static async Task SerializeAsync<T>(Stream stream, T obj, bool prettyPrint = false, CancellationToken cancellationToken = default)
    {
        await JsonSerializer.SerializeAsync(stream, obj, prettyPrint ? _prettyOptions : _options, cancellationToken);
    }

    public static ChannelStatusMessage? DeserializeChannelStatus(string json)
    {
        return Deserialize<ChannelStatusMessage>(json);
    }

    public static HeartbeatMessage? DeserializeHeartbeat(string json)
    {
        return Deserialize<HeartbeatMessage>(json);
    }

    public static SubscribeResultMessage? DeserializeSubscribeResult(string json)
    {
        return Deserialize<SubscribeResultMessage>(json);
    }

    public static InstrumentMessage? DeserializeInstrument(string json)
    {
        return Deserialize<InstrumentMessage>(json);
    }

    public static IMessage? DeserializeMessage(string json)
    {
        var doc = JsonDocument.Parse(json);
        if (doc.RootElement.TryGetProperty("channel", out var channelElement))
        {
            var channel = channelElement.GetString();
            return channel switch
            {
                "heartbeat" => DeserializeHeartbeat(json),
                "status" => DeserializeChannelStatus(json),
                "instrument" => DeserializeInstrument(json),
                _ => null
            };
        }
        
        if (doc.RootElement.TryGetProperty("method", out _))
        {
            return DeserializeSubscribeResult(json);
        }
        
        return null;
    }
}