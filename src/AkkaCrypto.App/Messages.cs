namespace AkkaCrypto.App;

public static class Messages
{

    public class StartWebSocket<TParams> where TParams : ISubscribeRequestParams
    {
        public Uri Uri { get; }
        public SubscribeRequest<TParams> SubscribeRequest { get; }
        public StartWebSocket(Uri uri, SubscribeRequest<TParams> subscribeRequest)
        {
            Uri = uri;
            SubscribeRequest = subscribeRequest;
        }
    }

    public class StopWebSocket { }

    public class WebSocketCompleted { }
    public class WebSocketFailed { public Exception Exception { get; } public WebSocketFailed(Exception ex) => Exception = ex; }

}
