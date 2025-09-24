namespace AkkaCrypto.App;

public abstract class MessageHandlerActorBase : ReceiveActor
{
	public MessageHandlerActorBase()
	{
		Receive<string>(message =>
		{
			//Console.WriteLine($"Received: {message}");
			//Console.WriteLine(message);
			// Process your message here
			ProcessMessage(message);
		});
	}

	protected abstract void ProcessMessage(string message);
}