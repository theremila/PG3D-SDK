namespace PGCompany.PixelPass;

internal sealed class PixelPassTasksInConnectSceneUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丐丝丐丂一不丌丐丏, Boolean> <>9__12_0; //Field offset: 0x8
		public static Predicate<丐丝丐丂一不丌丐丏> <>9__12_1; //Field offset: 0x10
		public static Func<丐丝丐丂一不丌丐丏, Boolean> <>9__12_2; //Field offset: 0x18
		public static Func<丐丝丐丂一不丌丐丏, Boolean> <>9__12_3; //Field offset: 0x20
		public static Func<丐丝丐丂一不丌丐丏, Boolean> <>9__12_4; //Field offset: 0x28
		public static Func<丐丝丐丂一不丌丐丏, Boolean> <>9__12_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 下东一丐与丄上丌与(丐丝丐丂一不丌丐丏 task) { }

		internal bool 不丅丐三丞丆世丌丄(丐丝丐丂一不丌丐丏 task) { }

		internal bool 丙丏丟丑丏丌丞丌不(丐丝丐丂一不丌丐丏 task) { }

		internal bool 丙丕七下丏丏丏丌业(丐丝丐丂一不丌丐丏 task) { }

		internal bool 业丑丙世丟丅丙丛丏(丐丝丐丂一不丌丐丏 task) { }

		internal bool 东业丑丟丒丝且东丑(丐丝丐丂一不丌丐丏 task) { }

	}

	[CompilerGenerated]
	private sealed class 丕丘丝丂丅丞丕万丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丕丘丝丂丅丞丕万丛(int <>1__state) { }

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
	private 丒丏专下一丅丆上丐 丗丄丅丛与下丑丛丆; //Field offset: 0x80
	private Coroutine 丂丂丅丈专专万专丘; //Field offset: 0x88
	private List<丐丝丐丂一不丌丐丏> 世丂丂与丒丌丕丏丗; //Field offset: 0x90
	private 丐丝丐丂一不丌丐丏 且丈与三丐丌三丛且; //Field offset: 0x98
	private int 不且丘丕万丏万丄丙; //Field offset: 0xA0

	public PixelPassTasksInConnectSceneUI() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToBuyPremium() { }

	public void U_GoToTask() { }

	private void 万且一专丂丟世三与() { }

	private void 三丄丕丟丕三业丞丝() { }

	private void 下上丟丞丆一三东与() { }

	private void 丏且丅专丈丁万且一(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[IteratorStateMachine(typeof(丕丘丝丂丅丞丕万丛))]
	private IEnumerator 丟专丄丒丝丈且下丑() { }

}
