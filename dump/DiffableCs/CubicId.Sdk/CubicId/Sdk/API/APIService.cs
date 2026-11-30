namespace CubicId.Sdk.API;

public class APIService : IDisposable
{
	[CompilerGenerated]
	private struct <GetStatus>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<StatusResponse>> <>t__builder; //Field offset: 0x8
		public StatusRequest statusRequest; //Field offset: 0x20
		public APIService <>4__this; //Field offset: 0x28
		private TaskAwaiter<APIResult`1<StatusResponse>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestLogin>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<LoginResponse>> <>t__builder; //Field offset: 0x8
		public LoginRequest input; //Field offset: 0x20
		public APIService <>4__this; //Field offset: 0x28
		private TaskAwaiter<APIResult`1<LoginResponse>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestNewsConsent>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<NewsConsentResponse>> <>t__builder; //Field offset: 0x8
		public NewsConsentRequest request; //Field offset: 0x20
		public APIService <>4__this; //Field offset: 0x28
		public string bearer; //Field offset: 0x30
		private TaskAwaiter<APIResult`1<NewsConsentResponse>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestOtp>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<OtpResponse>> <>t__builder; //Field offset: 0x8
		public OtpRequest input; //Field offset: 0x20
		public APIService <>4__this; //Field offset: 0x28
		private TaskAwaiter<APIResult`1<OtpResponse>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestRefresh>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<RefreshResponse>> <>t__builder; //Field offset: 0x8
		public RefreshRequest input; //Field offset: 0x20
		public APIService <>4__this; //Field offset: 0x28
		private TaskAwaiter<APIResult`1<RefreshResponse>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestRegister>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<LoginResponse>> <>t__builder; //Field offset: 0x8
		public LoginRequest input; //Field offset: 0x20
		public APIService <>4__this; //Field offset: 0x28
		private TaskAwaiter<APIResult`1<LoginResponse>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestUser>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<UserResponse>> <>t__builder; //Field offset: 0x8
		public UserRequest request; //Field offset: 0x20
		public APIService <>4__this; //Field offset: 0x28
		public string bearer; //Field offset: 0x30
		private TaskAwaiter<APIResult`1<UserResponse>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendRequest>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<T>> <>t__builder; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public string method; //Field offset: 0x0
		public string body; //Field offset: 0x0
		public string bearer; //Field offset: 0x0
		private UnityWebRequest <unityWebRequest>5__2; //Field offset: 0x0
		private UnityWebRequestAsyncOperation <sendRequest>5__3; //Field offset: 0x0
		private YieldAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string StatusPath; //Field offset: 0x0
	private const string OtpPath; //Field offset: 0x0
	private const string LoginPath; //Field offset: 0x0
	private const string RegisterPath; //Field offset: 0x0
	private const string RefreshPath; //Field offset: 0x0
	private const string NewsConsentPath; //Field offset: 0x0
	private const string UserPath; //Field offset: 0x0
	private SessionManager _sessionManager; //Field offset: 0x10
	private string _baseUrl; //Field offset: 0x18

	public APIService(string baseUrl) { }

	private string BuildUrl(string path) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<GetStatus>d__12))]
	internal Task<APIResult`1<StatusResponse>> GetStatus(StatusRequest statusRequest) { }

	[AsyncStateMachine(typeof(<RequestLogin>d__14))]
	internal Task<APIResult`1<LoginResponse>> RequestLogin(LoginRequest input) { }

	[AsyncStateMachine(typeof(<RequestNewsConsent>d__17))]
	internal Task<APIResult`1<NewsConsentResponse>> RequestNewsConsent(NewsConsentRequest request, string bearer) { }

	[AsyncStateMachine(typeof(<RequestOtp>d__13))]
	internal Task<APIResult`1<OtpResponse>> RequestOtp(OtpRequest input) { }

	[AsyncStateMachine(typeof(<RequestRefresh>d__16))]
	internal Task<APIResult`1<RefreshResponse>> RequestRefresh(RefreshRequest input) { }

	[AsyncStateMachine(typeof(<RequestRegister>d__15))]
	internal Task<APIResult`1<LoginResponse>> RequestRegister(LoginRequest input) { }

	[AsyncStateMachine(typeof(<RequestUser>d__18))]
	internal Task<APIResult`1<UserResponse>> RequestUser(UserRequest request, string bearer) { }

	[AsyncStateMachine(typeof(<SendRequest>d__11`1))]
	private Task<APIResult`1<T>> SendRequest(string url, string method, string body, string bearer = null) { }

	public void SetApiUrl(string url) { }

}
