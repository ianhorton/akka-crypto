namespace AkkaCrypto.App;

public class ApplicationStartupActor : ReceiveActor
{
	public sealed class StartApplication { }

	public ApplicationStartupActor()
	{
		Receive<StartApplication>(_ =>
		{
			var instrumentSubscriber = Context.ActorOf(Props.Create<InstrumentSubscriberActor>(), "instrumentSubscriber");
			instrumentSubscriber.Tell(new Messages.StartWebSocket<InstrumentChannelRequestParams>(new Uri("wss://ws.kraken.com/v2"), new SubscribeRequest<InstrumentChannelRequestParams>(new InstrumentChannelRequestParams())));
			//Console.WriteLine("Starting!");
		});
	}
}
