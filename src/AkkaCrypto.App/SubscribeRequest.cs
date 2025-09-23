namespace AkkaCrypto.App;

public interface ISubscribeRequestParams
{
	public string Channel { get; }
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