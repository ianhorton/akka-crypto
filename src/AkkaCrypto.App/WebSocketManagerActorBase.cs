using Akka.Streams;
using Akka.Streams.Dsl;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace AkkaCrypto.App;

public class InstrumentSubscriberActor : WebSocketSubscriberActorBase<InstrumentChannelRequestParams, InstrumentMessageHandlerActor>
{
	public InstrumentSubscriberActor()
	{
		// Additional initialization if needed
	}
}


public abstract class WebSocketSubscriberActorBase<TRequestParams, TMessageHandler> : ReceiveActor
where TRequestParams : ISubscribeRequestParams, new()
where TMessageHandler : MessageHandlerActorBase, new()
{
	private readonly IActorRef _messageHandlerActor;
	private readonly IMaterializer _materializer;
	private CancellationTokenSource? _cancellationTokenSource;

	public WebSocketSubscriberActorBase()
	{
		_messageHandlerActor = Context.ActorOf(Props.Create<TMessageHandler>(), "messageHandlerActor");
		_materializer = Context.System.Materializer();

		Receive<Messages.StartWebSocket<TRequestParams>>(start =>
		{
			Console.WriteLine($"Starting WebSocket connection to {start.Uri}");

			// Create queue source
			var queue = Source
				.Queue<string>(bufferSize: 64, OverflowStrategy.Backpressure)
				.To(Sink.ForEach<string>(message => _messageHandlerActor.Tell(message)))
				.Run(_materializer);

			// Start WebSocket pump using PipeTo pattern
			_cancellationTokenSource = new CancellationTokenSource();
			PumpWebSocketIntoQueue(start.Uri, start.SubscribeRequest, queue, _cancellationTokenSource.Token)
				.ContinueWith(task =>
				{
					if (task.IsFaulted)
						return new Messages.WebSocketFailed(task.Exception!.GetBaseException());
					else
						return (object)new Messages.WebSocketCompleted();
				})
				.PipeTo(Self);
		});

		Receive<Messages.StopWebSocket>(_ =>
		{
			Console.WriteLine("Stopping WebSocket connection");
			_cancellationTokenSource?.Cancel();
		});

		Receive<Messages.WebSocketCompleted>(_ =>
		{
			Console.WriteLine("WebSocket connection completed normally");
		});

		Receive<Messages.WebSocketFailed>(failed =>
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

	private static async Task PumpWebSocketIntoQueue(Uri uri, SubscribeRequest<TRequestParams> subscribeRequest,
	ISourceQueueWithComplete<string> queue, CancellationToken ct)
	{
		using var clientWebSocket = new ClientWebSocket();

		try
		{
			await clientWebSocket.ConnectAsync(uri, ct);

			var subscribeJson = JsonSerializer.Serialize(subscribeRequest, new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.KebabCaseLower
			});
			Console.WriteLine(subscribeJson);

			await clientWebSocket.SendAsync(Encoding.UTF8.GetBytes(subscribeJson), WebSocketMessageType.Text, true, ct);

			var buffer = new byte[32 * 1024];
			var sb = new StringBuilder();

			while (!ct.IsCancellationRequested && clientWebSocket.State == WebSocketState.Open)
			{
				sb.Clear();
				WebSocketReceiveResult result;

				do
				{
					result = await clientWebSocket.ReceiveAsync(new ArraySegment<byte>(buffer), ct);

					if (result.MessageType == WebSocketMessageType.Close)
					{
						await clientWebSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", ct);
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

