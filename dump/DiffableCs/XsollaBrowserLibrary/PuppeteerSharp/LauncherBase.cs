namespace PuppeteerSharp;

internal class LauncherBase : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static DataReceivedEventHandler <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__1_0(object _, DataReceivedEventArgs e) { }

	}

	private readonly StateManager _stateManager; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Process <Process>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TaskCompletionSource<Boolean> <ExitCompletionSource>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TaskCompletionSource<String> <StartCompletionSource>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LaunchOptions <Options>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private TempDirectory <TempUserDataDir>k__BackingField; //Field offset: 0x38

	internal State CurrentState
	{
		internal get { } //Length: 27
	}

	public string EndPoint
	{
		 get { } //Length: 126
	}

	internal TaskCompletionSource<Boolean> ExitCompletionSource
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal LaunchOptions Options
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public Process Process
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal TaskCompletionSource<String> StartCompletionSource
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal TempDirectory TempUserDataDir
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public LauncherBase(string executable, LaunchOptions options) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public Task EnsureExitAsync(Nullable<TimeSpan> timeout) { }

	protected virtual void Finalize() { }

	internal State get_CurrentState() { }

	public string get_EndPoint() { }

	[CompilerGenerated]
	internal TaskCompletionSource<Boolean> get_ExitCompletionSource() { }

	[CompilerGenerated]
	internal LaunchOptions get_Options() { }

	[CompilerGenerated]
	public Process get_Process() { }

	[CompilerGenerated]
	internal TaskCompletionSource<String> get_StartCompletionSource() { }

	[CompilerGenerated]
	internal TempDirectory get_TempUserDataDir() { }

	public Task KillAsync() { }

	[CompilerGenerated]
	internal void set_TempUserDataDir(TempDirectory value) { }

	protected static void SetEnvVariables(IDictionary<String, String> environment, IDictionary<String, String> customEnv, IDictionary realEnv) { }

	public Task StartAsync() { }

}
