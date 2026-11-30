//Type is in global namespace

internal sealed class ProgressRoadPointInfoView : PGBehaviour
{
	public class ScaleSettings
	{
		public int itemsCount; //Field offset: 0x10
		public float scale; //Field offset: 0x14
		public float position; //Field offset: 0x18

		public ScaleSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丘丞丘丛丑且不丘丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<下丕丄丒丄上一丑丒> pointsData; //Field offset: 0x20
		public ProgressRoadPointInfoView <>4__this; //Field offset: 0x28
		public bool showRewards; //Field offset: 0x30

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
		public 丘丞丘丛丑且不丘丝(int <>1__state) { }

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
	private static Action 且丅不业丝东丒丙专; //Field offset: 0x0
	[SerializeField]
	private UILabel headerLabel; //Field offset: 0x50
	[SerializeField]
	private ProgressRoadPointNewItemsView itemsView; //Field offset: 0x58
	[SerializeField]
	private ProgressRoadPointNewContentView contentView; //Field offset: 0x60
	[SerializeField]
	private ProgressRoadPointRewardsView rewardsView; //Field offset: 0x68
	[SerializeField]
	private WidgetLayout contentViewsLayout; //Field offset: 0x70
	[SerializeField]
	private ScrollViewHelper weaponsScroll; //Field offset: 0x78
	[SerializeField]
	private List<ScrollViewHelper> scrollHelpers; //Field offset: 0x80
	[SerializeField]
	private string lockedHeaderKey; //Field offset: 0x88
	[SerializeField]
	private string unlockedHeaderKey; //Field offset: 0x90
	[SerializeField]
	private float stepDelay; //Field offset: 0x98
	[SerializeField]
	private List<ScaleSettings> scaleSettings; //Field offset: 0xA0
	[SerializeField]
	private List<ScaleSettings> scaleSettingsModes; //Field offset: 0xA8
	private IDisposable 丗丟丐七下不丆丅丕; //Field offset: 0xB0
	private Coroutine 丈下丐业丆丝丑丄上; //Field offset: 0xB8

	internal static event Action 且丅不业丝东丒丙专
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	public ProgressRoadPointInfoView() { }

	public void Hide() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Show(下丕丄丒丄上一丑丒 丐下业丞丞丏且东万, bool 丅万丅不丘一三东丙) { }

	public void Show(List<下丕丄丒丄上一丑丒> 且丞一丛专丁丟丟丈, bool 丅万丅不丘一三东丙) { }

	[CompilerGenerated]
	internal static void 七业且丄与丏丂一丐(Action 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丘丞丘丛丑且不丘丝))]
	private IEnumerator 丐丄丝丝丄丅丝丐丆(List<下丕丄丒丄上一丑丒> 且丞一丛专丁丟丟丈, bool 丅万丅不丘一三东丙) { }

	private void 丕丑丞丅丅丞业丐丅(List<ScaleSettings> 丗丂专专上丕丘丞丙, Transform 丆丘丒丗丟丒不专丌, int 且丌丑丟丟一世不丙) { }

	[CompilerGenerated]
	internal static void 丛丐丕东专不丏丗丏(Action 丞丟丟上七丗不下丐) { }

}
