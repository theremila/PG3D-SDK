namespace CubicId.Sdk.Core;

public class SessionManager : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public int uid; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		internal bool <GetUserSession>b__0(Session s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public int uid; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		internal bool <GetUserSessionOrCreate>b__0(Session s) { }

	}

	[CompilerGenerated]
	private struct <RequestOtp>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<APIResult`1<OtpResponse>> <>t__builder; //Field offset: 0x8
		public string email; //Field offset: 0x20
		public SessionManager <>4__this; //Field offset: 0x28
		public ConsentState consents; //Field offset: 0x30
		public OtpSubmitType codeType; //Field offset: 0x34
		private TaskAwaiter<APIResult`1<OtpResponse>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string SessionsKey; //Field offset: 0x0
	private APIService _apiService; //Field offset: 0x10
	private EncryptedPlayerPrefs _encryptedPlayerPrefs; //Field offset: 0x18
	private List<Session> _sessions; //Field offset: 0x20
	private CubicIdPackage _cubicIdPackage; //Field offset: 0x28
	[CompilerGenerated]
	private OtpCodeModel <OtpCodeData>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Email>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private OtpSubmitType <OtpSubmitType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ConsentState <Consents>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private int <LoggedUid>k__BackingField; //Field offset: 0x48

	internal APIService APIService
	{
		internal get { } //Length: 5
	}

	internal ConsentState Consents
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal string Email
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal int LoggedUid
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal OtpCodeModel OtpCodeData
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal OtpSubmitType OtpSubmitType
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public SessionManager(APIService apiService, CubicIdPackage cubicIdPackage) { }

	public void ClearData() { }

	public override void Dispose() { }

	internal APIService get_APIService() { }

	[CompilerGenerated]
	internal ConsentState get_Consents() { }

	[CompilerGenerated]
	internal string get_Email() { }

	[CompilerGenerated]
	internal int get_LoggedUid() { }

	[CompilerGenerated]
	internal OtpCodeModel get_OtpCodeData() { }

	[CompilerGenerated]
	internal OtpSubmitType get_OtpSubmitType() { }

	internal string GetAccessToken(int uid) { }

	[CanBeNull]
	public Session GetUserSession(int uid) { }

	public Session GetUserSessionOrCreate(int uid) { }

	public List<Session> GetUserSessions() { }

	public bool IsLoggedIn(int uid) { }

	[AsyncStateMachine(typeof(<RequestOtp>d__37))]
	internal Task<APIResult`1<OtpResponse>> RequestOtp(string email, OtpSubmitType codeType, ConsentState consents = null) { }

	public void SaveSessions() { }

	[CompilerGenerated]
	internal void set_Consents(ConsentState value) { }

	[CompilerGenerated]
	internal void set_Email(string value) { }

	[CompilerGenerated]
	internal void set_LoggedUid(int value) { }

	[CompilerGenerated]
	internal void set_OtpCodeData(OtpCodeModel value) { }

	[CompilerGenerated]
	internal void set_OtpSubmitType(OtpSubmitType value) { }

	internal void SwitchAccount(int newUid) { }

}
