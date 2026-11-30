namespace BestHTTP.Cookies;

public static class CookieJar
{
	private const int Version; //Field offset: 0x0
	public static TimeSpan AccessThreshold; //Field offset: 0x0
	private static List<Cookie> Cookies; //Field offset: 0x8
	[CompilerGenerated]
	private static string <CookieFolder>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static string <LibraryPath>k__BackingField; //Field offset: 0x18
	private static object Locker; //Field offset: 0x20
	private static bool _isSavingSupported; //Field offset: 0x28
	private static bool IsSupportCheckDone; //Field offset: 0x29
	private static bool Loaded; //Field offset: 0x2A

	private static string CookieFolder
	{
		[CompilerGenerated]
		private get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public static bool IsSavingSupported
	{
		 get { } //Length: 552
	}

	private static string LibraryPath
	{
		[CompilerGenerated]
		private get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	private static CookieJar() { }

	public static void Clear(string domain) { }

	public static void Clear(TimeSpan olderThan) { }

	public static void Clear() { }

	private static Cookie Find(Cookie cookie, out int idx) { }

	public static List<Cookie> Get(Uri uri) { }

	[CompilerGenerated]
	private static string get_CookieFolder() { }

	public static bool get_IsSavingSupported() { }

	[CompilerGenerated]
	private static string get_LibraryPath() { }

	public static List<Cookie> GetAll() { }

	internal static void Load() { }

	internal static void Maintain() { }

	internal static void Persist() { }

	public static void Remove(Uri uri, string name) { }

	internal static void Set(HTTPResponse response) { }

	public static void Set(Uri uri, Cookie cookie) { }

	public static void Set(Cookie cookie) { }

	[CompilerGenerated]
	private static void set_CookieFolder(string value) { }

	[CompilerGenerated]
	private static void set_LibraryPath(string value) { }

	internal static void SetupFolder() { }

}
