namespace PuppeteerSharp;

internal class PuppeteerException : Exception
{

	public PuppeteerException() { }

	public PuppeteerException(string message) { }

	public PuppeteerException(string message, Exception innerException) { }

	protected PuppeteerException(SerializationInfo info, StreamingContext context) { }

	internal static string RewriteErrorMeesage(string message) { }

}
