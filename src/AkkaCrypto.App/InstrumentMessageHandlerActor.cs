using AkkaCrypto.App.Models;
using AkkaCrypto.App.Models.Base;
using AkkaCrypto.App.Models.Serializers;

namespace AkkaCrypto.App;


public class TickerMessageHandlerActor : MessageHandlerActorBase
{
	public TickerMessageHandlerActor()
	{

		Receive<string>(message =>
		{
			Console.WriteLine($"Received: {message}");
			//Console.WriteLine(message);
			// Process your message here

		});
	}

	protected override void ProcessMessage(string message)
	{
		Console.WriteLine($"Processing Ticker Message: {message}");
		// Implement your message processing logic here
	}
}

public class InstrumentMessageHandlerActor : MessageHandlerActorBase
{
	// public sealed class InstrumentsReceived
	// {
	// 	public string[] Instruments { get; }
	// 	public InstrumentsReceived(string[] instruments) => Instruments = instruments;
	// }

	public InstrumentMessageHandlerActor()
	{

		// Receive<InstrumentsReceived>(_ =>
		// {
		// 	//var wsManager = Context.ActorOf(Props.Create<WebSocketManagerActor>(), "websocketManager");
		// 	//wsManager.Tell(new Messages.StartWebSocket<InstrumentChannel>(new Uri("wss://ws.kraken.com/v2"), new SubscribeRequest<InstrumentChannel>(new InstrumentChannel())));
		// 	//Console.WriteLine(_.Instruments);
		// });
	}

	protected override void ProcessMessage(string message)
	{

		// Deserialize the message and determine its type
		var deserializedMessage = JsonSerializerService.DeserializeMessage(message);

		// Switch on the message type
		switch (deserializedMessage)
		{
			case InstrumentMessage instrumentMsg:
				//	Console.WriteLine($"Received Instrument message with {instrumentMsg.Data.Assets.Count} assets and {instrumentMsg.Data.Pairs.Count} pairs");
				// Process instrument data
				ProcessInstrumentData(instrumentMsg);
				break;

			case ChannelStatusMessage statusMsg:
				Console.WriteLine($"Received Channel Status: {statusMsg.Type}");
				// Process status update
				ProcessStatusUpdate(statusMsg);
				break;

			case HeartbeatMessage heartbeatMsg:
				//Console.WriteLine($"Received Heartbeat on channel: {heartbeatMsg.Channel}");
				// Process heartbeat
				//ProcessHeartbeat(heartbeatMsg);
				break;

			case SubscribeResultMessage subscribeMsg:
				Console.WriteLine($"Received Subscribe Result: Success={subscribeMsg.Success}, Method={subscribeMsg.Method}");
				// Process subscription result
				///ProcessSubscribeResult(subscribeMsg);
				break;

			case null:
				Console.WriteLine($"Could not deserialize message: {message}");
				break;

			default:
				Console.WriteLine($"Unknown message type: {deserializedMessage?.GetType().Name}");
				break;
		}
	}

	private void ProcessInstrumentData(InstrumentMessage message)
	{
		//Console.WriteLine(message);
		// // Extract instrument symbols from pairs
		// var instruments = message.Data.Pairs.Select(p => p.Symbol).ToArray();
		// Self.Tell(new InstrumentsReceived(instruments));

		// pick the euro pairs and pass them down to the next actor for handling
		var euroPairs = message.Data.Pairs.Where(p => p.Quote == "EUR" && p.Symbol.EndsWith("/EUR")).Select(p => p.Symbol).ToArray();
		//Console.WriteLine($"Euro Pairs: {string.Join(", ", euroPairs)}");

		foreach (var symbol in euroPairs)
		{
			// var symbolManager = Context.ActorOf(Props.Create(() => new SymbolManagerActor(symbol)), $"SymbolManager-{symbol.Replace("/", "_")}");
			// symbolManager.Tell(symbol);
			GetOrCreateSymbolManager(symbol).Forward(symbol);
		}
	}
	private IActorRef GetOrCreateSymbolManager(string symbol)
	{
		//var actorName = $"SymbolManager-{symbol.Replace("/", "_").Replace("[", "").Replace("]", "")}";
		var actorName = symbol.Replace("/", "-").Replace("[", "").Replace("]", "");
		var existingActor = Context.Child(actorName);
		if (existingActor.IsNobody())
		{
			var newActor = Context.ActorOf(Props.Create(() => new SymbolManagerActor(symbol)), actorName);
			return newActor;
		}
		return existingActor;
	}

	private void ProcessStatusUpdate(ChannelStatusMessage message)
	{
		Console.WriteLine(JsonSerializerService.Serialize(message));
		// Handle status updates
		if (message.Data.Any())
		{
			var status = message.Data.First();
			Console.WriteLine($"System: {status.System}, Version: {status.Version}");
		}
	}

	private void ProcessHeartbeat(HeartbeatMessage message)
	{
		// Handle heartbeat - typically just log or update last seen timestamp
		Console.WriteLine($"Heartbeat received at {DateTime.UtcNow}");
	}

	private void ProcessSubscribeResult(SubscribeResultMessage message)
	{
		// Handle subscription result
		if (!message.Success)
		{
			Console.WriteLine($"Subscription failed for channel: {message.Result.Channel}");
		}
		else
		{
			Console.WriteLine($"Successfully subscribed to: {message.Result.Channel}");
		}
	}
}