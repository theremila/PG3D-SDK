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
	private sealed class 丂丕丞专不丄丘丄不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ItemRewardListViewScrolled <>4__this; //Field offset: 0x20
		private int <linesCount>5__2; //Field offset: 0x28
		private int <currentLinesCount>5__3; //Field offset: 0x2C
		private int <currentInLineCount>5__4; //Field offset: 0x30
		private int <itemsLeft>5__5; //Field offset: 0x34
		private IEnumerator<不丟丄三丞丑丛丏丘> <>7__wrap5; //Field offset: 0x38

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
		public 丂丕丞专不丄丘丄不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	[CompilerGenerated]
	private Action 丗丄不丗丌丝丏丄丒; //Field offset: 0x50
	[CompilerGenerated]
	private Action<不丟丄三丞丑丛丏丘> 业丗丂东下世丝三丒; //Field offset: 0x58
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
	private MiniPoolMonoBehaviour 东丞丛且丈丈丆丅七; //Field offset: 0xA8
	private UIGrid 上丐丄丞丏七且丂丈; //Field offset: 0xB0
	private IEnumerable<不丟丄三丞丑丛丏丘> 丈七七丏丑三丌万丄; //Field offset: 0xB8
	private List<ItemRewardView> 丗丕一丘丏丙丕丛一; //Field offset: 0xC0
	private Coroutine 丆东丐七一丄不七丏; //Field offset: 0xC8
	[SerializeField]
	internal int linesCountToScroll; //Field offset: 0xD0

	public event Action 丗丄不丗丌丝丏丄丒
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<不丟丄三丞丑丛丏丘> 业丗丂东下世丝三丒
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ItemRewardListViewScrolled() { }

	[CompilerGenerated]
	public void add_onAddReward(Action<不丟丄三丞丑丛丏丘> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_onFillList(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onAddReward(Action<不丟丄三丞丑丛丏丘> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onFillList(Action 丞丟丙丅下万丒丙七) { }

	private void SetParent(ItemRewardView 且丈丅丕丐上丅丟万) { }

	private void 丈东与丟与丛丞上世(int 上一丄丑丑且丞万丂) { }

	internal void 上与丒丐丛下与丄丐() { }

	[IteratorStateMachine(typeof(丂丕丞专不丄丘丄不))]
	private IEnumerator 丌丟丏下丗丒丟丝下() { }

	internal void 世丅专与且万丌丗七(不丟丄三丞丑丛丏丘 万丙且丕丑丛丕下下) { }

	internal void 世丅专与且万丌丗七(IEnumerable<不丟丄三丞丑丛丏丘> 丈七七丏丑三丌万丄) { }

	private void 丝丞丄下丝且丞丙丒() { }

	private void 丞丄丙东世丐且丞丘(int 丗丟世下不不丂丄丁) { }

}
