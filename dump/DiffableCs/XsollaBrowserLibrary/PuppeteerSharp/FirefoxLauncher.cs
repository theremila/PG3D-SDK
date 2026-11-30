namespace PuppeteerSharp;

internal class FirefoxLauncher : LauncherBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__3_0; //Field offset: 0x8
		public static Func<String, Boolean> <>9__4_0; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Object>, String> <>9__5_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string <CreateProfile>b__5_0(KeyValuePair<String, Object> i) { }

		internal bool <GetDefaultArgs>b__3_0(string arg) { }

		internal bool <PrepareFirefoxArgs>b__4_0(string a) { }

	}

	internal static readonly String[] _defaultArgs; //Field offset: 0x0

	private static FirefoxLauncher() { }

	public FirefoxLauncher(string executable, LaunchOptions options) { }

	private static void CreateProfile(TempDirectory tempUserDataDirectory) { }

	internal static String[] GetDefaultArgs(LaunchOptions options) { }

	private static ValueTuple<List`1<String>, TempDirectory> PrepareFirefoxArgs(LaunchOptions options) { }

	public virtual string ToString() { }

}
