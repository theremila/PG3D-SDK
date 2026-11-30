namespace BestHTTP.SocketIO.Events;

internal sealed class EventDescriptor
{
	[CompilerGenerated]
	private List<SocketIOCallback> <Callbacks>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <OnlyOnce>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <AutoDecodePayload>k__BackingField; //Field offset: 0x19
	private SocketIOCallback[] CallbackArray; //Field offset: 0x20

	public private bool AutoDecodePayload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private List<SocketIOCallback> Callbacks
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool OnlyOnce
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public EventDescriptor(bool onlyOnce, bool autoDecodePayload, SocketIOCallback callback) { }

	public void Call(Socket socket, Packet packet, Object[] args) { }

	[CompilerGenerated]
	public bool get_AutoDecodePayload() { }

	[CompilerGenerated]
	public List<SocketIOCallback> get_Callbacks() { }

	[CompilerGenerated]
	public bool get_OnlyOnce() { }

	[CompilerGenerated]
	private void set_AutoDecodePayload(bool value) { }

	[CompilerGenerated]
	private void set_Callbacks(List<SocketIOCallback> value) { }

	[CompilerGenerated]
	private void set_OnlyOnce(bool value) { }

}
