namespace BestHTTP;

public sealed class HTTPRequest : IEnumerator, IEnumerator<HTTPRequest>, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass237_0
	{
		public Cookie customCookie; //Field offset: 0x10

		public <>c__DisplayClass237_0() { }

		internal bool <EnumerateHeaders>b__0(Cookie c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass238_0
	{
		public HTTPRequest <>4__this; //Field offset: 0x10
		public Stream stream; //Field offset: 0x18

		public <>c__DisplayClass238_0() { }

		internal void <SendHeaders>b__0(string header, List<String> values) { }

	}

	public static readonly Byte[] EOL; //Field offset: 0x0
	public static readonly String[] MethodNames; //Field offset: 0x8
	public static int UploadChunkSize; //Field offset: 0x10
	[CompilerGenerated]
	private Uri <Uri>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HTTPMethods <MethodType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Byte[] <RawData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Stream <UploadStream>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <DisposeUploadStream>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <UseUploadStreamLength>k__BackingField; //Field offset: 0x31
	public OnUploadProgressDelegate OnUploadProgress; //Field offset: 0x38
	[CompilerGenerated]
	private int <MaxFragmentQueueLength>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private OnRequestFinishedDelegate <Callback>k__BackingField; //Field offset: 0x48
	public OnDownloadProgressDelegate OnProgress; //Field offset: 0x50
	public OnRequestFinishedDelegate OnUpgraded; //Field offset: 0x58
	[CompilerGenerated]
	private bool <DisableRetry>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <IsRedirected>k__BackingField; //Field offset: 0x61
	[CompilerGenerated]
	private Uri <RedirectUri>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private HTTPResponse <Response>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private HTTPResponse <ProxyResponse>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Exception <Exception>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private object <Tag>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Credentials <Credentials>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private HTTPProxy <Proxy>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private int <MaxRedirects>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <UseAlternateSSL>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private bool <IsCookiesEnabled>k__BackingField; //Field offset: 0xA5
	private List<Cookie> customCookies; //Field offset: 0xA8
	[CompilerGenerated]
	private HTTPFormUsage <FormUsage>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private HTTPRequestStates <State>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private int <RedirectCount>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Func<HTTPRequest, X509Certificate, X509Chain, Boolean> CustomCertificationValidator; //Field offset: 0xC0
	[CompilerGenerated]
	private TimeSpan <ConnectTimeout>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private TimeSpan <Timeout>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private bool <EnableTimoutForStreaming>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private bool <EnableSafeReadOnUnknownContentLength>k__BackingField; //Field offset: 0xD9
	[CompilerGenerated]
	private int <Priority>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private ICertificateVerifyer <CustomCertificateVerifyer>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private IClientCredentialsProvider <CustomClientCredentialsProvider>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private List<String> <CustomTLSServerNameList>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private SupportedProtocols <ProtocolHandler>k__BackingField; //Field offset: 0xF8
	private OnBeforeRedirectionDelegate onBeforeRedirection; //Field offset: 0x100
	private OnBeforeHeaderSendDelegate _onBeforeHeaderSend; //Field offset: 0x108
	[CompilerGenerated]
	private bool <TryToMinimizeTCPLatency>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private long <Downloaded>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private long <DownloadLength>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private bool <DownloadProgressChanged>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private long <Uploaded>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private long <UploadLength>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private bool <UploadProgressChanged>k__BackingField; //Field offset: 0x140
	private bool isKeepAlive; //Field offset: 0x141
	private bool disableCache; //Field offset: 0x142
	private bool cacheOnly; //Field offset: 0x143
	private int streamFragmentSize; //Field offset: 0x144
	private bool useStreaming; //Field offset: 0x148
	[CompilerGenerated]
	private Dictionary<String, List`1<String>> <Headers>k__BackingField; //Field offset: 0x150
	private HTTPFormBase FieldCollector; //Field offset: 0x158
	private HTTPFormBase FormImpl; //Field offset: 0x160

	public event Func<HTTPRequest, X509Certificate, X509Chain, Boolean> CustomCertificationValidator
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public event OnBeforeHeaderSendDelegate OnBeforeHeaderSend
	{
		 add { } //Length: 171
		 remove { } //Length: 171
	}

	public event OnBeforeRedirectionDelegate OnBeforeRedirection
	{
		 add { } //Length: 171
		 remove { } //Length: 171
	}

	public bool CacheOnly
	{
		 get { } //Length: 8
		 set { } //Length: 106
	}

	public OnRequestFinishedDelegate Callback
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TimeSpan ConnectTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public List<Cookie> Cookies
	{
		 get { } //Length: 134
		 set { } //Length: 19
	}

	public Credentials Credentials
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public override object Current
	{
		 get { } //Length: 3
	}

	public Uri CurrentUri
	{
		 get { } //Length: 16
	}

	public ICertificateVerifyer CustomCertificateVerifyer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IClientCredentialsProvider CustomClientCredentialsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<String> CustomTLSServerNameList
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool DisableCache
	{
		 get { } //Length: 8
		 set { } //Length: 106
	}

	public bool DisableRetry
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool DisposeUploadStream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal long Downloaded
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal long DownloadLength
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal bool DownloadProgressChanged
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public bool EnableSafeReadOnUnknownContentLength
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool EnableTimoutForStreaming
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public internal Exception Exception
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
	}

	public HTTPFormUsage FormUsage
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool HasProxy
	{
		 get { } //Length: 12
	}

	private Dictionary<String, List`1<String>> Headers
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool IsCookiesEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsKeepAlive
	{
		 get { } //Length: 8
		 set { } //Length: 106
	}

	public internal bool IsRedirected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public int MaxFragmentQueueLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int MaxRedirects
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public HTTPMethods MethodType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Priority
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public SupportedProtocols ProtocolHandler
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public HTTPProxy Proxy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public internal HTTPResponse ProxyResponse
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public Byte[] RawData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public internal int RedirectCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public internal Uri RedirectUri
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal HTTPResponse Response
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal HTTPRequestStates State
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public int StreamFragmentSize
	{
		 get { } //Length: 7
		 set { } //Length: 177
	}

	private override HTTPRequest System.Collections.Generic.IEnumerator<BestHTTP.HTTPRequest>.Current
	{
		private get { } //Length: 4
	}

	public object Tag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public TimeSpan Timeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool TryToMinimizeTCPLatency
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal long Uploaded
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal long UploadLength
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal bool UploadProgressChanged
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public Stream UploadStream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal long UploadStreamLength
	{
		internal get { } //Length: 66
	}

	public private Uri Uri
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool UseAlternateSSL
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool UseStreaming
	{
		 get { } //Length: 8
		 set { } //Length: 106
	}

	public bool UseUploadStreamLength
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static HTTPRequest() { }

	public HTTPRequest(Uri uri, HTTPMethods methodType, bool isKeepAlive, bool disableCache, OnRequestFinishedDelegate callback) { }

	public HTTPRequest(Uri uri, HTTPMethods methodType, bool isKeepAlive, OnRequestFinishedDelegate callback) { }

	public HTTPRequest(Uri uri, HTTPMethods methodType, OnRequestFinishedDelegate callback) { }

	public HTTPRequest(Uri uri, HTTPMethods methodType) { }

	public HTTPRequest(Uri uri, bool isKeepAlive, OnRequestFinishedDelegate callback) { }

	public HTTPRequest(Uri uri, bool isKeepAlive, bool disableCache, OnRequestFinishedDelegate callback) { }

	public HTTPRequest(Uri uri) { }

	public HTTPRequest(Uri uri, OnRequestFinishedDelegate callback) { }

	public void Abort() { }

	[CompilerGenerated]
	public void add_CustomCertificationValidator(Func<HTTPRequest, X509Certificate, X509Chain, Boolean> value) { }

	public void add_OnBeforeHeaderSend(OnBeforeHeaderSendDelegate value) { }

	public void add_OnBeforeRedirection(OnBeforeRedirectionDelegate value) { }

	public void AddBinaryData(string fieldName, Byte[] content) { }

	public void AddBinaryData(string fieldName, Byte[] content, string fileName, string mimeType) { }

	public void AddBinaryData(string fieldName, Byte[] content, string fileName) { }

	public void AddField(string fieldName, string value, Encoding e) { }

	public void AddField(string fieldName, string value) { }

	public void AddHeader(string name, string value) { }

	internal void CallCallback() { }

	internal bool CallCustomCertificationValidator(X509Certificate cert, X509Chain chain) { }

	internal bool CallOnBeforeRedirection(Uri redirectUri) { }

	public void Clear() { }

	public void ClearForm() { }

	public override void Dispose() { }

	public string DumpHeaders() { }

	public void EnumerateHeaders(OnHeaderEnumerationDelegate callback) { }

	public void EnumerateHeaders(OnHeaderEnumerationDelegate callback, bool callBeforeSendCallback) { }

	internal void FinishStreaming() { }

	public bool get_CacheOnly() { }

	[CompilerGenerated]
	public OnRequestFinishedDelegate get_Callback() { }

	[CompilerGenerated]
	public TimeSpan get_ConnectTimeout() { }

	public List<Cookie> get_Cookies() { }

	[CompilerGenerated]
	public Credentials get_Credentials() { }

	public override object get_Current() { }

	public Uri get_CurrentUri() { }

	[CompilerGenerated]
	public ICertificateVerifyer get_CustomCertificateVerifyer() { }

	[CompilerGenerated]
	public IClientCredentialsProvider get_CustomClientCredentialsProvider() { }

	[CompilerGenerated]
	public List<String> get_CustomTLSServerNameList() { }

	public bool get_DisableCache() { }

	[CompilerGenerated]
	public bool get_DisableRetry() { }

	[CompilerGenerated]
	public bool get_DisposeUploadStream() { }

	[CompilerGenerated]
	internal long get_Downloaded() { }

	[CompilerGenerated]
	internal long get_DownloadLength() { }

	[CompilerGenerated]
	internal bool get_DownloadProgressChanged() { }

	[CompilerGenerated]
	public bool get_EnableSafeReadOnUnknownContentLength() { }

	[CompilerGenerated]
	public bool get_EnableTimoutForStreaming() { }

	[CompilerGenerated]
	public Exception get_Exception() { }

	[CompilerGenerated]
	public HTTPFormUsage get_FormUsage() { }

	public bool get_HasProxy() { }

	[CompilerGenerated]
	private Dictionary<String, List`1<String>> get_Headers() { }

	[CompilerGenerated]
	public bool get_IsCookiesEnabled() { }

	public bool get_IsKeepAlive() { }

	[CompilerGenerated]
	public bool get_IsRedirected() { }

	[CompilerGenerated]
	public int get_MaxFragmentQueueLength() { }

	[CompilerGenerated]
	public int get_MaxRedirects() { }

	[CompilerGenerated]
	public HTTPMethods get_MethodType() { }

	[CompilerGenerated]
	public int get_Priority() { }

	[CompilerGenerated]
	public SupportedProtocols get_ProtocolHandler() { }

	[CompilerGenerated]
	public HTTPProxy get_Proxy() { }

	[CompilerGenerated]
	public HTTPResponse get_ProxyResponse() { }

	[CompilerGenerated]
	public Byte[] get_RawData() { }

	[CompilerGenerated]
	public int get_RedirectCount() { }

	[CompilerGenerated]
	public Uri get_RedirectUri() { }

	[CompilerGenerated]
	public HTTPResponse get_Response() { }

	[CompilerGenerated]
	public HTTPRequestStates get_State() { }

	public int get_StreamFragmentSize() { }

	[CompilerGenerated]
	public object get_Tag() { }

	[CompilerGenerated]
	public TimeSpan get_Timeout() { }

	[CompilerGenerated]
	public bool get_TryToMinimizeTCPLatency() { }

	[CompilerGenerated]
	internal long get_Uploaded() { }

	[CompilerGenerated]
	internal long get_UploadLength() { }

	[CompilerGenerated]
	internal bool get_UploadProgressChanged() { }

	[CompilerGenerated]
	public Stream get_UploadStream() { }

	internal long get_UploadStreamLength() { }

	[CompilerGenerated]
	public Uri get_Uri() { }

	[CompilerGenerated]
	public bool get_UseAlternateSSL() { }

	public bool get_UseStreaming() { }

	[CompilerGenerated]
	public bool get_UseUploadStreamLength() { }

	public Byte[] GetEntityBody() { }

	public string GetFirstHeaderValue(string name) { }

	public List<HTTPFieldData> GetFormFields() { }

	public List<String> GetHeaderValues(string name) { }

	public bool HasHeader(string name) { }

	public override bool MoveNext() { }

	internal void Prepare() { }

	[CompilerGenerated]
	public void remove_CustomCertificationValidator(Func<HTTPRequest, X509Certificate, X509Chain, Boolean> value) { }

	public void remove_OnBeforeHeaderSend(OnBeforeHeaderSendDelegate value) { }

	public void remove_OnBeforeRedirection(OnBeforeRedirectionDelegate value) { }

	public bool RemoveHeader(string name) { }

	public void RemoveHeaders() { }

	public override void Reset() { }

	private HTTPFormBase SelectFormImplementation() { }

	public HTTPRequest Send() { }

	private void SendHeaders(Stream stream) { }

	internal void SendOutTo(Stream stream) { }

	public void set_CacheOnly(bool value) { }

	[CompilerGenerated]
	public void set_Callback(OnRequestFinishedDelegate value) { }

	[CompilerGenerated]
	public void set_ConnectTimeout(TimeSpan value) { }

	public void set_Cookies(List<Cookie> value) { }

	[CompilerGenerated]
	public void set_Credentials(Credentials value) { }

	[CompilerGenerated]
	public void set_CustomCertificateVerifyer(ICertificateVerifyer value) { }

	[CompilerGenerated]
	public void set_CustomClientCredentialsProvider(IClientCredentialsProvider value) { }

	[CompilerGenerated]
	public void set_CustomTLSServerNameList(List<String> value) { }

	public void set_DisableCache(bool value) { }

	[CompilerGenerated]
	public void set_DisableRetry(bool value) { }

	[CompilerGenerated]
	public void set_DisposeUploadStream(bool value) { }

	[CompilerGenerated]
	internal void set_Downloaded(long value) { }

	[CompilerGenerated]
	internal void set_DownloadLength(long value) { }

	[CompilerGenerated]
	internal void set_DownloadProgressChanged(bool value) { }

	[CompilerGenerated]
	public void set_EnableSafeReadOnUnknownContentLength(bool value) { }

	[CompilerGenerated]
	public void set_EnableTimoutForStreaming(bool value) { }

	[CompilerGenerated]
	internal void set_Exception(Exception value) { }

	[CompilerGenerated]
	public void set_FormUsage(HTTPFormUsage value) { }

	[CompilerGenerated]
	private void set_Headers(Dictionary<String, List`1<String>> value) { }

	[CompilerGenerated]
	public void set_IsCookiesEnabled(bool value) { }

	public void set_IsKeepAlive(bool value) { }

	[CompilerGenerated]
	internal void set_IsRedirected(bool value) { }

	[CompilerGenerated]
	public void set_MaxFragmentQueueLength(int value) { }

	[CompilerGenerated]
	public void set_MaxRedirects(int value) { }

	[CompilerGenerated]
	public void set_MethodType(HTTPMethods value) { }

	[CompilerGenerated]
	public void set_Priority(int value) { }

	[CompilerGenerated]
	public void set_ProtocolHandler(SupportedProtocols value) { }

	[CompilerGenerated]
	public void set_Proxy(HTTPProxy value) { }

	[CompilerGenerated]
	internal void set_ProxyResponse(HTTPResponse value) { }

	[CompilerGenerated]
	public void set_RawData(Byte[] value) { }

	[CompilerGenerated]
	internal void set_RedirectCount(int value) { }

	[CompilerGenerated]
	internal void set_RedirectUri(Uri value) { }

	[CompilerGenerated]
	internal void set_Response(HTTPResponse value) { }

	[CompilerGenerated]
	internal void set_State(HTTPRequestStates value) { }

	public void set_StreamFragmentSize(int value) { }

	[CompilerGenerated]
	public void set_Tag(object value) { }

	[CompilerGenerated]
	public void set_Timeout(TimeSpan value) { }

	[CompilerGenerated]
	public void set_TryToMinimizeTCPLatency(bool value) { }

	[CompilerGenerated]
	internal void set_Uploaded(long value) { }

	[CompilerGenerated]
	internal void set_UploadLength(long value) { }

	[CompilerGenerated]
	internal void set_UploadProgressChanged(bool value) { }

	[CompilerGenerated]
	public void set_UploadStream(Stream value) { }

	[CompilerGenerated]
	private void set_Uri(Uri value) { }

	[CompilerGenerated]
	public void set_UseAlternateSSL(bool value) { }

	public void set_UseStreaming(bool value) { }

	[CompilerGenerated]
	public void set_UseUploadStreamLength(bool value) { }

	public void SetFields(WWWForm wwwForm) { }

	public void SetForm(HTTPFormBase form) { }

	public void SetHeader(string name, string value) { }

	public void SetRangeHeader(int firstBytePos, int lastBytePos) { }

	public void SetRangeHeader(int firstBytePos) { }

	private override HTTPRequest System.Collections.Generic.IEnumerator<BestHTTP.HTTPRequest>.get_Current() { }

	internal void UpgradeCallback() { }

	private void VerboseLogging(string str) { }

}
