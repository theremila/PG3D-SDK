namespace PGCompany;

public class FreePlayTasksViewWindow : MonoBehaviour, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丄丌丈丄丘与业丕丄, Int32> <>9__37_0; //Field offset: 0x8
		public static Func<丄丌丈丄丘与业丕丄, String> <>9__37_1; //Field offset: 0x10
		public static Func<丄丌丈丄丘与业丕丄, Boolean> <>9__38_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 一丒丘丂上万七丒丗(丄丌丈丄丘与业丕丄 x) { }

		internal int 丐东丏丛东丝不七丈(丄丌丈丄丘与业丕丄 x) { }

		internal string 专万丅业丘丏丝丄丘(丄丌丈丄丘与业丕丄 x) { }

	}

	public class VisualGameTask
	{
		[SerializeField]
		internal FreePlayTaskInstanceView taskView; //Field offset: 0x10
		internal 丄丌丈丄丘与业丕丄 gameTask; //Field offset: 0x18

		public VisualGameTask() { }

	}

	[CompilerGenerated]
	private sealed class 万丏与丑下东丑丁丈
	{
		public List<String> gameTaskByUiOrder; //Field offset: 0x10
		public List<丄丌丈丄丘与业丕丄> newOrder; //Field offset: 0x18

		public 万丏与丑下东丑丁丈() { }

		internal bool 丑丄丘丄丗丞丞且丌(丄丌丈丄丘与业丕丄 x) { }

	}

	[CompilerGenerated]
	private sealed class 丈万丒丅与一不专业
	{
		public 丄丌丈丄丘与业丕丄 completedTask; //Field offset: 0x10

		public 丈万丒丅与一不专业() { }

		internal bool 丆丗与丗丙上下东一(VisualGameTask x) { }

	}

	[CompilerGenerated]
	private sealed class 上丒丅丆业丛丘下一
	{
		public int i; //Field offset: 0x10
		public 万丏与丑下东丑丁丈 CS$<>8__locals1; //Field offset: 0x18

		public 上丒丅丆业丛丘下一() { }

		internal bool 丄丗丄丕丟丝丌丕不(丄丌丈丄丘与业丕丄 x) { }

		internal bool 与丝丗世丗丁丟万丒(丄丌丈丄丘与业丕丄 x) { }

	}

	[CompilerGenerated]
	private sealed class 与一不不丂且丐丆丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与一不不丂且丐丆丝(int <>1__state) { }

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
	private sealed class 世丌丛丌丄丘丈且上
	{
		public 丄丌丈丄丘与业丕丄 x; //Field offset: 0x10

		public 世丌丛丌丄丘丈且上() { }

		internal bool 丅专丗丅丐不丑不丑(丄丌丈丄丘与业丕丄 y) { }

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
	internal bool 世丝且与一三三上丗; //Field offset: 0xA0
	private bool 世上下丞东丐丕三丏; //Field offset: 0xA1
	private List<String> 丝下下丄丏万丆业丒; //Field offset: 0xA8
	private bool 丟上丂三业丅丝丅丝; //Field offset: 0xB0
	private IDisposable 专上业且专丐专一丄; //Field offset: 0xB8

	public bool 下东丆丑丞丗丑丄丄
	{
		 get { } //Length: 125
	}

	public bool 丕丒丞丘丅丆七万丗
	{
		 get { } //Length: 8
	}

	public FreePlayTasksViewWindow() { }

	public bool CheckTapOnWidgets(Vector3 丁丂丆丗且丂丘东丁) { }

	public override void Dispose() { }

	public bool get_TasksIsActive() { }

	public bool get_WindowEnabled() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ClickSwapTasks() { }

	public void U_ToggleVisibleWindow() { }

	private void Update() { }

	private List<丄丌丈丄丘与业丕丄> 一丂丝丕且专丂丞丙(List<丄丌丈丄丘与业丕丄> 丛丕丄丝世与与丄丙, List<String> 丛丆丗丈三丙丑丒三) { }

	[CompilerGenerated]
	private void 丁丞丐丛东丝丕丝不() { }

	private bool 丂七丆丗不丝丏七丘() { }

	internal void 丆世丘丛丘三丐专丞() { }

	private void 丈丏丑且丈一丏上丁() { }

	private void 丑丛丙丏丄丘下丒丞(丄丌丈丄丘与业丕丄 丕世上丌丆丌丑丆且) { }

	private void 丒万下上丕丒三丙专() { }

	private bool 丒三丈丏丗丐业专三(丄丌丈丄丘与业丕丄 三一丄三丏丌与且丞) { }

	private bool 丒三丈丏丗丐业专三(丄丌丈丄丘与业丕丄 三一丄三丏丌与且丞, int 丏丄不业丟专丒下下) { }

	private void 专世丟七丙丗业一丝(丄丌丈丄丘与业丕丄 丒丘丙丘丏丒丕丒丐) { }

	[IteratorStateMachine(typeof(与一不不丂且丐丆丝))]
	private IEnumerator 且专丙上东丑丟一世(bool 丌丐丝丗丘不丗丂丛) { }

	internal void 丘与业丛丞丘万丆七(丄丌丈丄丘与业丕丄 丅丂丅丌丈丁丄丞丟, FreePlayTaskInstanceView 丟丌与东世丟丛东丝) { }

	private void 东丌业业丕业一丕业(丄丌丈丄丘与业丕丄 丘丆三七丂业世万丙) { }

	private void 东业丗业七丛丗丕不() { }

}
