//Type is in global namespace

internal sealed class LoopedScrollRewardsUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丑丄丗丞丈且丅三三(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 业且丟丘丞丂且七丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LoopedScrollRewardsUI <>4__this; //Field offset: 0x20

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
		public 业且丟丘丞丂且七丛(int <>1__state) { }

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
	private sealed class 丛丂上丗丕丐丝丑与
	{
		public 专丗三丛丗不丟且专 item; //Field offset: 0x10

		public 丛丂上丗丕丐丝丑与() { }

		internal bool 丈专丑业丛七七丕丂(LootBoxRewardView x) { }

	}

	[CompilerGenerated]
	private Action 丆丌丑丅丁七丄丐东; //Field offset: 0x50
	[CompilerGenerated]
	private Action<专丗三丛丗不丟且专> 丐丘七与丟丌丏丑不; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丛丑丗丙丄专专丆万; //Field offset: 0x60
	[SerializeField]
	private MiniPoolMonoBehaviour itemViewPool; //Field offset: 0x68
	[SerializeField]
	private UIPanel scrollPanel; //Field offset: 0x70
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x78
	[SerializeField]
	private Transform scrollContent; //Field offset: 0x80
	[SerializeField]
	private UIWrapContent wrapContent; //Field offset: 0x88
	public LoopedScrollItemSelector itemSelector; //Field offset: 0x90
	[SerializeField]
	private LootBoxRewardView droppedItemView; //Field offset: 0x98
	[SerializeField]
	private List<UIRect> anchoredToScrollPanel; //Field offset: 0xA0
	[Header("Animation Settings")]
	public float startDelay; //Field offset: 0xA8
	public float timeStep; //Field offset: 0xAC
	public float showDroppedTime; //Field offset: 0xB0
	public float finishDelay; //Field offset: 0xB4
	[Header("Scroll Settings")]
	public float maxScrollWidht; //Field offset: 0xB8
	public float finalLapsCount; //Field offset: 0xBC
	public float randomOffset; //Field offset: 0xC0
	public float distanceDelta; //Field offset: 0xC4
	public float scrollSpeed; //Field offset: 0xC8
	public float scrollAcceleration; //Field offset: 0xCC
	private List<专丗三丛丗不丟且专> 丂丄丕丈丏丙丟丌专; //Field offset: 0xD0
	private List<专丗三丛丗不丟且专> 与丂丒下七三上且丁; //Field offset: 0xD8
	private List<LootBoxRewardView> 丒不丒丑一丆上丟丝; //Field offset: 0xE0
	private List<LootBoxRewardView> 一不丄下丐丟万丄丕; //Field offset: 0xE8
	private float 下丐丝业丏与上丄丈; //Field offset: 0xF0
	private Coroutine 丏丐丌丁丈且丟丐丅; //Field offset: 0xF8
	private LootBoxRewardView 上世业且丁丝且丆丘; //Field offset: 0x100
	private Nullable<Vector3> 丁与上丟丈丗东丅万; //Field offset: 0x108
	private Nullable<Vector3> 丙与丈丅丞三上丄业; //Field offset: 0x118
	private float 万一三丕丝丛东丝丘; //Field offset: 0x128

	internal event Action 丆丌丑丅丁七丄丐东
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<专丗三丛丗不丟且专> 丐丘七与丟丌丏丑不
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action 丛丑丗丙丄专专丆万
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public LoopedScrollRewardsUI() { }

	public void SetFinalTargetPosition() { }

	[CompilerGenerated]
	private void 一丕丒丆丐与丂丁七() { }

	internal void 七丌丙丆丌丄丈丑丕(专丗三丛丗不丟且专 三丕丝丈丞丟丞丂与) { }

	internal void 七丌丙丆丌丄丈丑丕(List<专丗三丛丗不丟且专> 七三与丈丑丒七七丗) { }

	[CompilerGenerated]
	internal void 丅东且万丞与丐丈且(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 万丄一业丟丙丆专丄(Action<专丗三丛丗不丟且专> 丞丟丙丅下万丒丙七) { }

	private void 丈丂七七丂与丅与不() { }

	private void 下丐丒且丈丅不丟丄() { }

	private void 丐且世万丏世丘一丌() { }

	private void 丒丁万丄与丕一专丆() { }

	private float 丒世丁丁专丌业丄世(LootBoxRewardView 上世业且丁丝且丆丘) { }

	[CompilerGenerated]
	internal void 专三丂万丝丐丙一丆(Action 丞丟丙丅下万丒丙七) { }

	internal void 专丞丁东与专不丄丏() { }

	[CompilerGenerated]
	internal void 丗业三一且不丙丒三(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丕丗丌丄且丂东丄上(Action 丞丟丙丅下万丒丙七) { }

	internal void 世丅专与且万丌丗七(List<专丗三丛丗不丟且专> 与万丒东东丗丕下丑) { }

	private void 世丛丐不丒丅丗不一() { }

	[CompilerGenerated]
	internal void 丙丄丈丗丏丄且世三(Action<专丗三丛丗不丟且专> 丞丟丙丅下万丒丙七) { }

	private void 业丕丛上上业且丌不() { }

	private float 丝丞世三下丗丏丟丆() { }

	private void 丞丅一东且丑东上东(专丗三丛丗不丟且专 三丕丝丈丞丟丞丂与) { }

	[IteratorStateMachine(typeof(业且丟丘丞丂且七丛))]
	private IEnumerator 丟七万丄丏丈丘丗丛() { }

}
