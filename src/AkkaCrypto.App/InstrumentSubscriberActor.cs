namespace AkkaCrypto.App;

public class InstrumentSubscriberActor : WebSocketSubscriberActorBase<InstrumentChannelRequestParams, InstrumentMessageHandlerActor>
{
	public InstrumentSubscriberActor()
	{
		// Additional initialization if needed
	}
}


public class TickerSubscriberActor : WebSocketSubscriberActorBase<TickerChannelRequestParams, TickerMessageHandlerActor>
{
	public TickerSubscriberActor()
	{
		// Additional initialization if needed
	}
}

