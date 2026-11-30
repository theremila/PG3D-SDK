namespace CubicId.Sdk.UI;

public sealed class LogInWindow : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public TaskAwaiter<APIResult`1<OtpResponse>> requestTask; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <OtpRequestCoroutine>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <OtpRequestCoroutine>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LogInWindow <>4__this; //Field offset: 0x20
		public string email; //Field offset: 0x28
		private <>c__DisplayClass13_0 <>8__1; //Field offset: 0x30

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
		public <OtpRequestCoroutine>d__13(int <>1__state) { }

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

	private readonly Regex _regex; //Field offset: 0x20
	private UIManager _uiManager; //Field offset: 0x28
	private Coroutine _otpCoroutine; //Field offset: 0x30
	public Button loginButtonValid; //Field offset: 0x38
	public Button loginButtonInvalid; //Field offset: 0x40
	public Button loginWaitButton; //Field offset: 0x48
	public TMP_InputField inputFieldEmail; //Field offset: 0x50

	public LogInWindow() { }

	public void ButtonAboutCaptchaClick() { }

	public void ButtonCancelClick() { }

	public void ButtonDontHaveAccountClick() { }

	public void ButtonExitClick() { }

	public void ButtonLogInClick() { }

	public void Initialize(UIManager uiManager) { }

	public void LoginWaitButtonClick() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(<OtpRequestCoroutine>d__13))]
	private IEnumerator OtpRequestCoroutine(string email) { }

	private void SetupEmailInputField() { }

	public void ValidateEmail() { }

}
