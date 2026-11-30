namespace Firebase.AppCheck;

public sealed class FirebaseAppCheck
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Task`1<AppCheckTokenInternal>, AppCheckToken> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal AppCheckToken <GetAppCheckTokenAsync>b__13_0(Task<AppCheckTokenInternal> task) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public int key; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal void <GetTokenFromCSharpMethod>b__0(Task<AppCheckToken> task) { }

	}

	private static Dictionary<String, FirebaseAppCheck> appCheckMap; //Field offset: 0x0
	private static IAppCheckProviderFactory appCheckFactory; //Field offset: 0x8
	private static Dictionary<String, IAppCheckProvider> providerMap; //Field offset: 0x10
	private static GetTokenFromCSharpDelegate getTokenDelegate; //Field offset: 0x18
	private static TokenChangedDelegate tokenChangedDelegate; //Field offset: 0x20
	private AppCheckInternal appCheckInternal; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<TokenChangedEventArgs> TokenChangedImpl; //Field offset: 0x18

	public static FirebaseAppCheck DefaultInstance
	{
		 get { } //Length: 113
	}

	private static FirebaseAppCheck() { }

	private FirebaseAppCheck(AppCheckInternal internalObject) { }

	public static FirebaseAppCheck get_DefaultInstance() { }

	public Task<AppCheckToken> GetAppCheckTokenAsync(bool forceRefresh) { }

	public static FirebaseAppCheck GetInstance(FirebaseApp app) { }

	[MonoPInvokeCallback(typeof(GetTokenFromCSharpDelegate))]
	private static void GetTokenFromCSharpMethod(string appName, int key) { }

	internal void OnTokenChanged(AppCheckToken token) { }

	public static void SetAppCheckProviderFactory(IAppCheckProviderFactory factory) { }

	public void SetTokenAutoRefreshEnabled(bool isTokenAutoRefreshEnabled) { }

	private void ThrowIfNull() { }

	[MonoPInvokeCallback(typeof(TokenChangedDelegate))]
	private static void TokenChangedMethod(string appName, IntPtr tokenCPtr) { }

}
