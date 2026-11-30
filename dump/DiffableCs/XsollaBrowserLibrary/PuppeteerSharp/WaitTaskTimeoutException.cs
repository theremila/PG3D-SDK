namespace PuppeteerSharp;

internal class WaitTaskTimeoutException : PuppeteerException
{
	[CompilerGenerated]
	private readonly int <Timeout>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly string <ElementType>k__BackingField; //Field offset: 0x98

	public WaitTaskTimeoutException() { }

	public WaitTaskTimeoutException(int timeout, string elementType) { }

	protected WaitTaskTimeoutException(SerializationInfo info, StreamingContext context) { }

}
