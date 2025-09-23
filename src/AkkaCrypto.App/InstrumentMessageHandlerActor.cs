namespace AkkaCrypto.App;

public class InstrumentMessageHandlerActor : MessageHandlerActorBase
{
	public sealed class InstrumentsReceived
	{
		public string[] Instruments { get; }
		public InstrumentsReceived(string[] instruments) => Instruments = instruments;
	}

	public InstrumentMessageHandlerActor()
	{

		Receive<InstrumentsReceived>(_ =>
		{
			//var wsManager = Context.ActorOf(Props.Create<WebSocketManagerActor>(), "websocketManager");
			//wsManager.Tell(new Messages.StartWebSocket<InstrumentChannel>(new Uri("wss://ws.kraken.com/v2"), new SubscribeRequest<InstrumentChannel>(new InstrumentChannel())));
			Console.WriteLine(_.Instruments);
		});
	}

	protected override void ProcessMessage(string message)
	{
		// Custom processing logic for InstrumentMessageHandlerActor
		Console.WriteLine($"InstrumentMessageHandlerActor processed: {message}");
	}
}