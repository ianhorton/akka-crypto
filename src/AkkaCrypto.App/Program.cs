using Akka.Hosting;
using Akka.Streams;
using Akka.Streams.Dsl;
using Microsoft.Extensions.Hosting;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

var hostBuilder = new HostBuilder();

hostBuilder.ConfigureServices((context, services) =>
{
    services.AddAkka("LocalSystem", (builder, servicePovider) =>
    {
        builder.ConfigureLoggers(logConfig => { logConfig.AddLoggerFactory(); });

        builder.WithActors((system, registry, resolver) =>
        {
			var startup = system.ActorOf(Props.Create<ApplicationStartupActor>(), "startup");
			startup.Tell(new ApplicationStartupActor.StartApplication());
		});

    });
});

var host = hostBuilder.Build();

await host.RunAsync();


public class WebSocketManagerActor : ReceiveActor
{
	public sealed class StartWebSocket
	{
		public Uri Uri { get; }
		public ISubscribeRequest SubscribeRequest { get; }
		public StartWebSocket(Uri uri, ISubscribeRequest subscribeRequest)
		{
			Uri = uri;
			SubscribeRequest = subscribeRequest;
		}
	}

	public sealed class StopWebSocket { }

	public sealed class WebSocketCompleted { }
	public sealed class WebSocketFailed { public Exception Exception { get; } public WebSocketFailed(Exception ex) => Exception = ex; }

	private readonly IActorRef _messageActor;
	private readonly IMaterializer _materializer;
	private CancellationTokenSource? _cancellationTokenSource;

	public WebSocketManagerActor()
	{
		_messageActor = Context.ActorOf(Props.Create<MessageActor>(), "messageActor");
		_materializer = Context.System.Materializer();

		Receive<StartWebSocket>(start =>
		{
			Console.WriteLine($"Starting WebSocket connection to {start.Uri}");

			// Create queue source
			var queue = Source
				.Queue<string>(bufferSize: 64, OverflowStrategy.Backpressure)
				.To(Sink.ForEach<string>(message => _messageActor.Tell(message)))
				.Run(_materializer);

			// Start WebSocket pump using PipeTo pattern
			_cancellationTokenSource = new CancellationTokenSource();
			PumpWebSocketIntoQueue(start.Uri, start.SubscribeRequest, queue, _cancellationTokenSource.Token)
				.ContinueWith(task =>
				{
					if (task.IsFaulted)
						return new WebSocketFailed(task.Exception!.GetBaseException());
					else
						return (object)new WebSocketCompleted();
				})
				.PipeTo(Self);
		});

		Receive<StopWebSocket>(_ =>
		{
			Console.WriteLine("Stopping WebSocket connection");
			_cancellationTokenSource?.Cancel();
		});

		Receive<WebSocketCompleted>(_ =>
		{
			Console.WriteLine("WebSocket connection completed normally");
		});

		Receive<WebSocketFailed>(failed =>
		{
			Console.WriteLine($"WebSocket connection failed: {failed.Exception.Message}");
		});
	}

	protected override void PostStop()
	{
		_cancellationTokenSource?.Cancel();
		_cancellationTokenSource?.Dispose();
		base.PostStop();
	}

	// WebSocket pump method (from your document pattern)
	private static async Task PumpWebSocketIntoQueue(Uri uri, ISubscribeRequest subscribeRequest, ISourceQueueWithComplete<string> queue, CancellationToken ct)
	{
		using var ws = new ClientWebSocket();

		try
		{
			await ws.ConnectAsync(uri, ct);


			var subscribeJson = JsonSerializer.Serialize(subscribeRequest, new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.KebabCaseLower
			});
			Console.WriteLine(subscribeJson);

			await ws.SendAsync(Encoding.UTF8.GetBytes(subscribeJson), WebSocketMessageType.Text, true, ct);

			var buffer = new byte[32 * 1024];
			var sb = new StringBuilder();

			while (!ct.IsCancellationRequested && ws.State == WebSocketState.Open)
			{
				sb.Clear();
				WebSocketReceiveResult result;

				do
				{
					result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);

					if (result.MessageType == WebSocketMessageType.Close)
					{
						await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", ct);
						queue.Complete();
						return;
					}

					if (result.MessageType == WebSocketMessageType.Text)
						sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));

				} while (!result.EndOfMessage);

				if (result.MessageType == WebSocketMessageType.Text)
				{
					var offer = await queue.OfferAsync(sb.ToString());
					switch (offer)
					{
						case QueueOfferResult.Enqueued: break;
						case QueueOfferResult.Dropped: /* log if needed */ break;
						case QueueOfferResult.QueueClosed: return;
						case QueueOfferResult.Failure f: queue.Fail(f.Cause); return;
					}
				}
			}

			queue.Complete();
		}
		catch (OperationCanceledException)
		{
			queue.Complete();
		}
		catch (Exception ex)
		{
			queue.Fail(ex);
		}
	}
}


public class InsrumentChannelSubscribeRequest
{

}

public interface IParams
{
	public string Channel { get; }
}

public class InstrumentChannel : IParams
{
	public string Channel => "instrument";
}

public interface ISubscribeRequest
{
	public string Method { get; }
}

public class SubscribeRequest<TParams> : ISubscribeRequest
{
	public SubscribeRequest(TParams @params)
	{
		Params = @params;
	}

	public string Method { get { return "subscribe"; } }
	public TParams Params { get; private set; }
}


public class MessageActor : ReceiveActor
{
	public MessageActor()
	{
		Receive<string>(message =>
		{
			Console.WriteLine($"Received: {message}");
			// Process your message here
		});
	}
}


// Application startup actor
public class ApplicationStartupActor : ReceiveActor
{
	public sealed class StartApplication { }

	public ApplicationStartupActor()
	{
		Receive<StartApplication>(_ =>
		{
			var wsManager = Context.ActorOf(Props.Create<WebSocketManagerActor>(), "websocketManager");
			wsManager.Tell(new WebSocketManagerActor.StartWebSocket(new Uri("wss://ws.kraken.com/v2"), new SubscribeRequest<InstrumentChannel>(new InstrumentChannel())));
			//Console.WriteLine("Starting!");
		});
	}
}

