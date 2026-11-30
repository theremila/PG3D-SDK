namespace BestHTTP;

public class HTTPResponse : IDisposable
{
	internal const byte CR; //Field offset: 0x0
	public const int MinBufferSize; //Field offset: 0x0
	private const int MinLengthToDecompress; //Field offset: 0x0
	internal const byte LF; //Field offset: 0x0
	[CompilerGenerated]
	private int <VersionMajor>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <VersionMinor>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <StatusCode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsStreamed>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsStreamingFinished>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <IsFromCache>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private HTTPCacheFileInfo <CacheFileInfo>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsCacheOnly>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Dictionary<String, List`1<String>> <Headers>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Byte[] <Data>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsUpgraded>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private List<Cookie> <Cookies>k__BackingField; //Field offset: 0x58
	protected string dataAsText; //Field offset: 0x60
	protected Texture2D texture; //Field offset: 0x68
	[CompilerGenerated]
	private bool <IsClosedManually>k__BackingField; //Field offset: 0x70
	internal HTTPRequest baseRequest; //Field offset: 0x78
	protected Stream Stream; //Field offset: 0x80
	protected List<Byte[]> streamedFragments; //Field offset: 0x88
	protected object SyncRoot; //Field offset: 0x90
	protected Byte[] fragmentBuffer; //Field offset: 0x98
	protected int fragmentBufferDataLength; //Field offset: 0xA0
	protected Stream cacheStream; //Field offset: 0xA8
	protected int allFragmentSize; //Field offset: 0xB0
	private MemoryStream decompressorInputStream; //Field offset: 0xB8
	private MemoryStream decompressorOutputStream; //Field offset: 0xC0
	private GZipStream decompressorGZipStream; //Field offset: 0xC8
	private Byte[] copyBuffer; //Field offset: 0xD0

	public internal HTTPCacheFileInfo CacheFileInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal List<Cookie> Cookies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal Byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string DataAsText
	{
		 get { } //Length: 167
	}

	public Texture2D DataAsTexture2D
	{
		 get { } //Length: 213
	}

	public Dictionary<String, List`1<String>> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private bool IsCacheOnly
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsClosedManually
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public internal bool IsFromCache
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool IsStreamed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public internal bool IsStreamingFinished
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool IsSuccess
	{
		 get { } //Length: 32
	}

	public bool IsUpgraded
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int VersionMajor
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int VersionMinor
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public HTTPResponse(HTTPRequest request, Stream stream, bool isStreamed, bool isFromCache) { }

	protected void AddHeader(string name, string value) { }

	protected void AddStreamedFragment(Byte[] buffer) { }

	protected void BeginReceiveStreamFragments() { }

	protected Byte[] DecodeStream(MemoryStream streamToDecode) { }

	private Byte[] Decompress(Byte[] data, int offset, int count, bool forceDecompress = false) { }

	public override void Dispose() { }

	protected void FeedStreamFragment(Byte[] buffer, int pos, int length) { }

	internal void FinishStreaming() { }

	protected void FlushRemainingFragmentBuffer() { }

	[CompilerGenerated]
	public HTTPCacheFileInfo get_CacheFileInfo() { }

	[CompilerGenerated]
	public List<Cookie> get_Cookies() { }

	[CompilerGenerated]
	public Byte[] get_Data() { }

	public string get_DataAsText() { }

	public Texture2D get_DataAsTexture2D() { }

	[CompilerGenerated]
	public Dictionary<String, List`1<String>> get_Headers() { }

	[CompilerGenerated]
	public bool get_IsCacheOnly() { }

	[CompilerGenerated]
	public bool get_IsClosedManually() { }

	[CompilerGenerated]
	public bool get_IsFromCache() { }

	[CompilerGenerated]
	public bool get_IsStreamed() { }

	[CompilerGenerated]
	public bool get_IsStreamingFinished() { }

	public bool get_IsSuccess() { }

	[CompilerGenerated]
	public bool get_IsUpgraded() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public int get_StatusCode() { }

	[CompilerGenerated]
	public int get_VersionMajor() { }

	[CompilerGenerated]
	public int get_VersionMinor() { }

	public string GetFirstHeaderValue(string name) { }

	public List<String> GetHeaderValues(string name) { }

	public HTTPRange GetRange() { }

	public List<Byte[]> GetStreamedFragments() { }

	private bool HasFragmentsInQueue() { }

	public bool HasHeader(string headerName) { }

	public bool HasHeaderWithValue(string headerName, string value) { }

	internal bool HasStreamedFragments() { }

	public static string NoTrimReadTo(Stream stream, byte blocker1, byte blocker2) { }

	protected void ReadChunked(Stream stream) { }

	protected int ReadChunkLength(Stream stream) { }

	protected void ReadHeaders(Stream stream) { }

	protected bool ReadPayload(int forceReadRawContentLength) { }

	internal void ReadRaw(Stream stream, long contentLength) { }

	public static string ReadTo(Stream stream, byte blocker) { }

	public static string ReadTo(Stream stream, byte blocker1, byte blocker2) { }

	protected void ReadUnknownSize(Stream stream) { }

	public override bool Receive(int forceReadRawContentLength = -1, bool readPayloadData = true) { }

	[CompilerGenerated]
	internal void set_CacheFileInfo(HTTPCacheFileInfo value) { }

	[CompilerGenerated]
	internal void set_Cookies(List<Cookie> value) { }

	[CompilerGenerated]
	internal void set_Data(Byte[] value) { }

	[CompilerGenerated]
	protected void set_Headers(Dictionary<String, List`1<String>> value) { }

	[CompilerGenerated]
	private void set_IsCacheOnly(bool value) { }

	[CompilerGenerated]
	protected void set_IsClosedManually(bool value) { }

	[CompilerGenerated]
	internal void set_IsFromCache(bool value) { }

	[CompilerGenerated]
	protected void set_IsStreamed(bool value) { }

	[CompilerGenerated]
	internal void set_IsStreamingFinished(bool value) { }

	[CompilerGenerated]
	protected void set_IsUpgraded(bool value) { }

	[CompilerGenerated]
	protected void set_Message(string value) { }

	[CompilerGenerated]
	protected void set_StatusCode(int value) { }

	[CompilerGenerated]
	protected void set_VersionMajor(int value) { }

	[CompilerGenerated]
	protected void set_VersionMinor(int value) { }

	private void VerboseLogging(string str) { }

	protected void WaitWhileHasFragments() { }

}
