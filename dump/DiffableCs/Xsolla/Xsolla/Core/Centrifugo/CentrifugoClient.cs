namespace Xsolla.Core.Centrifugo;

internal class CentrifugoClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public CentrifugoClient <>4__this; //Field offset: 0x10
		public MessageEventArgs e; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal void <OnSocketMessage>b__0() { }

		internal void <OnSocketMessage>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public CentrifugoClient <>4__this; //Field offset: 0x10
		public ErrorEventArgs e; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal void <OnSocketError>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public CentrifugoClient <>4__this; //Field offset: 0x10
		public CloseEventArgs e; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <OnSocketClose>b__0() { }

	}

	private const string PingMessage; //Field offset: 0x0
	private const string PongMessage; //Field offset: 0x0
	private readonly WebSocket WebSocket; //Field offset: 0x10
	private readonly MainThreadExecutor MainThreadMainThreadExecutor; //Field offset: 0x18
	private readonly bool IsLog; //Field offset: 0x20
	private readonly bool IsLogPing; //Field offset: 0x21
	[CompilerGenerated]
	private Action Opened; //Field offset: 0x28
	[CompilerGenerated]
	private Action<String> MessageReceived; //Field offset: 0x30
	[CompilerGenerated]
	private Action<String, Exception> Error; //Field offset: 0x38
	[CompilerGenerated]
	private Action<String> Closed; //Field offset: 0x40

	public event Action<String> Closed
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<String, Exception> Error
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<String> MessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action Opened
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool IsAlive
	{
		 get { } //Length: 29
	}

	public CentrifugoClient(string url, MainThreadExecutor mainThreadExecutor) { }

	[CompilerGenerated]
	private void <OnSocketOpen>b__24_0() { }

	[CompilerGenerated]
	public void add_Closed(Action<String> value) { }

	[CompilerGenerated]
	public void add_Error(Action<String, Exception> value) { }

	[CompilerGenerated]
	public void add_MessageReceived(Action<String> value) { }

	[CompilerGenerated]
	public void add_Opened(Action value) { }

	public void Connect() { }

	public void Disconnect() { }

	public bool get_IsAlive() { }

	private void Log(string message) { }

	private void OnSocketClose(object _, CloseEventArgs e) { }

	private void OnSocketError(object _, ErrorEventArgs e) { }

	private void OnSocketMessage(object _, MessageEventArgs e) { }

	private void OnSocketOpen(object sender, EventArgs _) { }

	[CompilerGenerated]
	public void remove_Closed(Action<String> value) { }

	[CompilerGenerated]
	public void remove_Error(Action<String, Exception> value) { }

	[CompilerGenerated]
	public void remove_MessageReceived(Action<String> value) { }

	[CompilerGenerated]
	public void remove_Opened(Action value) { }

	public void Send(object data) { }

}
