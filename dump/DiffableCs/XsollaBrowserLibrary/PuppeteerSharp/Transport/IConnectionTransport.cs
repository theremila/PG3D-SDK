namespace PuppeteerSharp.Transport;

internal interface IConnectionTransport : IDisposable
{

	public event EventHandler<TransportClosedEventArgs> Closed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<MessageReceivedEventArgs> MessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Closed(EventHandler<TransportClosedEventArgs> value) { }

	[CompilerGenerated]
	public void add_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_Closed(EventHandler<TransportClosedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	public Task SendAsync(string message) { }

	public void StopReading() { }

}
