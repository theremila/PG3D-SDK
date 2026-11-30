namespace PuppeteerSharp;

[Obsolete("ProcessException will be thrown")]
internal class ChromiumProcessException : PuppeteerException
{

	public ChromiumProcessException() { }

	public ChromiumProcessException(string message) { }

	public ChromiumProcessException(string message, Exception innerException) { }

	protected ChromiumProcessException(SerializationInfo info, StreamingContext context) { }

}
