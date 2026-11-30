namespace BestHTTP.ServerSentEvents;

public sealed class EventSourceResponse : HTTPResponse, IProtocol
{
	[CompilerGenerated]
	private bool <IsClosed>k__BackingField; //Field offset: 0xD8
	public Action<EventSourceResponse, Message> OnMessage; //Field offset: 0xE0
	public Action<EventSourceResponse> OnClosed; //Field offset: 0xE8
	private object FrameLock; //Field offset: 0xF0
	private Byte[] LineBuffer; //Field offset: 0xF8
	private int LineBufferPos; //Field offset: 0x100
	private Message CurrentMessage; //Field offset: 0x108
	private List<Message> CompletedMessages; //Field offset: 0x110

	public private override bool IsClosed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public EventSourceResponse(HTTPRequest request, Stream stream, bool isStreamed, bool isFromCache) { }

	private override void BestHTTP.IProtocol.HandleEvents() { }

	public void FeedData(Byte[] buffer, int count) { }

	[CompilerGenerated]
	public override bool get_IsClosed() { }

	private void ParseLine(Byte[] buffer, int count) { }

	private void ReadChunked(Stream stream) { }

	private void ReadRaw(Stream stream, long contentLength) { }

	public virtual bool Receive(int forceReadRawContentLength = -1, bool readPayloadData = true) { }

	private void ReceiveThreadFunc(object param) { }

	[CompilerGenerated]
	private void set_IsClosed(bool value) { }

	internal void StartReceive() { }

}
