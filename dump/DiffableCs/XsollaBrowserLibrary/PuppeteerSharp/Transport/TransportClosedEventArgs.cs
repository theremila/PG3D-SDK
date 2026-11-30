namespace PuppeteerSharp.Transport;

internal class TransportClosedEventArgs : EventArgs
{
	[CompilerGenerated]
	private string <CloseReason>k__BackingField; //Field offset: 0x10

	public string CloseReason
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TransportClosedEventArgs(string closeReason) { }

	[CompilerGenerated]
	public string get_CloseReason() { }

	[CompilerGenerated]
	public void set_CloseReason(string value) { }

}
