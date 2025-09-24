namespace AkkaCrypto.App;

public interface ISubscribeRequestParams
{
	public string Channel { get; }
}

/*
{
    "method": "subscribe",
    "params": {
        "channel": "ticker",
        "symbol": [
            "ALGO/USD"
        ]
    }
}
*/

public interface ITickerSubscribeRequestParams : ISubscribeRequestParams
{
	public string[] Symbol { get; }
}

public class TickerChannelRequestParams : ITickerSubscribeRequestParams
{
	public string Channel => "ticker";
	public string[] Symbol { get; private set; }

	public TickerChannelRequestParams(string symbol)
	{
		Symbol = new[] { symbol };
	}
}

public class InstrumentChannelRequestParams : ISubscribeRequestParams
{
	public string Channel => "instrument";
}

public class SubscribeRequest<TParams> where TParams : ISubscribeRequestParams
{
	public SubscribeRequest(TParams @params)
	{
		Params = @params;
	}

	public string Method { get { return "subscribe"; } }
	public TParams Params { get; private set; }
}