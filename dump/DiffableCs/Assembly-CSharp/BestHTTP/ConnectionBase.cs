namespace BestHTTP;

internal abstract class ConnectionBase : IDisposable
{
	[CompilerGenerated]
	private string <ServerAddress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HTTPConnectionStates <State>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private HTTPRequest <CurrentRequest>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private DateTime <StartTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DateTime <TimedOutStart>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private HTTPProxy <Proxy>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Uri <LastProcessedUri>k__BackingField; //Field offset: 0x40
	protected DateTime LastProcessTime; //Field offset: 0x48
	protected HTTPConnectionRecycledDelegate OnConnectionRecycled; //Field offset: 0x50
	private bool IsThreaded; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsDisposed>k__BackingField; //Field offset: 0x59

	public HTTPRequest CurrentRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool HasProxy
	{
		 get { } //Length: 9
	}

	public bool IsActive
	{
		 get { } //Length: 17
	}

	protected private bool IsDisposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsFree
	{
		 get { } //Length: 17
	}

	public override bool IsRemovable
	{
		 get { } //Length: 265
	}

	public Uri LastProcessedUri
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected HTTPProxy Proxy
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public HTTPConnectionStates State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DateTime TimedOutStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ConnectionBase(string serverAddress, bool threaded) { }

	public ConnectionBase(string serverAddress) { }

	internal abstract void Abort(HTTPConnectionStates hTTPConnectionStates) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public HTTPRequest get_CurrentRequest() { }

	public bool get_HasProxy() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	protected bool get_IsDisposed() { }

	public bool get_IsFree() { }

	public override bool get_IsRemovable() { }

	[CompilerGenerated]
	public Uri get_LastProcessedUri() { }

	[CompilerGenerated]
	protected HTTPProxy get_Proxy() { }

	[CompilerGenerated]
	public string get_ServerAddress() { }

	[CompilerGenerated]
	public DateTime get_StartTime() { }

	[CompilerGenerated]
	public HTTPConnectionStates get_State() { }

	[CompilerGenerated]
	public DateTime get_TimedOutStart() { }

	internal void HandleCallback() { }

	internal void HandleProgressCallback() { }

	internal void Process(HTTPRequest request) { }

	internal void Recycle(HTTPConnectionRecycledDelegate onConnectionRecycled) { }

	protected void RecycleNow() { }

	[CompilerGenerated]
	protected void set_CurrentRequest(HTTPRequest value) { }

	[CompilerGenerated]
	private void set_IsDisposed(bool value) { }

	[CompilerGenerated]
	protected void set_LastProcessedUri(Uri value) { }

	[CompilerGenerated]
	protected void set_Proxy(HTTPProxy value) { }

	[CompilerGenerated]
	protected void set_ServerAddress(string value) { }

	[CompilerGenerated]
	protected void set_StartTime(DateTime value) { }

	[CompilerGenerated]
	protected void set_State(HTTPConnectionStates value) { }

	[CompilerGenerated]
	protected void set_TimedOutStart(DateTime value) { }

	protected override void ThreadFunc(object param) { }

}
