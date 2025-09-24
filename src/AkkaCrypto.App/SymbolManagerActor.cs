using AkkaCrypto.App;

public class SymbolManagerActor : ReceiveActor
{
    public SymbolManagerActor(string symbol)
    {
        Receive<string>(symbol =>
        {
            Console.WriteLine($"Received: {symbol}");
            //Console.WriteLine(message);
            // Process your message here
            var tic = Context.ActorOf(Props.Create(() => new TickerSubscriberActor()), symbol.Replace("/", "-").Replace("[", "").Replace("]", ""));
            tic.Tell(new Messages.StartWebSocket<TickerChannelRequestParams>(new Uri("wss://ws.kraken.com/v2"), new SubscribeRequest<TickerChannelRequestParams>(new TickerChannelRequestParams(symbol))));
        });
    }
}
