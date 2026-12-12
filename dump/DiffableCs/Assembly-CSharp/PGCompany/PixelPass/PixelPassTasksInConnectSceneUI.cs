namespace PGCompany.PixelPass;

internal sealed class PixelPassTasksInConnectSceneUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丞丁丙专东丌丟丕业, Boolean> <>9__12_0; //Field offset: 0x8
		public static Predicate<丞丁丙专东丌丟丕业> <>9__12_1; //Field offset: 0x10
		public static Func<丞丁丙专东丌丟丕业, Boolean> <>9__12_2; //Field offset: 0x18
		public static Func<丞丁丙专东丌丟丕业, Boolean> <>9__12_3; //Field offset: 0x20
		public static Func<丞丁丙专东丌丟丕业, Boolean> <>9__12_4; //Field offset: 0x28
		public static Func<丞丁丙专东丌丟丕业, Boolean> <>9__12_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 丅丑丛丏世丙丄万丄(丞丁丙专东丌丟丕业 task) { }

		internal bool 丈业丁丑丙丏丘丂丑(丞丁丙专东丌丟丕业 task) { }

		internal bool 丑专丏丟丟与专丒丈(丞丁丙专东丌丟丕业 task) { }

		internal bool 专东丈且下丁万丌丅(丞丁丙专东丌丟丕业 task) { }

		internal bool 丘丂上上七丅丏丘丂(丞丁丙专东丌丟丕业 task) { }

		internal bool 丘丅丁丌丛丘世丘七(丞丁丙专东丌丟丕业 task) { }

	}

	[CompilerGenerated]
	private sealed class 丟丗业丝三丘丗一与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PixelPassTasksInConnectSceneUI <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丟丗业丝三丘丗一与(int <>1__state) { }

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
	private GameObject _buyPremiumGO; //Field offset: 0x50
	[SerializeField]
	private GameObject _lockGO; //Field offset: 0x58
	[SerializeField]
	private UILabel _lockLabel; //Field offset: 0x60
	[SerializeField]
	private PixelPassTaskView _taskView; //Field offset: 0x68
	[SerializeField]
	private float _seconds; //Field offset: 0x70
	[SerializeField]
	private GuiApplyersGroup _guiApplyersGroup; //Field offset: 0x78
	private 丕丞丙丆专七且丁丝 丈丂丞业丑上丞丑丒; //Field offset: 0x80
	private Coroutine 一丅丛丘丝丁丈丘丈; //Field offset: 0x88
	private List<丞丁丙专东丌丟丕业> 丙丝丗丟丈丅丌七与; //Field offset: 0x90
	private 丞丁丙专东丌丟丕业 下下世丅万丁七丄万; //Field offset: 0x98
	private int 且丕一专丟丏丛上丘; //Field offset: 0xA0

	public PixelPassTasksInConnectSceneUI() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToBuyPremium() { }

	public void U_GoToTask() { }

	private void 一一专丂专丐专丘丙(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丆且丐丏丑丟丒不丒() { }

	private void 不不丁丄丗丙丒丁丂() { }

	private void 丒丁万丄与丕一专丆() { }

	[IteratorStateMachine(typeof(丟丗业丝三丘丗一与))]
	private IEnumerator 丗东上丂丝丘丑丒且() { }

}
