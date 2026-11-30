//Type is in global namespace

internal sealed class SettingsTabAccount : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丕下丛业上丗东丆丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private 丕专三丘万且上丆丅 <>8__1; //Field offset: 0x20
		public SettingsTabAccount <>4__this; //Field offset: 0x28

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
		public 丕下丛业上丗东丆丝(int <>1__state) { }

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
	private sealed class 丕专三丘万且上丆丅
	{
		public bool authenticationCompleted; //Field offset: 0x10
		public bool authenticationSuccessful; //Field offset: 0x11

		public 丕专三丘万且上丆丅() { }

		internal void 上专丕丘丂上丟丛丁(bool success) { }

	}

	[CompilerGenerated]
	private struct 丞丒七丙丁专丁丘且 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SettingsTabAccount <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<丕丒与丄丕丐东丕丑> <>u__1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ConsentForm> <>u__2; //Field offset: 0x28
		private TaskAwaiter<ConsentStatus> <>u__3; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丟丝专七丙专丙丘丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丟丝专七丙专丙丘丐(int <>1__state) { }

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

	[SerializeField]
	private GameObject twoButtonsContainer; //Field offset: 0x50
	[SerializeField]
	private UIButton manageSubscriptionsButton; //Field offset: 0x58
	[SerializeField]
	private UIButton syncSmallButton; //Field offset: 0x60
	public UIButton syncButton; //Field offset: 0x68
	public UILabel syncButtonLabel; //Field offset: 0x70
	[SerializeField]
	private UIButton adsTargetButton; //Field offset: 0x78
	[SerializeField]
	private GameObject adsTargetChecked; //Field offset: 0x80
	[Header("CubicId")]
	[SerializeField]
	private GameObject cubicIdLoginContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject cubicIdLogoutContainer; //Field offset: 0x90
	[SerializeField]
	private GameObject cubicIdDisabledLoginButton; //Field offset: 0x98
	[Header("Popups")]
	[SerializeField]
	private GameObject _popupsContainer; //Field offset: 0xA0
	[SerializeField]
	private GameObject _logoutConfirmPopup; //Field offset: 0xA8
	[SerializeField]
	private GameObject _newsInfoPopup; //Field offset: 0xB0
	[SerializeField]
	private GameObject _faqPopup; //Field offset: 0xB8
	private bool 三世丛丄丐下丝丞丅; //Field offset: 0xC0

	private static bool 丕丄丌丟丘丙丞上丂
	{
		private get { } //Length: 64
	}

	public SettingsTabAccount() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Start() { }

	public void U_CloseFaq() { }

	public void U_CloseLogoutConfirm() { }

	public void U_CloseNewsInfo() { }

	public void U_LogoutCubicId() { }

	public void U_OpenCubicId() { }

	public void U_OpenFaq() { }

	public void U_OpenLogoutConfirm() { }

	public void U_OpenNewsInfo() { }

	public void U_ShowPrivatePolicy() { }

	public void U_ShowTermsOfUse() { }

	private void 丆东丞丛丐丕丄丕丗(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal static void 万丝丑丌丗丞一丅丄() { }

	private void 丈东丞丑丗丅东东丆() { }

	internal static void 下丏丘下丑丂丙丑万() { }

	[IteratorStateMachine(typeof(丟丝专七丙专丙丘丐))]
	private static IEnumerator 不丈丞一丘丕不七丌() { }

	private static bool 不丌世丘丂丅丕丙专() { }

	private void 丏丝东丈丙业且丐丝(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal static void 丗丒丘专东万世丗丕() { }

	[AsyncStateMachine(typeof(丞丒七丙丁专丁丘且))]
	private UniTask 且不丟下三丛丞丅丌() { }

	private void 且世东丐丈丘七七丗() { }

	private void 丘东丘不丛世上专丙(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丙上与丈丞丕丈与丒(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 业三丆丌不业不东丗() { }

	[IteratorStateMachine(typeof(丕下丛业上丗东丆丝))]
	private IEnumerator 业丑丂丑业且下丅一() { }

	private void 东不丞东丂不丄不丕() { }

}
