using System.Text.Json;

namespace AkkaCrypto.App.Models.Serializers;

public class SerializationExample
{
    public static async Task DemonstrateUsage()
    {
        var channelStatusJson = await File.ReadAllTextAsync("channel-status.json");
        var channelStatus = JsonSerializerService.DeserializeChannelStatus(channelStatusJson);
        
        if (channelStatus != null)
        {
            Console.WriteLine($"Channel: {channelStatus.Channel}");
            Console.WriteLine($"Type: {channelStatus.Type}");
            if (channelStatus.Data.Any())
            {
                var data = channelStatus.Data.First();
                Console.WriteLine($"Version: {data.Version}");
                Console.WriteLine($"System: {data.System}");
            }
        }

        var heartbeatJson = await File.ReadAllTextAsync("heartbeat.json");
        var heartbeat = JsonSerializerService.DeserializeHeartbeat(heartbeatJson);
        
        if (heartbeat != null)
        {
            Console.WriteLine($"Heartbeat Channel: {heartbeat.Channel}");
        }

        var subscribeResultJson = await File.ReadAllTextAsync("subscribe-result.json");
        var subscribeResult = JsonSerializerService.DeserializeSubscribeResult(subscribeResultJson);
        
        if (subscribeResult != null)
        {
            Console.WriteLine($"Method: {subscribeResult.Method}");
            Console.WriteLine($"Success: {subscribeResult.Success}");
            Console.WriteLine($"Channel: {subscribeResult.Result.Channel}");
        }

        var instrumentJson = await File.ReadAllTextAsync("instrument.json");
        var instrument = JsonSerializerService.DeserializeInstrument(instrumentJson);
        
        if (instrument != null)
        {
            Console.WriteLine($"Instrument Channel: {instrument.Channel}");
            Console.WriteLine($"Type: {instrument.Type}");
            Console.WriteLine($"Assets count: {instrument.Data.Assets.Count}");
            Console.WriteLine($"Pairs count: {instrument.Data.Pairs.Count}");
        }

        var newHeartbeat = new HeartbeatMessage { Channel = "heartbeat" };
        var serializedHeartbeat = JsonSerializerService.Serialize(newHeartbeat, prettyPrint: true);
        Console.WriteLine($"Serialized heartbeat:\n{serializedHeartbeat}");

        using var stream = new MemoryStream();
        await JsonSerializerService.SerializeAsync(stream, newHeartbeat);
        stream.Position = 0;
        var deserializedHeartbeat = await JsonSerializerService.DeserializeAsync<HeartbeatMessage>(stream);
        Console.WriteLine($"Round-trip heartbeat channel: {deserializedHeartbeat?.Channel}");
    }
}