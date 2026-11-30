namespace BestHTTP.WebSocket.Frames;

public sealed class WebSocketFrameReader
{
	[CompilerGenerated]
	private byte <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsFinal>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private WebSocketFrameTypes <Type>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private bool <HasMask>k__BackingField; //Field offset: 0x13
	[CompilerGenerated]
	private ulong <Length>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Byte[] <Mask>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Byte[] <Data>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <DataAsText>k__BackingField; //Field offset: 0x30

	public private Byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string DataAsText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool HasMask
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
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

	public private ulong Length
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Byte[] Mask
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private WebSocketFrameTypes Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public WebSocketFrameReader() { }

	public void Assemble(List<WebSocketFrameReader> fragments) { }

	public void DecodeWithExtensions(WebSocket webSocket) { }

	[CompilerGenerated]
	public Byte[] get_Data() { }

	[CompilerGenerated]
	public string get_DataAsText() { }

	[CompilerGenerated]
	public bool get_HasMask() { }

	[CompilerGenerated]
	public byte get_Header() { }

	[CompilerGenerated]
	public bool get_IsFinal() { }

	[CompilerGenerated]
	public ulong get_Length() { }

	[CompilerGenerated]
	public Byte[] get_Mask() { }

	[CompilerGenerated]
	public WebSocketFrameTypes get_Type() { }

	internal void Read(Stream stream) { }

	private byte ReadByte(Stream stream) { }

	[CompilerGenerated]
	private void set_Data(Byte[] value) { }

	[CompilerGenerated]
	private void set_DataAsText(string value) { }

	[CompilerGenerated]
	private void set_HasMask(bool value) { }

	[CompilerGenerated]
	private void set_Header(byte value) { }

	[CompilerGenerated]
	private void set_IsFinal(bool value) { }

	[CompilerGenerated]
	private void set_Length(ulong value) { }

	[CompilerGenerated]
	private void set_Mask(Byte[] value) { }

	[CompilerGenerated]
	private void set_Type(WebSocketFrameTypes value) { }

}
