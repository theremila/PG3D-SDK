//Type is in global namespace

internal class LoopedScrollItemsUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丑丑且丗丒丆专下丛(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 丏丆世丑不丏丕丑不
	{
		public 上丕丂业丈丐七丆上 itemParams; //Field offset: 0x10

		public 丏丆世丑不丏丕丑不() { }

		internal bool 丈专丑业丛七七丕丂(InventoryItemView x) { }

	}

	[CompilerGenerated]
	private sealed class 丕业专不上丛丄丗世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LoopedScrollItemsUI <>4__this; //Field offset: 0x20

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
		public 丕业专不上丛丄丗世(int <>1__state) { }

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
	private Action 丆丌丑丅丁七丄丐东; //Field offset: 0x50
	[CompilerGenerated]
	private Action<上丕丂业丈丐七丆上> 丐丘七与丟丌丏丑不; //Field offset: 0x58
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
	[SerializeField]
	private LoopedScrollItemSelector itemSelector; //Field offset: 0x90
	[SerializeField]
	private InventoryItemView droppedItemView; //Field offset: 0x98
	[SerializeField]
	private List<UIRect> anchoredToScrollPanel; //Field offset: 0xA0
	[Header("Animation Settings")]
	public float startDelay; //Field offset: 0xA8
	public float timeStep; //Field offset: 0xAC
	public float finishDelay; //Field offset: 0xB0
	[Header("Scroll Settings")]
	public float maxScrollWidht; //Field offset: 0xB4
	public float finalLapsCount; //Field offset: 0xB8
	public float randomOffset; //Field offset: 0xBC
	public float distanceDelta; //Field offset: 0xC0
	public float scrollSpeed; //Field offset: 0xC4
	public float scrollAcceleration; //Field offset: 0xC8
	private List<上丕丂业丈丐七丆上> 丂丐丅丗丕万丈丏下; //Field offset: 0xD0
	private List<上丕丂业丈丐七丆上> 与丂丒下七三上且丁; //Field offset: 0xD8
	private List<InventoryItemView> 丒不丒丑一丆上丟丝; //Field offset: 0xE0
	private List<InventoryItemView> 一不丄下丐丟万丄丕; //Field offset: 0xE8
	private float 下丐丝业丏与上丄丈; //Field offset: 0xF0
	private Coroutine 丏丐丌丁丈且丟丐丅; //Field offset: 0xF8
	private InventoryItemView 上世业且丁丝且丆丘; //Field offset: 0x100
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

	internal event Action<上丕丂业丈丐七丆上> 丐丘七与丟丌丏丑不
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

	public LoopedScrollItemsUI() { }

	public void SetFinalTargetPosition() { }

	internal void 七丌丙丆丌丄丈丑丕(List<上丕丂业丈丐七丆上> 七三与丈丑丒七七丗) { }

	[CompilerGenerated]
	internal void 丅东且万丞与丐丈且(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 万丄一业丟丙丆专丄(Action<上丕丂业丈丐七丆上> 丞丟丙丅下万丒丙七) { }

	private void 丈丂七七丂与丅与不() { }

	private void 下丐丒且丈丅不丟丄() { }

	private void 丐且世万丏世丘一丌() { }

	private void 丒丁万丄与丕一专丆() { }

	private float 丒世丁丁专丌业丄世(InventoryItemView 上世业且丁丝且丆丘) { }

	[CompilerGenerated]
	internal void 专三丂万丝丐丙一丆(Action 丞丟丙丅下万丒丙七) { }

	private void 专丞丁东与专不丄丏() { }

	[CompilerGenerated]
	internal void 丗业三一且不丙丒三(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丕丗丌丄且丂东丄上(Action 丞丟丙丅下万丒丙七) { }

	internal void 世丅专与且万丌丗七(List<上丕丂业丈丐七丆上> 丗下一东丒丟丙七东) { }

	private void 世丛丐不丒丅丗不一() { }

	[CompilerGenerated]
	internal void 丙丄丈丗丏丄且世三(Action<上丕丂业丈丐七丆上> 丞丟丙丅下万丒丙七) { }

	private void 业丕丛上上业且丌不() { }

	private float 丝丞世三下丗丏丟丆() { }

	private void 丞丅一东且丑东上东(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	[IteratorStateMachine(typeof(丕业专不上丛丄丗世))]
	private IEnumerator 丟七万丄丏丈丘丗丛() { }

}
