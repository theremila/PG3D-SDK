namespace CubicId.Sdk.UI;

public sealed class RequestCodeAgainPopup : Popup
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public TaskAwaiter<APIResult`1<OtpResponse>> otpAwaiter; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal bool <RequestCodeAgainCoroutine>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <RequestCodeAgainCoroutine>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RequestCodeAgainPopup <>4__this; //Field offset: 0x20
		private <>c__DisplayClass8_0 <>8__1; //Field offset: 0x28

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
		public <RequestCodeAgainCoroutine>d__8(int <>1__state) { }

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

	public GameObject buttonCanRequestCode; //Field offset: 0x28
	public GameObject buttonCantRequestCode; //Field offset: 0x30
	public TMP_Text timerOnButton; //Field offset: 0x38
	public TMP_Text timerInMessage; //Field offset: 0x40

	public RequestCodeAgainPopup() { }

	public void ButtonTryRequestCodeAgainClick() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(<RequestCodeAgainCoroutine>d__8))]
	private IEnumerator RequestCodeAgainCoroutine() { }

	private void Update() { }

	private void UpdateButtonsAndTimers() { }

}
