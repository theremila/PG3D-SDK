namespace BestHTTP.WebSocket.Extensions;

public sealed class PerMessageCompression : IExtension
{
	private static readonly Byte[] Trailer; //Field offset: 0x0
	[CompilerGenerated]
	private bool <ClientNoContextTakeover>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <ServerNoContextTakeover>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private int <ClientMaxWindowBits>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <ServerMaxWindowBits>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CompressionLevel <Level>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <MinimumDataLegthToCompress>k__BackingField; //Field offset: 0x20
	private MemoryStream compressorOutputStream; //Field offset: 0x28
	private DeflateStream compressorDeflateStream; //Field offset: 0x30
	private MemoryStream decompressorInputStream; //Field offset: 0x38
	private MemoryStream decompressorOutputStream; //Field offset: 0x40
	private DeflateStream decompressorDeflateStream; //Field offset: 0x48
	private Byte[] copyBuffer; //Field offset: 0x50

	public private int ClientMaxWindowBits
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool ClientNoContextTakeover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private CompressionLevel Level
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int MinimumDataLegthToCompress
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private int ServerMaxWindowBits
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool ServerNoContextTakeover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static PerMessageCompression() { }

	public PerMessageCompression(CompressionLevel level, bool clientNoContextTakeover, bool serverNoContextTakeover, int desiredClientMaxWindowBits, int desiredServerMaxWindowBits, int minDatalengthToCompress) { }

	public PerMessageCompression() { }

	public override void AddNegotiation(HTTPRequest request) { }

	private Byte[] Compress(Byte[] data) { }

	public override Byte[] Decode(byte header, Byte[] data) { }

	private Byte[] Decompress(Byte[] data) { }

	public override Byte[] Encode(WebSocketFrame writer) { }

	[CompilerGenerated]
	public int get_ClientMaxWindowBits() { }

	[CompilerGenerated]
	public bool get_ClientNoContextTakeover() { }

	[CompilerGenerated]
	public CompressionLevel get_Level() { }

	[CompilerGenerated]
	public int get_MinimumDataLegthToCompress() { }

	[CompilerGenerated]
	public int get_ServerMaxWindowBits() { }

	[CompilerGenerated]
	public bool get_ServerNoContextTakeover() { }

	public override byte GetFrameHeader(WebSocketFrame writer, byte inFlag) { }

	public override bool ParseNegotiation(WebSocketResponse resp) { }

	[CompilerGenerated]
	private void set_ClientMaxWindowBits(int value) { }

	[CompilerGenerated]
	private void set_ClientNoContextTakeover(bool value) { }

	[CompilerGenerated]
	private void set_Level(CompressionLevel value) { }

	[CompilerGenerated]
	public void set_MinimumDataLegthToCompress(int value) { }

	[CompilerGenerated]
	private void set_ServerMaxWindowBits(int value) { }

	[CompilerGenerated]
	private void set_ServerNoContextTakeover(bool value) { }

}
