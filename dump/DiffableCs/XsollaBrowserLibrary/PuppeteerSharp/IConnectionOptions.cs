namespace PuppeteerSharp;

internal interface IConnectionOptions
{

	public bool EnqueueAsyncMessages
	{
		 get { } //Length: 0
	}

	public bool EnqueueTransportMessages
	{
		 get { } //Length: 0
	}

	public int SlowMo
	{
		 get { } //Length: 0
	}

	[Obsolete("Use TransportFactory instead")]
	public IConnectionTransport Transport
	{
		 get { } //Length: 0
	}

	public TransportFactory TransportFactory
	{
		 get { } //Length: 0
	}

	public WebSocketFactory WebSocketFactory
	{
		 get { } //Length: 0
	}

	public bool get_EnqueueAsyncMessages() { }

	public bool get_EnqueueTransportMessages() { }

	public int get_SlowMo() { }

	public IConnectionTransport get_Transport() { }

	public TransportFactory get_TransportFactory() { }

	public WebSocketFactory get_WebSocketFactory() { }

}
