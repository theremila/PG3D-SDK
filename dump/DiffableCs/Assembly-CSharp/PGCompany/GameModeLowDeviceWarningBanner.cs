namespace PGCompany;

internal class GameModeLowDeviceWarningBanner : BannerWindow
{
	public enum 丒丛丗不丛丞万与业 : int
	{
		None = 0,
		Warning = 1,
		Block = 2,
	}

	[CompilerGenerated]
	private sealed class 丝三丑丑丄丛丕丗丘 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丝三丑丑丄丛丕丗丘(int <>1__state) { }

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

	internal static HashSet<String> 世一丁丅丑丁丌丂丘; //Field offset: 0x0
	internal static HashSet<String> 丌下丆一丘专丌七丗; //Field offset: 0x8
	internal static bool 万丑业丟丏丆丞一丞; //Field offset: 0x10
	internal static bool 不丌丁丝世丘丆东业; //Field offset: 0x11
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
	private IDisposable 丛专业丁不万丝三丞; //Field offset: 0x1D8
	private TaskCompletionSource<Boolean> 丛丗丕丞丞丘丈丕与; //Field offset: 0x1E0

	internal Task 丗丒丄一上世丐东世
	{
		internal get { } //Length: 64
	}

	public GameModeLowDeviceWarningBanner() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_ContinueClose() { }

	public void U_JustClose() { }

	private void 七一万丆专世专丛丝() { }

	internal static ValueTuple<Boolean, 丒丛丗不丛丞万与业> 七业丅丏丄丁三且东(业与东丞七丛万且丝 与下丝专丒上丅业丙, SceneInfo 三一丒丌丐万下与业, bool 万下丈丐丆万东万业) { }

	private static void 丈丂一丕业丗丆世世() { }

	private static bool 上丐丒专专丈丗丗一(业与东丞七丛万且丝 与下丝专丒上丅业丙, SceneInfo 三一丒丌丐万下与业, bool 万下丈丐丆万东万业) { }

	[IteratorStateMachine(typeof(丝三丑丑丄丛丕丗丘))]
	internal static IEnumerator 下丁丟丟丐丁丙丂且(Task 三丛与世业上丅丂丂, Action 丗丏且上七丑丂丒专) { }

	private static int 不丛万下丗且世世不() { }

	private static bool 丑丛丙专与万丈万丙(业与东丞七丛万且丝 与下丝专丒上丅业丙, SceneInfo 三一丒丌丐万下与业) { }

	internal static bool 丕丅丝丗丛丞丌世且(业与东丞七丛万且丝 与下丝专丒上丅业丙, SceneInfo 三一丒丌丐万下与业, bool 万下丈丐丆万东万业, Action 世万世丝三业丗丂丕) { }

	private void 丙丏东丘东业丛丞丏() { }

	internal Task 业丞丆丏丐三七丑丁() { }

	private static void 丝上下丆且三丘丞世() { }

}
