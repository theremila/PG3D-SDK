namespace BestHTTP;

public static class HTTPManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HTTPRequest, Boolean> <>9__103_0; //Field offset: 0x8
		public static Predicate<HTTPRequest> <>9__103_1; //Field offset: 0x10
		public static Comparison<HTTPRequest> <>9__103_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <OnUpdate>b__103_0(HTTPRequest x) { }

		internal bool <OnUpdate>b__103_1(HTTPRequest req) { }

		internal int <OnUpdate>b__103_2(HTTPRequest req1, HTTPRequest req2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass93_0
	{
		public ConnectionBase conn; //Field offset: 0x10

		public <>c__DisplayClass93_0() { }

		internal bool <SendRequestImpl>b__0(ConnectionBase c) { }

	}

	private static byte maxConnectionPerServer; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <KeepAliveDefaultValue>k__BackingField; //Field offset: 0x1
	[CompilerGenerated]
	private static bool <IsCachingDisabled>k__BackingField; //Field offset: 0x2
	[CompilerGenerated]
	private static TimeSpan <MaxConnectionIdleTime>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <IsCookiesEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static uint <CookieJarSize>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private static bool <EnablePrivateBrowsing>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static TimeSpan <ConnectTimeout>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static TimeSpan <RequestTimeout>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static Func<String> <RootCacheFolderProvider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static HTTPProxy <Proxy>k__BackingField; //Field offset: 0x38
	private static HeartbeatManager heartbeats; //Field offset: 0x40
	private static ILogger logger; //Field offset: 0x48
	[CompilerGenerated]
	private static ICertificateVerifyer <DefaultCertificateVerifyer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private static IClientCredentialsProvider <DefaultClientCredentialsProvider>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private static bool <UseAlternateSSLDefaultValue>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private static Func<HTTPRequest, X509Certificate, X509Chain, Boolean> <DefaultCertificationValidator>k__BackingField; //Field offset: 0x68
	public static bool TryToMinimizeTCPLatency; //Field offset: 0x70
	public static int SendBufferSize; //Field offset: 0x74
	public static int ReceiveBufferSize; //Field offset: 0x78
	[CompilerGenerated]
	private static int <MaxPathLength>k__BackingField; //Field offset: 0x7C
	private static Dictionary<String, List`1<ConnectionBase>> Connections; //Field offset: 0x80
	private static List<ConnectionBase> ActiveConnections; //Field offset: 0x88
	private static List<ConnectionBase> FreeConnections; //Field offset: 0x90
	private static List<ConnectionBase> RecycledConnections; //Field offset: 0x98
	private static List<HTTPRequest> RequestQueue; //Field offset: 0xA0
	private static bool IsCallingCallbacks; //Field offset: 0xA8
	internal static object Locker; //Field offset: 0xB0
	[CompilerGenerated]
	private static bool <IsQuitting>k__BackingField; //Field offset: 0xB8

	public static TimeSpan ConnectTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 85
	}

	public static uint CookieJarSize
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		 set { } //Length: 83
	}

	public static ICertificateVerifyer DefaultCertificateVerifyer
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	public static Func<HTTPRequest, X509Certificate, X509Chain, Boolean> DefaultCertificationValidator
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	public static IClientCredentialsProvider DefaultClientCredentialsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	public static bool EnablePrivateBrowsing
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 84
	}

	public static HeartbeatManager Heartbeats
	{
		 get { } //Length: 246
	}

	public static bool IsCachingDisabled
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 84
	}

	public static bool IsCookiesEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 84
	}

	internal static bool IsQuitting
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		private set { } //Length: 87
	}

	public static bool KeepAliveDefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 84
	}

	public static ILogger Logger
	{
		 get { } //Length: 392
		 set { } //Length: 110
	}

	public static TimeSpan MaxConnectionIdleTime
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 85
	}

	public static byte MaxConnectionPerServer
	{
		 get { } //Length: 78
		 set { } //Length: 159
	}

	internal static int MaxPathLength
	{
		[CompilerGenerated]
		internal get { } //Length: 78
		[CompilerGenerated]
		internal set { } //Length: 83
	}

	public static HTTPProxy Proxy
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	public static TimeSpan RequestTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 85
	}

	public static Func<String> RootCacheFolderProvider
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	public static bool UseAlternateSSLDefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 84
	}

	private static HTTPManager() { }

	public static void AbortAll(bool allowCallbacks = false) { }

	private static bool CanProcessFromQueue() { }

	private static ConnectionBase CreateConnection(HTTPRequest request, string serverUrl) { }

	private static ConnectionBase FindOrCreateFreeConnection(HTTPRequest request) { }

	[CompilerGenerated]
	public static TimeSpan get_ConnectTimeout() { }

	[CompilerGenerated]
	public static uint get_CookieJarSize() { }

	[CompilerGenerated]
	public static ICertificateVerifyer get_DefaultCertificateVerifyer() { }

	[CompilerGenerated]
	public static Func<HTTPRequest, X509Certificate, X509Chain, Boolean> get_DefaultCertificationValidator() { }

	[CompilerGenerated]
	public static IClientCredentialsProvider get_DefaultClientCredentialsProvider() { }

	[CompilerGenerated]
	public static bool get_EnablePrivateBrowsing() { }

	public static HeartbeatManager get_Heartbeats() { }

	[CompilerGenerated]
	public static bool get_IsCachingDisabled() { }

	[CompilerGenerated]
	public static bool get_IsCookiesEnabled() { }

	[CompilerGenerated]
	internal static bool get_IsQuitting() { }

	[CompilerGenerated]
	public static bool get_KeepAliveDefaultValue() { }

	public static ILogger get_Logger() { }

	[CompilerGenerated]
	public static TimeSpan get_MaxConnectionIdleTime() { }

	public static byte get_MaxConnectionPerServer() { }

	[CompilerGenerated]
	internal static int get_MaxPathLength() { }

	[CompilerGenerated]
	public static HTTPProxy get_Proxy() { }

	[CompilerGenerated]
	public static TimeSpan get_RequestTimeout() { }

	[CompilerGenerated]
	public static Func<String> get_RootCacheFolderProvider() { }

	[CompilerGenerated]
	public static bool get_UseAlternateSSLDefaultValue() { }

	internal static ConnectionBase GetConnectionWith(HTTPRequest request) { }

	public static GeneralStatistics GetGeneralStatistics(StatisticsQueryFlags queryFlags) { }

	private static string GetKeyForRequest(HTTPRequest request) { }

	internal static string GetRootCacheFolder() { }

	private static void OnConnectionRecylced(ConnectionBase conn) { }

	public static void OnQuit() { }

	public static void OnUpdate() { }

	private static void RecycleConnection(ConnectionBase conn) { }

	internal static bool RemoveFromQueue(HTTPRequest request) { }

	public static HTTPRequest SendRequest(string url, HTTPMethods methodType, bool isKeepAlive, OnRequestFinishedDelegate callback) { }

	public static HTTPRequest SendRequest(HTTPRequest request) { }

	public static HTTPRequest SendRequest(string url, OnRequestFinishedDelegate callback) { }

	public static HTTPRequest SendRequest(string url, HTTPMethods methodType, OnRequestFinishedDelegate callback) { }

	public static HTTPRequest SendRequest(string url, HTTPMethods methodType, bool isKeepAlive, bool disableCache, OnRequestFinishedDelegate callback) { }

	private static void SendRequestImpl(HTTPRequest request) { }

	[CompilerGenerated]
	public static void set_ConnectTimeout(TimeSpan value) { }

	[CompilerGenerated]
	public static void set_CookieJarSize(uint value) { }

	[CompilerGenerated]
	public static void set_DefaultCertificateVerifyer(ICertificateVerifyer value) { }

	[CompilerGenerated]
	public static void set_DefaultCertificationValidator(Func<HTTPRequest, X509Certificate, X509Chain, Boolean> value) { }

	[CompilerGenerated]
	public static void set_DefaultClientCredentialsProvider(IClientCredentialsProvider value) { }

	[CompilerGenerated]
	public static void set_EnablePrivateBrowsing(bool value) { }

	[CompilerGenerated]
	public static void set_IsCachingDisabled(bool value) { }

	[CompilerGenerated]
	public static void set_IsCookiesEnabled(bool value) { }

	[CompilerGenerated]
	private static void set_IsQuitting(bool value) { }

	[CompilerGenerated]
	public static void set_KeepAliveDefaultValue(bool value) { }

	public static void set_Logger(ILogger value) { }

	[CompilerGenerated]
	public static void set_MaxConnectionIdleTime(TimeSpan value) { }

	public static void set_MaxConnectionPerServer(byte value) { }

	[CompilerGenerated]
	internal static void set_MaxPathLength(int value) { }

	[CompilerGenerated]
	public static void set_Proxy(HTTPProxy value) { }

	[CompilerGenerated]
	public static void set_RequestTimeout(TimeSpan value) { }

	[CompilerGenerated]
	public static void set_RootCacheFolderProvider(Func<String> value) { }

	[CompilerGenerated]
	public static void set_UseAlternateSSLDefaultValue(bool value) { }

	public static void Setup() { }

}
