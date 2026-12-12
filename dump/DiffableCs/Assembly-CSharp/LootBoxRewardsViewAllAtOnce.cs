//Type is in global namespace

internal sealed class LootBoxRewardsViewAllAtOnce : LootBoxRewardsView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丒丝丒丕丐丆丒三丒(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 专丕丈丄丂丒丝丌下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LootBoxRewardsViewAllAtOnce <>4__this; //Field offset: 0x20
		private float <timeLeft>5__2; //Field offset: 0x28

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
		public 专丕丈丄丂丒丝丌下(int <>1__state) { }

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
	private LoopedScrollItemSelector itemSelector; //Field offset: 0x118
	[SerializeField]
	public UIPanel scrollPanel; //Field offset: 0x120
	[SerializeField]
	public UIScrollView scrollView; //Field offset: 0x128
	[SerializeField]
	private Transform scrollContent; //Field offset: 0x130
	[SerializeField]
	private UIWrapContent wrapContent; //Field offset: 0x138
	[SerializeField]
	private List<UIRect> anchoredToScrollPanel; //Field offset: 0x140
	[SerializeField]
	private float animationTime; //Field offset: 0x148
	[Header("Scroll Settings")]
	[SerializeField]
	private float maxScrollWidht; //Field offset: 0x14C
	[SerializeField]
	private float screenWidhtOffset; //Field offset: 0x150

	public LootBoxRewardsViewAllAtOnce() { }

	private void 下丐丒且丈丅不丟丄() { }

	private void 丏丙丞三丆丅业丗上() { }

	internal virtual void 专丞丁东与专不丄丏() { }

	internal virtual void 世丅专与且万丌丗七(与与丂丝丝下丌丅上 下丏丕专丕丞世与丄) { }

	[CompilerGenerated]
	private void 丝丐丕丈东丌一世丌() { }

	[IteratorStateMachine(typeof(专丕丈丄丂丒丝丌下))]
	protected virtual IEnumerator 丟七万丄丏丈丘丗丛() { }

}
