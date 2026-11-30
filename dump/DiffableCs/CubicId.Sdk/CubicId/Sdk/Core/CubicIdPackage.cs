namespace CubicId.Sdk.Core;

public sealed class CubicIdPackage
{
	[CompilerGenerated]
	private struct <GetConsent>d__56 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public CubicIdPackage <>4__this; //Field offset: 0x20
		public int uid; //Field offset: 0x28
		private TaskAwaiter<ConsentStateResult> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetConsents>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ConsentStateResult> <>t__builder; //Field offset: 0x8
		public CubicIdPackage <>4__this; //Field offset: 0x20
		public int uid; //Field offset: 0x28
		private TaskAwaiter<APIResult`1<UserResponse>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetConsents>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ConsentState state; //Field offset: 0x20
		public CubicIdPackage <>4__this; //Field offset: 0x28
		public int uid; //Field offset: 0x30
		private TaskAwaiter<APIResult`1<NewsConsentResponse>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryRefreshToken>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CubicIdPackage <>4__this; //Field offset: 0x20
		private Enumerator<Session> <>7__wrap1; //Field offset: 0x28
		private Session <userSession>5__3; //Field offset: 0x40
		private TaskAwaiter<APIResult`1<RefreshResponse>> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryUpdateStatus>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CubicIdPackage <>4__this; //Field offset: 0x20
		private TaskAwaiter<APIResult`1<StatusResponse>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Nullable(2)]
	private static CubicIdPackage <OpenedInstance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnCreateAccountStarted; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnVerificationSubmitted; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnRegistrationCompleted; //Field offset: 0x20
	[CompilerGenerated]
	private Action<String> OnError; //Field offset: 0x28
	private readonly APIService _apiService; //Field offset: 0x30
	private readonly SessionManager _sessionManager; //Field offset: 0x38
	private readonly LocalizationManager _localizationManager; //Field offset: 0x40
	[Nullable(2)]
	private UIManager _uiManager; //Field offset: 0x48
	private CubicIdSettings _settings; //Field offset: 0x50
	private OpenParams _openParams; //Field offset: 0x58
	private InitParams _initParams; //Field offset: 0x90

	public event Action OnCreateAccountStarted
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<String> OnError
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action OnRegistrationCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action OnVerificationSubmitted
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal InitParams InitParams
	{
		internal get { } //Length: 69
	}

	public bool IsOpened
	{
		 get { } //Length: 140
	}

	internal LocalizationManager LocalizationManager
	{
		internal get { } //Length: 5
	}

	public UserData LocalUser
	{
		 get { } //Length: 5
	}

	[Nullable(2)]
	internal static CubicIdPackage OpenedInstance
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 54
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 81
	}

	internal OpenParams OpenParams
	{
		internal get { } //Length: 40
	}

	internal SessionManager SessionManager
	{
		internal get { } //Length: 5
	}

	internal CubicIdSettings Settings
	{
		internal get { } //Length: 5
	}

	[Nullable(2)]
	public UIManager UIManager
	{
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public CubicIdPackage(InitParams initParams) { }

	[CompilerGenerated]
	public void add_OnCreateAccountStarted(Action value) { }

	[CompilerGenerated]
	public void add_OnError(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnRegistrationCompleted(Action value) { }

	[CompilerGenerated]
	public void add_OnVerificationSubmitted(Action value) { }

	public void ClearData() { }

	public void Close() { }

	[CanBeNull]
	internal string FindUrl(string linkId) { }

	internal InitParams get_InitParams() { }

	public bool get_IsOpened() { }

	internal LocalizationManager get_LocalizationManager() { }

	public UserData get_LocalUser() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static CubicIdPackage get_OpenedInstance() { }

	internal OpenParams get_OpenParams() { }

	internal SessionManager get_SessionManager() { }

	internal CubicIdSettings get_Settings() { }

	[NullableContext(2)]
	public UIManager get_UIManager() { }

	[AsyncStateMachine(typeof(<GetConsent>d__56))]
	[Obsolete("Use GetConsents(int): this form cannot tell an unreadable state from consent off.")]
	public Task<Boolean> GetConsent(int uid) { }

	[AsyncStateMachine(typeof(<GetConsents>d__54))]
	public Task<ConsentStateResult> GetConsents(int uid) { }

	[CanBeNull]
	public Session GetUserSession(int uid) { }

	internal bool IsConsentShown(CubicIdConsentKind kind) { }

	public bool IsLoggedIn(int uid) { }

	public void NavigateBack() { }

	public void Open(OpenParams openParams) { }

	internal void RaiseCreateAccountStarted() { }

	internal void RaiseError(string errorText) { }

	internal void RaiseRegistrationCompleted() { }

	internal void RaiseVerificationSubmitted() { }

	[CompilerGenerated]
	public void remove_OnCreateAccountStarted(Action value) { }

	[CompilerGenerated]
	public void remove_OnError(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnRegistrationCompleted(Action value) { }

	[CompilerGenerated]
	public void remove_OnVerificationSubmitted(Action value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private static void set_OpenedInstance(CubicIdPackage value) { }

	[Obsolete("Use SetConsents(int, ConsentState).")]
	public Task<Boolean> SetConsent(int uid, bool consent) { }

	[AsyncStateMachine(typeof(<SetConsents>d__53))]
	public Task<Boolean> SetConsents(int uid, ConsentState state) { }

	public void SetLocalUser(UserData userData) { }

	[AsyncStateMachine(typeof(<TryRefreshToken>d__46))]
	private Task TryRefreshToken() { }

	[AsyncStateMachine(typeof(<TryUpdateStatus>d__58))]
	private Task TryUpdateStatus() { }

}
