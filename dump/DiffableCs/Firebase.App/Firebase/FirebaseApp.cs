namespace Firebase;

public sealed class FirebaseApp : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static CreateDelegate <>9__15_0; //Field offset: 0x8
		public static Func<Boolean> <>9__48_0; //Field offset: 0x10
		public static Func<DependencyStatus> <>9__56_0; //Field offset: 0x18
		public static Func<Task, Task`1<DependencyStatus>> <>9__57_1; //Field offset: 0x20
		public static Func<Task`1<DependencyStatus>, Task`1<DependencyStatus>> <>9__57_0; //Field offset: 0x28
		public static Action<Task> <>9__60_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal Task<DependencyStatus> <CheckAndFixDependenciesAsync>b__57_0(Task<DependencyStatus> checkTask) { }

		internal Task<DependencyStatus> <CheckAndFixDependenciesAsync>b__57_1(Task t) { }

		internal DependencyStatus <CheckDependenciesAsync>b__56_0() { }

		internal FirebaseApp <Create>b__15_0() { }

		internal bool <CreateAndTrack>b__48_0() { }

		internal void <FixDependenciesAsync>b__60_1(Task t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public DependencyStatus status; //Field offset: 0x10

		public <>c__DisplayClass58_0() { }

		internal void <CheckDependencies>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		public Task task; //Field offset: 0x10

		public <>c__DisplayClass60_0() { }

		internal void <FixDependenciesAsync>b__0() { }

	}

	private sealed class CreateDelegate : MulticastDelegate
	{

		public CreateDelegate(object object, IntPtr method) { }

		public override FirebaseApp Invoke() { }

	}

	internal class EnableModuleParams
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private string <CppModuleName>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private string <CSharpClassName>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <AlwaysEnable>k__BackingField; //Field offset: 0x20

		public bool AlwaysEnable
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string CppModuleName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string CSharpClassName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public EnableModuleParams(string csharp, string cpp, bool always = false) { }

		[CompilerGenerated]
		public bool get_AlwaysEnable() { }

		[CompilerGenerated]
		public string get_CppModuleName() { }

		[CompilerGenerated]
		public string get_CSharpClassName() { }

		[CompilerGenerated]
		public void set_AlwaysEnable(bool value) { }

		[CompilerGenerated]
		public void set_CppModuleName(string value) { }

		[CompilerGenerated]
		public void set_CSharpClassName(string value) { }

	}

	internal static readonly object disposeLock; //Field offset: 0x0
	private static Dictionary<String, FirebaseApp> nameToProxy; //Field offset: 0x8
	private static Dictionary<IntPtr, FirebaseApp> cPtrToProxy; //Field offset: 0x10
	private static bool AppUtilCallbacksInitialized; //Field offset: 0x18
	private static object AppUtilCallbacksLock; //Field offset: 0x20
	private static bool PreventOnAllAppsDestroyed; //Field offset: 0x28
	private static bool crashlyticsInitializationAttempted; //Field offset: 0x29
	private static bool userAgentRegistered; //Field offset: 0x2A
	private static int CheckDependenciesThread; //Field offset: 0x2C
	private static object CheckDependenciesThreadLock; //Field offset: 0x30
	private HandleRef swigCPtr; //Field offset: 0x10
	private bool swigCMemOwn; //Field offset: 0x20
	private string name; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler AppDisposed; //Field offset: 0x30
	private FirebaseAppPlatform appPlatform; //Field offset: 0x38

	public static FirebaseApp DefaultInstance
	{
		 get { } //Length: 529
	}

	public static string DefaultName
	{
		 get { } //Length: 284
	}

	public static LogLevel LogLevel
	{
		 get { } //Length: 150
		 set { } //Length: 167
	}

	public string Name
	{
		 get { } //Length: 128
	}

	internal string NameInternal
	{
		internal get { } //Length: 321
	}

	private static FirebaseApp() { }

	internal FirebaseApp(IntPtr cPtr, bool cMemoryOwn) { }

	private void AddReference() { }

	internal static void AppSetDefaultConfigPath(string path) { }

	public static Task<DependencyStatus> CheckAndFixDependenciesAsync() { }

	private static DependencyStatus CheckDependencies() { }

	public static Task<DependencyStatus> CheckDependenciesAsync() { }

	private static DependencyStatus CheckDependenciesInternal() { }

	public static FirebaseApp Create() { }

	private static FirebaseApp CreateAndTrack(CreateDelegate createDelegate, FirebaseApp existingProxy) { }

	internal static FirebaseApp CreateInternal() { }

	public override void Dispose() { }

	public void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public static Task FixDependenciesAsync() { }

	public static FirebaseApp get_DefaultInstance() { }

	public static string get_DefaultName() { }

	public static LogLevel get_LogLevel() { }

	public string get_Name() { }

	internal string get_NameInternal() { }

	internal static HandleRef getCPtr(FirebaseApp obj) { }

	public static FirebaseApp GetInstance(string name) { }

	private static void InitializeAppUtilCallbacks() { }

	private static bool InitializeCrashlyticsIfPresent() { }

	private static bool IsCheckDependenciesRunning() { }

	internal static void LogHeartbeatInternal(FirebaseApp app) { }

	private static void OnAllAppsDestroyed() { }

	internal static void RegisterLibrariesInternal(StringStringMap libraries) { }

	internal static void ReleaseReferenceInternal(FirebaseApp app) { }

	private void RemoveReference() { }

	private static void ResetDefaultAppCPtr() { }

	public static void set_LogLevel(LogLevel value) { }

	private static void SetCheckDependenciesThread(int threadId) { }

	private static void ThrowIfCheckDependenciesRunning() { }

	private void ThrowIfNull() { }

	internal static void TranslateDllNotFoundException(Action closureToExecute) { }

	internal static Uri UrlStringToUri(string urlString) { }

}
