namespace System.Net.Configuration;

public sealed class HttpListenerTimeoutsElement : ConfigurationElement
{

	public TimeSpan DrainEntityBody
	{
		 get { } //Length: 44
	}

	public TimeSpan EntityBody
	{
		 get { } //Length: 44
	}

	public TimeSpan HeaderWait
	{
		 get { } //Length: 44
	}

	public TimeSpan IdleConnection
	{
		 get { } //Length: 44
	}

	public long MinSendBytesPerSecond
	{
		 get { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public TimeSpan RequestQueue
	{
		 get { } //Length: 44
	}

	public HttpListenerTimeoutsElement() { }

	public TimeSpan get_DrainEntityBody() { }

	public TimeSpan get_EntityBody() { }

	public TimeSpan get_HeaderWait() { }

	public TimeSpan get_IdleConnection() { }

	public long get_MinSendBytesPerSecond() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public TimeSpan get_RequestQueue() { }

}
