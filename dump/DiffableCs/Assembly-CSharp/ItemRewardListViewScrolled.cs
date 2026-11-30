//Type is in global namespace

internal sealed class ItemRewardListViewScrolled : PGBehaviour
{
	public class GridPosition
	{
		public int linesCount; //Field offset: 0x10
		public float position; //Field offset: 0x14

		public GridPosition() { }

	}

	public class GridScale
	{
		public int itemsCount; //Field offset: 0x10
		public float scale; //Field offset: 0x14

		public GridScale() { }

	}

	[CompilerGenerated]
	private sealed class 专万丈不万丅丞丐丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ItemRewardListViewScrolled <>4__this; //Field offset: 0x20
		private int <linesCount>5__2; //Field offset: 0x28
		private int <currentLinesCount>5__3; //Field offset: 0x2C
		private int <currentInLineCount>5__4; //Field offset: 0x30
		private int <itemsLeft>5__5; //Field offset: 0x34
		private IEnumerator<丁丁专丙丐东与丛丅> <>7__wrap5; //Field offset: 0x38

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
		public 专万丈不万丅丞丐丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[CompilerGenerated]
	private Action 上丞七专丌丑丒丗丆; //Field offset: 0x50
	[CompilerGenerated]
	private Action<丁丁专丙丐东与丛丅> 与丛丄不丒丙七三丟; //Field offset: 0x58
	[SerializeField]
	private float defaultScrollPosition; //Field offset: 0x60
	[SerializeField]
	private List<GridPosition> linesScrollValues; //Field offset: 0x68
	[SerializeField]
	private List<GridScale> scaleSettings; //Field offset: 0x70
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x78
	[SerializeField]
	private UIWidget scrollBarVerical; //Field offset: 0x80
	[SerializeField]
	private int linesCountToShowScrollBar; //Field offset: 0x88
	public float stepDelay; //Field offset: 0x8C
	[SerializeField]
	internal ItemRewardView itemRewardViewExample; //Field offset: 0x90
	[SerializeField]
	private GameObject countHolder; //Field offset: 0x98
	[SerializeField]
	private UILabel countLabel; //Field offset: 0xA0
	private MiniPoolMonoBehaviour 三业丛丝丄下丐丘丗; //Field offset: 0xA8
	private UIGrid 上丈丕丙上丕丅东丂; //Field offset: 0xB0
	private IEnumerable<丁丁专丙丐东与丛丅> 与丈丄丙专丏丆下七; //Field offset: 0xB8
	private List<ItemRewardView> 东丙三丈上丞七七一; //Field offset: 0xC0
	private Coroutine 万丄丗丛丕业丕丄上; //Field offset: 0xC8
	[SerializeField]
	internal int linesCountToScroll; //Field offset: 0xD0

	public event Action 上丞七专丌丑丒丗丆
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<丁丁专丙丐东与丛丅> 与丛丄不丒丙七三丟
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ItemRewardListViewScrolled() { }

	[CompilerGenerated]
	public void add_onAddReward(Action<丁丁专丙丐东与丛丅> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_onFillList(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onAddReward(Action<丁丁专丙丐东与丛丅> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onFillList(Action 丞丟丟上七丗不下丐) { }

	private void SetParent(ItemRewardView 丅丙丌一丝丒丐专丌) { }

	private void 丑丗丞丙七丒丕丘且(int 且丌丑丟丟一世不丙) { }

	[IteratorStateMachine(typeof(专万丈不万丅丞丐丏))]
	private IEnumerator 专丁丟东丟丙丗专且() { }

	internal void 丙一丈丞上万丑业丝(丁丁专丙丐东与丛丅 世丅丐丆丘业丂丒丂) { }

	internal void 丙一丈丞上万丑业丝(IEnumerable<丁丁专丙丐东与丛丅> 与丈丄丙专丏丆下七) { }

	internal void 丙丅丌丈丌丘东丟三() { }

	private void 东不丞东丂不丄不丕() { }

	private void 丝专丗业三丙丌丐丞(int 丌丕东丟丄丂丁丑丙) { }

}
