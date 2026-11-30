namespace PuppeteerSharp;

internal class ChromiumLauncher : LauncherBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__6_0; //Field offset: 0x8
		public static Func<String, Boolean> <>9__7_0; //Field offset: 0x10
		public static Func<String, Boolean> <>9__7_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <GetDefaultArgs>b__6_0(string arg) { }

		internal bool <PrepareChromiumArgs>b__7_0(string argument) { }

		internal bool <PrepareChromiumArgs>b__7_1(string i) { }

	}

	[CompilerGenerated]
	private static readonly String[] <DefaultArgs>k__BackingField; //Field offset: 0x0

	internal static String[] DefaultArgs
	{
		[CompilerGenerated]
		internal get { } //Length: 78
	}

	private static ChromiumLauncher() { }

	public ChromiumLauncher(string executable, LaunchOptions options) { }

	[CompilerGenerated]
	internal static String[] get_DefaultArgs() { }

	internal static String[] GetDefaultArgs(LaunchOptions options) { }

	private static ValueTuple<List`1<String>, TempDirectory> PrepareChromiumArgs(LaunchOptions options) { }

	public virtual string ToString() { }

}
