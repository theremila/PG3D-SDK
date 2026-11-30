namespace PuppeteerSharp;

internal class MessageException : PuppeteerException
{

	public MessageException() { }

	public MessageException(string message, Exception innerException) { }

	internal MessageException(MessageTask callback, ConnectionError error) { }

	protected MessageException(SerializationInfo info, StreamingContext context) { }

	internal static string GetCallbackMessage(MessageTask callback, ConnectionError connectionError) { }

}
