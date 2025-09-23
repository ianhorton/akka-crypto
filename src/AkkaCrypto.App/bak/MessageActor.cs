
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
