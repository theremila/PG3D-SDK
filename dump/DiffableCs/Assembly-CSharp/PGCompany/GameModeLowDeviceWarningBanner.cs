namespace PGCompany;

internal class GameModeLowDeviceWarningBanner : BannerWindow
{
	[CompilerGenerated]
	private sealed class 上丛东丆东丈丐丗下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task continuePromise; //Field offset: 0x20
		public Action action; //Field offset: 0x28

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
		public 上丛东丆东丈丐丗下(int <>1__state) { }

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

	public enum 丏丝丙不丄与下丞专 : int
	{
		None = 0,
		Warning = 1,
		Block = 2,
	}

	internal static HashSet<String> 丌世丙上丑丏丈且与; //Field offset: 0x0
	internal static HashSet<String> 丅丂丕上丆不一一丛; //Field offset: 0x8
	internal static bool 丆丅丛丂下丕丑与丂; //Field offset: 0x10
	internal static bool 丂丌下丞丘下丏丛丄; //Field offset: 0x11
	[SerializeField]
	private UILabel _messageLabel; //Field offset: 0x1A0
	[SerializeField]
	private UILabel _bottomLabel; //Field offset: 0x1A8
	[SerializeField]
	private UIToggle _notShowAgainToggle; //Field offset: 0x1B0
	[SerializeField]
	private GameObject _notShowAgainToggleGo; //Field offset: 0x1B8
	[SerializeField]
	private GameObject _buttonOkWarningType; //Field offset: 0x1C0
	[SerializeField]
	private GameObject _buttonOkBlockType; //Field offset: 0x1C8
	[SerializeField]
	private GameObject _buttonContinueWarningType; //Field offset: 0x1D0
	private IDisposable 丟一丟丒业丒丛丈丟; //Field offset: 0x1D8
	private TaskCompletionSource<Boolean> 丝丏专丟丐专丗一东; //Field offset: 0x1E0

	internal Task 丒七三丒丂世专丄世
	{
		internal get { } //Length: 64
	}

	public GameModeLowDeviceWarningBanner() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_ContinueClose() { }

	public void U_JustClose() { }

	[IteratorStateMachine(typeof(上丛东丆东丈丐丗下))]
	internal static IEnumerator 丁下东且七下丛丞丆(Task 丆丂丄东丅丏丁丝丞, Action 七丏与七丆丐丞丞下) { }

	internal Task 七丅丕丁东业一丏丈() { }

	internal static ValueTuple<Boolean, 丏丝丙不丄与下丞专> 丅万丘万丐丟丁丐下(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, SceneInfo 丂上丂丑丝丂丛上丅, bool 丗丌专丗丒丆一上丙) { }

	private static void 万丒丗丂丌丘丒东丞() { }

	private static bool 万业丑东丂下一丑下(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, SceneInfo 丂上丂丑丝丂丛上丅, bool 丗丌专丗丒丆一上丙) { }

	private void 丏三下丑且不丁丂与() { }

	internal static bool 丐与丙业丂丄万与丏(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, SceneInfo 丂上丂丑丝丂丛上丅, bool 丗丌专丗丒丆一上丙, Action 丏丅丗丝上丟丈丒丄) { }

	private static int 世世丛丕丙丏不一丘() { }

	private static bool 丘丈丅丒丆七丌丝丏(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, SceneInfo 丂上丂丑丝丂丛上丅) { }

	private static void 丝丅丕丛业世万丕下() { }

	private void 丟丁丕丛丘丘专丒丂() { }

}
