namespace PGCompany.AccountTransfer;

internal sealed class AccountTransferWindow : MonoBehaviour, 丁万且与丛丛丈丁一
{
	[CompilerGenerated]
	private sealed class 三不丂丒丟丅丄丄专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<一丝丒万丕业丄丑一> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 三不丂丒丟丅丄丄专(int <>1__state) { }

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
	private sealed class 下丒丅世丒不丑丙丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<且不万丝万丁丟且东> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 下丒丅世丒不丑丙丌(int <>1__state) { }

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
	private sealed class 业丐七世丌丘丛丞丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<三万与七三丞丅丙与> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 业丐七世丌丘丛丞丞(int <>1__state) { }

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

	private 丘世专丙专丏一上七 丌丄世丐丕世东丒丛; //Field offset: 0x20
	[SerializeField]
	private GameObject _transferWindow; //Field offset: 0x28
	[SerializeField]
	private GameObject _helpWindow; //Field offset: 0x30
	[SerializeField]
	private GameObject _confirmTransferWindow; //Field offset: 0x38
	[SerializeField]
	private GameObject _transferCompleteWindow; //Field offset: 0x40
	[SerializeField]
	private GameObject _tapToApplyCode; //Field offset: 0x48
	[SerializeField]
	private GameObject _tapToRequestCode; //Field offset: 0x50
	[SerializeField]
	private GameObject _requestingCode; //Field offset: 0x58
	[SerializeField]
	private GameObject _requestCodeFail; //Field offset: 0x60
	[SerializeField]
	private GameObject _requestCodeSuccess; //Field offset: 0x68
	[SerializeField]
	private GameObject _requestedCodeExpired; //Field offset: 0x70
	[SerializeField]
	private GameObject _enterCode; //Field offset: 0x78
	[SerializeField]
	private GameObject _enteredCodeExpired; //Field offset: 0x80
	[SerializeField]
	private GameObject _enteredPlatformAlreadyExists; //Field offset: 0x88
	[SerializeField]
	private GameObject _yourPlatformAlreadyLinked; //Field offset: 0x90
	[SerializeField]
	private GameObject _applyCodeButton; //Field offset: 0x98
	[SerializeField]
	private GameObject _applyingCodeButton; //Field offset: 0xA0
	[SerializeField]
	private UILabel _requestedCodeLabel; //Field offset: 0xA8
	[SerializeField]
	private TimerUI _requestedCodeTimer; //Field offset: 0xB0
	[SerializeField]
	private UITexture _requestedCodeTimerTexture; //Field offset: 0xB8
	[SerializeField]
	private GameObject _confirmWindowConfirmButton; //Field offset: 0xC0
	[SerializeField]
	private GameObject _confirmWindowConfirmButtonWait; //Field offset: 0xC8
	[SerializeField]
	private GameObject _chooseProgressWindow; //Field offset: 0xD0
	[SerializeField]
	private ProgressViewBase _progressViewLocal; //Field offset: 0xD8
	[SerializeField]
	private ProgressViewBase _progressViewRemote; //Field offset: 0xE0
	[SerializeField]
	private GameObject _possibleLossLocalProgressWindow; //Field offset: 0xE8
	[SerializeField]
	private GameObject _propposeToRebindGameCenterWindow; //Field offset: 0xF0
	[SerializeField]
	private ProgressViewBase _progressViewPossibleLoss; //Field offset: 0xF8
	[SerializeField]
	private ProgressViewBase _progressViewProposal; //Field offset: 0x100
	[SerializeField]
	private GameObject _applyCodeContainer; //Field offset: 0x108
	[SerializeField]
	private GameObject _requestCodeContainer; //Field offset: 0x110
	[SerializeField]
	private UIButton _requestCodeButton; //Field offset: 0x118
	[SerializeField]
	private UITable _table; //Field offset: 0x120
	[SerializeField]
	private UIWidget _windowBackground; //Field offset: 0x128
	private bool 丘丐万丌东丒丙丒东; //Field offset: 0x130
	private bool 下丝丁七丘三丅丒丈; //Field offset: 0x131
	private bool 丟专下丆丞不东丗三; //Field offset: 0x132
	private bool 丙丝七东丐丆丈东丝; //Field offset: 0x133
	private bool 东丄业世丂三丗丌丐; //Field offset: 0x134
	private bool 丏丟且丛丛丗丗七丙; //Field offset: 0x135
	private bool 不东丘丏丂三丟七丑; //Field offset: 0x136
	private bool 丂丂丟一丟丌世丙三; //Field offset: 0x137
	private bool 丒丒丞一与业丂丌三; //Field offset: 0x138
	private bool 丟丁丛丗世丆一丞且; //Field offset: 0x139
	private string 丘世不丂三不三丒丏; //Field offset: 0x140
	private Coroutine 下丞丕丘丝丂专丙不; //Field offset: 0x148
	private Coroutine 丐一丑丙专且与丐丒; //Field offset: 0x150
	private Coroutine 丛丌与丒丈东不丘丁; //Field offset: 0x158
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x160

	public AccountTransferWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ApplyCode(UIInput 丛丗丅丑丂丁上丅七) { }

	public void U_ChooseProgressCancel() { }

	public void U_ChooseProgressConfirm() { }

	public void U_Close() { }

	public void U_CloseHelp() { }

	public void U_ConfirmTransferCancel() { }

	public void U_ConfirmTransferConfirm() { }

	public void U_ContactSupport() { }

	public void U_Copy() { }

	public void U_DoNotRebindGameCenter() { }

	public void U_Help() { }

	public void U_PossibleLossProgress() { }

	public void U_RebindGameCenter() { }

	public void U_RequestCode() { }

	public void U_TapToApplyCode() { }

	public void U_TransferCompleteContinue() { }

	[IteratorStateMachine(typeof(三不丂丒丟丅丄丄专))]
	private IEnumerator 一丏丑丘丑丕丛丑丛(Task<一丝丒万丕业丄丑一> 丒丘丙丘丏丒丕丒丐) { }

	private 丘丆业上丟上业三万 丁丆丁东一丁下专丞() { }

	private void 丂丗丟丅东丒丛不丝() { }

	private void 七专丕丝丅下一丟丆() { }

	private void 七东丘业丈丐东世丈() { }

	[IteratorStateMachine(typeof(下丒丅世丒不丑丙丌))]
	private IEnumerator 丄与丆七七下业下东(Task<且不万丝万丁丟且东> 丒丘丙丘丏丒丕丒丐) { }

	private void 丈丅世丑丈丛世丘一() { }

	private void 上与丝丂丕世上业上() { }

	private 丘丆业上丟上业三万 不丒下七且与丌不一() { }

	private void 与丝且万丙丗丏不丏() { }

	private void 丏丌丘下丅丆丑且丕() { }

	private override void 丏丘丒东丈万与万丂(丘世专丙专丏一上七 丘丘丂世丄万丛丏世) { }

	[IteratorStateMachine(typeof(业丐七世丌丘丛丞丞))]
	private IEnumerator 丏丞丗丄丏丕丄丒丅(Task<三万与七三丞丅丙与> 丒丘丙丘丏丒丕丒丐) { }

	private void 丑丄丛丂丌万丂丒丅() { }

	private override void 丑丞丈丄专丂丏丙丘() { }

	private void 专世丐不专不丑丏丞() { }

	private void 丗丈丝且上丝七下万() { }

	private void 且业业丌专丅不专丟() { }

	private void 丘业东万丏与丁丁丏() { }

	private void 业万七丈丈丌丒丑一() { }

	private void 丛业与丒丄丏丅丝业() { }

	private void 丟丈丑丈丂丌丌丑丝() { }

	private void 丟丑丁东丝专丏丆丐() { }

}
