namespace CubicId.Sdk.UI;

public sealed class OtpEnterWindow : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <HandleLoginRegisterResult>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public APIResult<LoginResponse> result; //Field offset: 0x20
		public OtpEnterWindow <>4__this; //Field offset: 0x28
		public LoginRequest request; //Field offset: 0x30
		public OtpSubmitType submitType; //Field offset: 0x38
		private int <loggedUid>5__2; //Field offset: 0x3C
		private UserData <cloudUser>5__3; //Field offset: 0x40
		private Task<SocialData> <getSocialDataTask>5__4; //Field offset: 0x48

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <HandleLoginRegisterResult>d__18(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <LoginCoroutine>d__17 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OtpEnterWindow <>4__this; //Field offset: 0x20
		public string code; //Field offset: 0x28
		private LoginRequest <loginRequest>5__2; //Field offset: 0x30
		private Task<APIResult`1<LoginResponse>> <task>5__3; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <LoginCoroutine>d__17(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <OtpSubmitCoroutine>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OtpSubmitType submitType; //Field offset: 0x20
		public OtpEnterWindow <>4__this; //Field offset: 0x28
		public string code; //Field offset: 0x30
		public ConsentState consents; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <OtpSubmitCoroutine>d__15(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RegisterCoroutine>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OtpEnterWindow <>4__this; //Field offset: 0x20
		public string code; //Field offset: 0x28
		public ConsentState consents; //Field offset: 0x30
		private LoginRequest <registerRequest>5__2; //Field offset: 0x38
		private Task<APIResult`1<LoginResponse>> <task>5__3; //Field offset: 0x40

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <RegisterCoroutine>d__16(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private UIManager _uiManager; //Field offset: 0x20
	private Coroutine _otpCoroutine; //Field offset: 0x28
	public Button submitButtonValid; //Field offset: 0x30
	public Button submitButtonInvalid; //Field offset: 0x38
	public Button submitWaitButton; //Field offset: 0x40
	public OtpCodeEnterView otpCodeView; //Field offset: 0x48
	public TMP_Text codeSentToEmail; //Field offset: 0x50
	public TMP_Text progressBarText; //Field offset: 0x58

	public OtpEnterWindow() { }

	public void ButtonCancelClick() { }

	public void ButtonExitClick() { }

	public void ButtonRequestOtpAgainClick() { }

	public void ButtonSubmitClick() { }

	[IteratorStateMachine(typeof(<HandleLoginRegisterResult>d__18))]
	private IEnumerator HandleLoginRegisterResult(LoginRequest request, APIResult<LoginResponse> result, OtpSubmitType submitType) { }

	public void Initialize(UIManager uiManager) { }

	[IteratorStateMachine(typeof(<LoginCoroutine>d__17))]
	private IEnumerator LoginCoroutine(string code) { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(<OtpSubmitCoroutine>d__15))]
	private IEnumerator OtpSubmitCoroutine(string code, OtpSubmitType submitType, ConsentState consents) { }

	[IteratorStateMachine(typeof(<RegisterCoroutine>d__16))]
	private IEnumerator RegisterCoroutine(string code, ConsentState consents) { }

	private void SaveForLaterOpen() { }

	internal void StartOtpSubmitCoroutine(string code, OtpSubmitType submitType, ConsentState consents) { }

	internal void SubmitOtp(string code) { }

	public void SubmitWaitButtonClick() { }

	private void TryUpdateLoggedUserSession(LoginResponse response, LoginRequest request, out int uid) { }

	public void ValidateOtp() { }

}
