namespace PGCompany;

public class FreePlayTasksViewWindow : MonoBehaviour, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丂丟丟一七丄丌且丘, Int32> <>9__37_0; //Field offset: 0x8
		public static Func<丂丟丟一七丄丌且丘, String> <>9__37_1; //Field offset: 0x10
		public static Func<丂丟丟一七丄丌且丘, Boolean> <>9__38_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 专丝丌丐万丙丒丞业(丂丟丟一七丄丌且丘 x) { }

		internal bool 丘丈业丑丅丐三丑丙(丂丟丟一七丄丌且丘 x) { }

		internal string 丟丛丐且丅上丌丛七(丂丟丟一七丄丌且丘 x) { }

	}

	public class VisualGameTask
	{
		[SerializeField]
		internal FreePlayTaskInstanceView taskView; //Field offset: 0x10
		internal 丂丟丟一七丄丌且丘 gameTask; //Field offset: 0x18

		public VisualGameTask() { }

	}

	[CompilerGenerated]
	private sealed class 一专丅不不七丑丌万
	{
		public int i; //Field offset: 0x10
		public 东专丐丗万丗丂上丛 CS$<>8__locals1; //Field offset: 0x18

		public 一专丅不不七丑丌万() { }

		internal bool 丙世丁丆丛丈丞不丏(丂丟丟一七丄丌且丘 x) { }

		internal bool 业专丘万丒丑万万丞(丂丟丟一七丄丌且丘 x) { }

	}

	[CompilerGenerated]
	private sealed class 下丈业与不丙丒丟七
	{
		public 丂丟丟一七丄丌且丘 completedTask; //Field offset: 0x10

		public 下丈业与不丙丒丟七() { }

		internal bool 上世专不丂三三丌丄(VisualGameTask x) { }

	}

	[CompilerGenerated]
	private sealed class 且与丟丅丘万丆丛丁
	{
		public 丂丟丟一七丄丌且丘 x; //Field offset: 0x10

		public 且与丟丅丘万丆丛丁() { }

		internal bool 丒丆丙丄丟丒东专业(丂丟丟一七丄丌且丘 y) { }

	}

	[CompilerGenerated]
	private sealed class 且业七丅丌业与丑东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool newTasksIsActive; //Field offset: 0x20
		public FreePlayTasksViewWindow <>4__this; //Field offset: 0x28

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
		public 且业七丅丌业与丑东(int <>1__state) { }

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
	private sealed class 东专丐丗万丗丂上丛
	{
		public List<String> gameTaskByUiOrder; //Field offset: 0x10
		public List<丂丟丟一七丄丌且丘> newOrder; //Field offset: 0x18

		public 东专丐丗万丗丂上丛() { }

		internal bool 丝丘丗专下丙下丆专(丂丟丟一七丄丌且丘 x) { }

	}

	public GameObject buttonDisabledChangeTasks; //Field offset: 0x20
	public GameObject taskWindowButton; //Field offset: 0x28
	public GameObject taskWindow; //Field offset: 0x30
	public GameObject alert; //Field offset: 0x38
	public string swapCountKey; //Field offset: 0x40
	public string swapDelayKey; //Field offset: 0x48
	public GameObject _disabledStateRefreshButton; //Field offset: 0x50
	public UILabel _refreshTimer; //Field offset: 0x58
	public UILabel _refreshCount; //Field offset: 0x60
	[SerializeField]
	internal List<VisualGameTask> taskViews; //Field offset: 0x68
	[SerializeField]
	private int _alertProgrssStepDrive; //Field offset: 0x70
	[SerializeField]
	private int _alertProgrssStepWalk; //Field offset: 0x74
	[SerializeField]
	private int _alertProgrssStepKill; //Field offset: 0x78
	[SerializeField]
	internal float delayBtwShowNext; //Field offset: 0x7C
	[SerializeField]
	internal float delayBeforeRerollShow; //Field offset: 0x80
	[SerializeField]
	internal float delayAfterDone; //Field offset: 0x84
	[SerializeField]
	private List<TapOnThisWidgetCheckUI> tapWidgetChecks; //Field offset: 0x88
	[SerializeField]
	private DialogWindowController _refreshDialog; //Field offset: 0x90
	[SerializeField]
	private SimpleTweenePlayer _refreshTasksTweenPlayer; //Field offset: 0x98
	internal bool 世不丙东丕丂丕丑业; //Field offset: 0xA0
	private bool 丆东丁丆丝下业丆丑; //Field offset: 0xA1
	private List<String> 丅丒丁下丞丞丙丝万; //Field offset: 0xA8
	private bool 且三与丝丑丑丙丞丁; //Field offset: 0xB0
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0xB8

	public bool 与一丌专丌一且丕丗
	{
		 get { } //Length: 125
	}

	public bool 业业丑一丆业专丄丅
	{
		 get { } //Length: 8
	}

	public FreePlayTasksViewWindow() { }

	public bool CheckTapOnWidgets(Vector3 丛丌丕不丟丛丙万七) { }

	public override void Dispose() { }

	public bool get_TasksIsActive() { }

	public bool get_WindowEnabled() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ClickSwapTasks() { }

	public void U_ToggleVisibleWindow() { }

	private void Update() { }

	private List<丂丟丟一七丄丌且丘> 万丟一丌且丅丆七丈(List<丂丟丟一七丄丌且丘> 丁世丒丐丙且丅丏丑, List<String> 丙业丕丑七不丗丗丂) { }

	[CompilerGenerated]
	private void 三丛丐丙七三丆丆丌() { }

	private bool 三东东丙专丑丂三专() { }

	private void 丌丈七丁七不丟上上() { }

	internal void 丑丄不丏东丈丛丝丁() { }

	internal void 丗不且丞丅七下丝丐(丂丟丟一七丄丌且丘 丅东丆丟丄丞丕丆丗, FreePlayTaskInstanceView 丙丌丞七与丛专丑业) { }

	private void 丗与上丞与丘丄丅业(丂丟丟一七丄丌且丘 且丄丐丄丒丌东丙万) { }

	private void 世丈丐上丞丙丞上不() { }

	private bool 丘丙与丞专丏丈丟丗(丂丟丟一七丄丌且丘 东七丕下下且丟东一) { }

	private bool 丘丙与丞专丏丈丟丗(丂丟丟一七丄丌且丘 东七丕下下且丟东一, int 丟业丙丞丒且丈与丙) { }

	private void 丘丟丗丑世丛丝与丘(丂丟丟一七丄丌且丘 东丛上丅业丅世丝一) { }

	private void 丙一下丅七下三世丄() { }

	[IteratorStateMachine(typeof(且业七丅丌业与丑东))]
	private IEnumerator 业丂丗不一不不专丒(bool 三下丌丈丅专七专丘) { }

	private void 丟丂上下万七且且且(丂丟丟一七丄丌且丘 一专丂丏丝丞与不丐) { }

}
