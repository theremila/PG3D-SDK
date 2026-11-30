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

		internal void 丗丌丌丟东且丁丟丝(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 不业丁丏丂丁丄丅丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 不业丁丏丂丁丄丅丈(int <>1__state) { }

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
	private sealed class 丕专三丘万且上丆丅
	{
		public 丂七丙丟丛东丄丑丑 itemParams; //Field offset: 0x10

		public 丕专三丘万且上丆丅() { }

		internal bool 七专上丄东七丟丏丘(InventoryItemView x) { }

	}

	[CompilerGenerated]
	private Action 与业丞丗丕丗丞世丒; //Field offset: 0x50
	[CompilerGenerated]
	private Action<丂七丙丟丛东丄丑丑> 丆业丆东丞丐三丂丞; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丆不丗丏丞与丏丘三; //Field offset: 0x60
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
	private List<丂七丙丟丛东丄丑丑> 丒东丕丘丗丅丐丛丁; //Field offset: 0xD0
	private List<丂七丙丟丛东丄丑丑> 丝丙东丏丒丏丙丅不; //Field offset: 0xD8
	private List<InventoryItemView> 下丁专丞丂丒丙丄丈; //Field offset: 0xE0
	private List<InventoryItemView> 丒丆丆东且不丕丆丏; //Field offset: 0xE8
	private float 下专世丌丝上丒丑丞; //Field offset: 0xF0
	private Coroutine 丕丐丛丒丆一丝与丌; //Field offset: 0xF8
	private InventoryItemView 下丑丞丛丛丏世丐丆; //Field offset: 0x100
	private Nullable<Vector3> 丏三丑七世丑丏上世; //Field offset: 0x108
	private Nullable<Vector3> 专丂丕丟丅丅丘专丗; //Field offset: 0x118
	private float 丙且东丆丌丐丁丄三; //Field offset: 0x128

	internal event Action 丆不丗丏丞与丏丘三
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<丂七丙丟丛东丄丑丑> 丆业丆东丞丐三丂丞
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action 与业丞丗丕丗丞世丒
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public LoopedScrollItemsUI() { }

	public void SetFinalTargetPosition() { }

	internal void 七丌且一业丒七下丌(List<丂七丙丟丛东丄丑丑> 丏万专丑丒丗万世丐) { }

	private float 丅丂万丁业业上丟丗(InventoryItemView 下丑丞丛丛丏世丐丆) { }

	[IteratorStateMachine(typeof(不业丁丏丂丁丄丅丈))]
	private IEnumerator 丅丕万丂丅专丂丐丈() { }

	private void 丅丛丕丈丗丅不丝丆(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	private void 丆丁东丘丙三丞丌丞() { }

	private void 三丄丕丟丕三业丞丝() { }

	[CompilerGenerated]
	internal void 下丝丏丆与丑丛专与(Action 丞丟丟上七丗不下丐) { }

	private void 不丑丈业丏丄丄世丙() { }

	private void 丑丞丁丏丕丗丒丄下() { }

	[CompilerGenerated]
	internal void 丒丆丑丅三丁丐丑且(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 专丌上世专丕丛上丈(Action<丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

	private void 专丛与丝七东丛不一() { }

	private float 丕丗丅丏下七丅丛丗() { }

	[CompilerGenerated]
	internal void 丘专东丂三下丕丘丆(Action 丞丟丟上七丗不下丐) { }

	internal void 丙一丈丞上万丑业丝(List<丂七丙丟丛东丄丑丑> 丗丞丟业丑丗上丞丛) { }

	[CompilerGenerated]
	internal void 丙丄万丐丄专丁丌丅(Action<丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

	private void 业丁丞上丅丕专三丄() { }

	[CompilerGenerated]
	internal void 丝丛东丂丒且丘丑业(Action 丞丟丟上七丗不下丐) { }

	private void 丞丟世七丂丆东丁专() { }

}
