namespace BestHTTP.Caching;

public static class HTTPCacheService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<String> <>9__30_0; //Field offset: 0x8
		public static Predicate<String> <>9__30_1; //Field offset: 0x10
		public static WaitCallback <>9__33_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <BeginClear>b__33_0(object param) { }

		internal bool <IsCacheble>b__30_0(string headerValue) { }

		internal bool <IsCacheble>b__30_1(string headerValue) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public HTTPCacheMaintananceParams maintananceParam; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		internal void <BeginMaintainence>b__0(object param) { }

	}

	private const int LibraryVersion; //Field offset: 0x0
	private static bool isSupported; //Field offset: 0x0
	private static bool IsSupportCheckDone; //Field offset: 0x1
	private static Dictionary<Uri, HTTPCacheFileInfo> library; //Field offset: 0x8
	private static Dictionary<UInt64, HTTPCacheFileInfo> UsedIndexes; //Field offset: 0x10
	[CompilerGenerated]
	private static string <CacheFolder>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static string <LibraryPath>k__BackingField; //Field offset: 0x20
	private static bool InClearThread; //Field offset: 0x28
	private static bool InMaintainenceThread; //Field offset: 0x29
	private static ulong NextNameIDX; //Field offset: 0x30

	internal static string CacheFolder
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public static bool IsSupported
	{
		 get { } //Length: 548
	}

	private static Dictionary<Uri, HTTPCacheFileInfo> Library
	{
		private get { } //Length: 83
	}

	private static string LibraryPath
	{
		[CompilerGenerated]
		private get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	private static HTTPCacheService() { }

	public static void BeginClear() { }

	public static void BeginMaintainence(HTTPCacheMaintananceParams maintananceParam) { }

	internal static void CheckSetup() { }

	private static void ClearImpl(object param) { }

	internal static bool DeleteEntity(Uri uri, bool removeFromLibrary = true) { }

	private static void DeleteUnusedFiles() { }

	[CompilerGenerated]
	internal static string get_CacheFolder() { }

	public static bool get_IsSupported() { }

	private static Dictionary<Uri, HTTPCacheFileInfo> get_Library() { }

	[CompilerGenerated]
	private static string get_LibraryPath() { }

	public static int GetCacheEntityCount() { }

	public static ulong GetCacheSize() { }

	internal static HTTPCacheFileInfo GetEntity(Uri uri) { }

	internal static HTTPResponse GetFullResponse(HTTPRequest request) { }

	internal static ulong GetNameIdx() { }

	internal static bool HasEntity(Uri uri) { }

	internal static bool IsCacheble(Uri uri, HTTPMethods method, HTTPResponse response) { }

	internal static bool IsCachedEntityExpiresInTheFuture(HTTPRequest request) { }

	private static void LoadLibrary() { }

	internal static Stream PrepareStreamed(Uri uri, HTTPResponse response) { }

	internal static void SaveLibrary() { }

	[CompilerGenerated]
	private static void set_CacheFolder(string value) { }

	[CompilerGenerated]
	private static void set_LibraryPath(string value) { }

	internal static void SetBodyLength(Uri uri, int bodyLength) { }

	internal static void SetHeaders(HTTPRequest request) { }

	internal static void SetupCacheFolder() { }

	internal static HTTPCacheFileInfo Store(Uri uri, HTTPMethods method, HTTPResponse response) { }

}
