namespace PuppeteerSharp;

internal class ProcessException : ChromiumProcessException
{

	public ProcessException() { }

	public ProcessException(string message) { }

	public ProcessException(string message, Exception innerException) { }

	protected ProcessException(SerializationInfo info, StreamingContext context) { }

}
