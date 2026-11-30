namespace BestHTTP.SocketIO.Events;

internal sealed class EventTable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public bool onlyOnce; //Field offset: 0x10
		public bool autoDecodePayload; //Field offset: 0x11

		public <>c__DisplayClass6_0() { }

		internal bool <Register>b__0(EventDescriptor d) { }

	}

	[CompilerGenerated]
	private Socket <Socket>k__BackingField; //Field offset: 0x10
	private Dictionary<String, List`1<EventDescriptor>> Table; //Field offset: 0x18

	private Socket Socket
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public EventTable(Socket socket) { }

	public void Call(string eventName, Packet packet, Object[] args) { }

	public void Call(Packet packet) { }

	public void Clear() { }

	[CompilerGenerated]
	private Socket get_Socket() { }

	private bool HasSubsciber(string eventName) { }

	public void Register(string eventName, SocketIOCallback callback, bool onlyOnce, bool autoDecodePayload) { }

	[CompilerGenerated]
	private void set_Socket(Socket value) { }

	private bool ShouldDecodePayload(string eventName) { }

	public void Unregister(string eventName) { }

	public void Unregister(string eventName, SocketIOCallback callback) { }

}
