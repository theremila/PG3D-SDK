namespace BestHTTP.ServerSentEvents;

public class EventSource : IHeartbeat
{
	[CompilerGenerated]
	private Uri <Uri>k__BackingField; //Field offset: 0x10
	private States _state; //Field offset: 0x18
	[CompilerGenerated]
	private TimeSpan <ReconnectionTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <LastEventId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private HTTPRequest <InternalRequest>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private OnGeneralEventDelegate OnOpen; //Field offset: 0x38
	[CompilerGenerated]
	private OnMessageDelegate OnMessage; //Field offset: 0x40
	[CompilerGenerated]
	private OnErrorDelegate OnError; //Field offset: 0x48
	[CompilerGenerated]
	private OnRetryDelegate OnRetry; //Field offset: 0x50
	[CompilerGenerated]
	private OnGeneralEventDelegate OnClosed; //Field offset: 0x58
	[CompilerGenerated]
	private OnStateChangedDelegate OnStateChanged; //Field offset: 0x60
	private Dictionary<String, OnEventDelegate> EventTable; //Field offset: 0x68
	private byte RetryCount; //Field offset: 0x70
	private DateTime RetryCalled; //Field offset: 0x78

	public event OnGeneralEventDelegate OnClosed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event OnErrorDelegate OnError
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event OnMessageDelegate OnMessage
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event OnGeneralEventDelegate OnOpen
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event OnRetryDelegate OnRetry
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event OnStateChangedDelegate OnStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public private HTTPRequest InternalRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string LastEventId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TimeSpan ReconnectionTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public private States State
	{
		 get { } //Length: 4
		private set { } //Length: 223
	}

	public private Uri Uri
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public EventSource(Uri uri) { }

	[CompilerGenerated]
	public void add_OnClosed(OnGeneralEventDelegate value) { }

	[CompilerGenerated]
	public void add_OnError(OnErrorDelegate value) { }

	[CompilerGenerated]
	public void add_OnMessage(OnMessageDelegate value) { }

	[CompilerGenerated]
	public void add_OnOpen(OnGeneralEventDelegate value) { }

	[CompilerGenerated]
	public void add_OnRetry(OnRetryDelegate value) { }

	[CompilerGenerated]
	public void add_OnStateChanged(OnStateChangedDelegate value) { }

	private override void BestHTTP.Extensions.IHeartbeat.OnHeartbeatUpdate(TimeSpan dif) { }

	private void CallOnError(string error, string msg) { }

	private bool CallOnRetry() { }

	public void Close() { }

	[CompilerGenerated]
	public HTTPRequest get_InternalRequest() { }

	[CompilerGenerated]
	public string get_LastEventId() { }

	[CompilerGenerated]
	public TimeSpan get_ReconnectionTime() { }

	public States get_State() { }

	[CompilerGenerated]
	public Uri get_Uri() { }

	public void Off(string eventName) { }

	public void On(string eventName, OnEventDelegate action) { }

	private void OnMessageReceived(EventSourceResponse resp, Message message) { }

	private void OnRequestFinished(HTTPRequest req, HTTPResponse resp) { }

	private void OnUpgraded(HTTPRequest originalRequest, HTTPResponse response) { }

	public void Open() { }

	[CompilerGenerated]
	public void remove_OnClosed(OnGeneralEventDelegate value) { }

	[CompilerGenerated]
	public void remove_OnError(OnErrorDelegate value) { }

	[CompilerGenerated]
	public void remove_OnMessage(OnMessageDelegate value) { }

	[CompilerGenerated]
	public void remove_OnOpen(OnGeneralEventDelegate value) { }

	[CompilerGenerated]
	public void remove_OnRetry(OnRetryDelegate value) { }

	[CompilerGenerated]
	public void remove_OnStateChanged(OnStateChangedDelegate value) { }

	private void Retry() { }

	[CompilerGenerated]
	private void set_InternalRequest(HTTPRequest value) { }

	[CompilerGenerated]
	private void set_LastEventId(string value) { }

	[CompilerGenerated]
	public void set_ReconnectionTime(TimeSpan value) { }

	private void set_State(States value) { }

	[CompilerGenerated]
	private void set_Uri(Uri value) { }

	private void SetClosed(string msg) { }

}
