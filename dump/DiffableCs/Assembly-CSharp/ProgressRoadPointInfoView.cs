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
	private sealed class 七丄一与丞不东丞丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<丕七世丏万丙丅与丐> pointsData; //Field offset: 0x20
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
		public 七丄一与丞不东丞丗(int <>1__state) { }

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
	private static Action 丄丟上丘丗下丟丁一; //Field offset: 0x0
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
	private IDisposable 下丞专一业丙世丝丂; //Field offset: 0xB0
	private Coroutine 丙一上丐丝丐不丌上; //Field offset: 0xB8

	internal static event Action 丄丟上丘丗下丟丁一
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

	public void Show(丕七世丏万丙丅与丐 丞丈且一与丌且丝业, bool 专三丟丂东丕丞且下) { }

	public void Show(List<丕七世丏万丙丅与丐> 七丂丆东与丙业上下, bool 专三丟丂东丕丞且下) { }

	[CompilerGenerated]
	internal static void 丆丅丈一世七东丘丘(Action 丞丟丙丅下万丒丙七) { }

	private void 三丌丒且丑丒丏上丒(List<ScaleSettings> 丘丑专万一丂一不丐, Transform 丌丝且与丘丑丆七不, int 丗丟世下不不丂丄丁) { }

	[IteratorStateMachine(typeof(七丄一与丞不东丞丗))]
	private IEnumerator 三东七丐与下丅丛丝(List<丕七世丏万丙丅与丐> 七丂丆东与丙业上下, bool 专三丟丂东丕丞且下) { }

	[CompilerGenerated]
	internal static void 丏下丁下丛丛且丂与(Action 丞丟丙丅下万丒丙七) { }

}
