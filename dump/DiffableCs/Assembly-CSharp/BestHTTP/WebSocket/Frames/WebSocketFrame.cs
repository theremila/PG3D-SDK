namespace BestHTTP.WebSocket.Frames;

public sealed class WebSocketFrame
{
	public static readonly Byte[] NoData; //Field offset: 0x0
	[CompilerGenerated]
	private WebSocketFrameTypes <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsFinal>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private byte <Header>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private Byte[] <Data>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <UseExtensions>k__BackingField; //Field offset: 0x20

	public private Byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private byte Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsFinal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private WebSocketFrameTypes Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool UseExtensions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static WebSocketFrame() { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, Byte[] data, ulong pos, ulong length, bool isFinal, bool useExtensions) { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, Byte[] data, bool isFinal, bool useExtensions) { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, Byte[] data, bool useExtensions) { }

	public WebSocketFrame(WebSocket webSocket, WebSocketFrameTypes type, Byte[] data) { }

	public WebSocketFrame[] Fragment(ushort maxFragmentSize) { }

	public Byte[] Get() { }

	[CompilerGenerated]
	public Byte[] get_Data() { }

	[CompilerGenerated]
	public byte get_Header() { }

	[CompilerGenerated]
	public bool get_IsFinal() { }

	[CompilerGenerated]
	public WebSocketFrameTypes get_Type() { }

	[CompilerGenerated]
	public bool get_UseExtensions() { }

	[CompilerGenerated]
	private void set_Data(Byte[] value) { }

	[CompilerGenerated]
	private void set_Header(byte value) { }

	[CompilerGenerated]
	private void set_IsFinal(bool value) { }

	[CompilerGenerated]
	private void set_Type(WebSocketFrameTypes value) { }

	[CompilerGenerated]
	private void set_UseExtensions(bool value) { }

}
