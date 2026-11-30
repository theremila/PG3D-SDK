namespace PuppeteerSharp;

internal class NavigationException : PuppeteerException
{
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x90

	public virtual string Message
	{
		 get { } //Length: 105
	}

	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NavigationException() { }

	public NavigationException(string message, string url) { }

	public NavigationException(string message, Exception innerException) { }

	protected NavigationException(SerializationInfo info, StreamingContext context) { }

	public virtual string get_Message() { }

	[CompilerGenerated]
	public string get_Url() { }

}
