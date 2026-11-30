namespace PGCompany.AccountTransfer;

internal sealed class AccountTransferWindow : MonoBehaviour, 丗丐万业丏世丏丒业
{
	[CompilerGenerated]
	private sealed class 丘下丙丌丕七上丟丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<与丙与上下下东业丑> task; //Field offset: 0x20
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
		public 丘下丙丌丕七上丟丅(int <>1__state) { }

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
	private sealed class 丝丌世万丛丕丁且七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<丛与丂不与下丐丗七> task; //Field offset: 0x20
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
		public 丝丌世万丛丕丁且七(int <>1__state) { }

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
	private sealed class 丟丌丙丒专世世丅丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<丂丅丛世一丗丝丙丅> task; //Field offset: 0x20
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
		public 丟丌丙丒专世世丅丟(int <>1__state) { }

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

	private 丁与丈七且丘丁丝七 且丐丈万丌丂丒与丒; //Field offset: 0x20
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
	private bool 与丞三丙丗万东东丏; //Field offset: 0x130
	private bool 万丁丟万丒丐丂丟且; //Field offset: 0x131
	private bool 上丑丈且下且丙与丆; //Field offset: 0x132
	private bool 业上业丅七东丟丕与; //Field offset: 0x133
	private bool 丁丗丈丅丒丁丆丌丙; //Field offset: 0x134
	private bool 丗丒一丅丒上丆与丝; //Field offset: 0x135
	private bool 丙丛世东丌七一三丄; //Field offset: 0x136
	private bool 丝一业丈七与丄丘丑; //Field offset: 0x137
	private bool 业丝丂丏丌丐七丗丐; //Field offset: 0x138
	private bool 丁且丆丐丛三丙丞丂; //Field offset: 0x139
	private string 三下丁一丗不丌丅三; //Field offset: 0x140
	private Coroutine 业业丘下业丆丆东丝; //Field offset: 0x148
	private Coroutine 下且上丝世丑丁业丕; //Field offset: 0x150
	private Coroutine 丂上与不丄与不丙丅; //Field offset: 0x158
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x160

	public AccountTransferWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ApplyCode(UIInput 下丈与丏且丗丁业丐) { }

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

	private void 一丅丈丁丈三万丑业() { }

	private void 一丙丅不丘上丒世丒() { }

	private void 七丗丌三丑三丟丑万() { }

	private void 丄一下丙丆丂专丛丕() { }

	private void 丄丐丁业三丐丘专下() { }

	private 丐丌丌丄不丄丏且丌 丄丞东丝丟丗丅上丅() { }

	private void 丆三丌万丌丗下丛三() { }

	private void 丆丘七世东丈丏一丁() { }

	private void 丌七丙上丅三七丅万() { }

	private 丐丌丌丄不丄丏且丌 丌丛不丑丌不东且丈() { }

	private void 丒丁专一世丆专世丂() { }

	[IteratorStateMachine(typeof(丘下丙丌丕七上丟丅))]
	private IEnumerator 专丙东丕万丅一与东(Task<与丙与上下下东业丑> 一专丂丏丝丞与不丐) { }

	private void 丗丌丑一丘业丌丈三() { }

	private void 丗专丌七丘丁七一一() { }

	private override void 丘七业专丆万丛丛业(丁与丈七且丘丁丝七 丌丏与丂不丘专不丛) { }

	private void 丘下丒上三丄下东业() { }

	private override void 丙丅七丌东一丌丞与() { }

	[IteratorStateMachine(typeof(丟丌丙丒专世世丅丟))]
	private IEnumerator 业丁丛丅与丈丘世丈(Task<丂丅丛世一丗丝丙丅> 一专丂丏丝丞与不丐) { }

	[IteratorStateMachine(typeof(丝丌世万丛丕丁且七))]
	private IEnumerator 业与丕丄上万上丏丈(Task<丛与丂不与下丐丗七> 一专丂丏丝丞与不丐) { }

	private void 丛丘上与丝丌与三世() { }

	private void 丛业丑丝不丑丒与丆() { }

	private void 东不丂丁丅且东万丐() { }

	private void 丟丏丄丈业且丘丙丘() { }

}
