namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentTap : GameEventSetsViewBase, 丙七东上下世一万丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventSetItemView, Vector3> <>9__38_0; //Field offset: 0x8
		public static Action <>9__52_0; //Field offset: 0x10
		public static Action <>9__54_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal Vector3 丕与丒且丗丅三世不(GameEventSetItemView v) { }

		internal void 丘丒丐丙丞丅东丁丗() { }

		internal void 业丛丂丝丏丐七上丄() { }

	}

	private enum 丂世丈丆丏万七下丈 : int
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
	}

	[CompilerGenerated]
	private sealed class 万丏与丑下东丑丁丈
	{
		public string chestName; //Field offset: 0x10

		public 万丏与丑下东丑丁丈() { }

		internal void 丁专七上丛不上丌万(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丑上丐与丑丅丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x20
		public Action onComplete; //Field offset: 0x28
		private List<GameEventSetItemTwoSidedView> <_views>5__2; //Field offset: 0x30
		private Transform <centerView>5__3; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x40
		private GameEventSetItemTwoSidedView <view>5__5; //Field offset: 0x48
		private Vector3 <startPos>5__6; //Field offset: 0x50
		private Vector3 <endPos>5__7; //Field offset: 0x5C
		private float <moveElapsed>5__8; //Field offset: 0x68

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
		public 丌丐丑上丐与丑丅丁(int <>1__state) { }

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
	private sealed class 丒万丁丐三万七丒丌
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public 丘丒七万丁丅下且丆 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丒万丁丐三万七丒丌() { }

		internal void 丛上丝专丛丌上丒丈() { }

	}

	[CompilerGenerated]
	private sealed class 世丅业丐丟与丒丑丅
	{
		public int containerId; //Field offset: 0x10

		public 世丅业丐丟与丒丑丅() { }

		internal bool 世上丗丛丕世丆上上(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丛丟且丁万丟上丒丞
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public int toContainer; //Field offset: 0x18
		public Action onViewRewards; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 丛丟且丁万丟上丒丞() { }

		internal void 丁下下丕专丞不丄与() { }

		internal bool 丆业东丗丘丐丂丙万(GameEventItemContainer c) { }

		internal bool 丒一丐东丌七丈一且(GameEventSetItemView v) { }

		internal bool 丕万丛与丛三丛丝丛(GameEventSetItemView v) { }

	}

	[CompilerGenerated]
	private sealed class 东丗东丐丝丐丑丘丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x20
		public GameEventSetItemView view; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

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
		public 东丗东丐丝丐丑丘丆(int <>1__state) { }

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
	private sealed class 丞一丙丁丟丐丁一七
	{
		public GameEventSetItemView view; //Field offset: 0x10

		public 丞一丙丁丟丐丁一七() { }

		internal bool 且丐东下丂东丙丘世(GameEventItemContainer c) { }

	}

	[SerializeField]
	private List<UILabel> _chestNameLabels; //Field offset: 0x68
	[SerializeField]
	private UILabel _detailsCountLabel; //Field offset: 0x70
	[SerializeField]
	private GameObject _rollViewsContainer; //Field offset: 0x78
	[SerializeField]
	private PriceView _spinButtonView; //Field offset: 0x80
	[SerializeField]
	private PriceView _resetButtonView; //Field offset: 0x88
	public bool isShuffling; //Field offset: 0x90
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0x98
	[SerializeField]
	private GameEventExcludeChestsView _excludeChestsView; //Field offset: 0xA0
	[SerializeField]
	private GameObject _resetExcludesGameObject; //Field offset: 0xA8
	[SerializeField]
	private GameObject _resetChestGameObject; //Field offset: 0xB0
	[SerializeField]
	private GameObject _playerGotNotif; //Field offset: 0xB8
	[SerializeField]
	private GameEventSetsChestCompleteView _chestCompleteView; //Field offset: 0xC0
	[SerializeField]
	private AudioClip _spinClip; //Field offset: 0xC8
	[SerializeField]
	private GameEventMostExpensiveItemsView _mostExpensiveView; //Field offset: 0xD0
	[SerializeField]
	private AudioClip _shuffleToClip; //Field offset: 0xD8
	[SerializeField]
	private AudioClip _shuffleFromClip; //Field offset: 0xE0
	[SerializeField]
	private GameObject _spinButtonNotif; //Field offset: 0xE8
	private 丂世丈丆丏万七下丈 业丑专丛三世丈丞丟; //Field offset: 0xF0
	private Coroutine 不且丂丐丒丞三专丂; //Field offset: 0xF8
	private int 丘丌七丝丕丕丄七丝; //Field offset: 0x100
	private List<GameEventSetItemView> 丅丟丅三丛业上丈丄; //Field offset: 0x108
	private List<Int32> 丝丕专不东与丏丄丛; //Field offset: 0x110
	private Coroutine 丆丏丆丁丌丝专与丆; //Field offset: 0x118
	private List<Vector3> 不丙七上且与丐七丅; //Field offset: 0x120

	public GameObject 一三丈丄且丗丈上且
	{
		 get { } //Length: 8
	}

	public GameObject 上丆丆下丑丑丙丛丆
	{
		 get { } //Length: 8
	}

	private 丂世丈丆丏万七下丈 丏丈世丟丑丑丟丅上
	{
		private get { } //Length: 7
		private set { } //Length: 35
	}

	internal virtual string 丒丆丟下丆丟丅丏不
	{
		internal get { } //Length: 44
	}

	public GameEventSetsChestCompleteView 丘丝万丐万丙丛上丝
	{
		 get { } //Length: 8
	}

	public List<GameEventSetItemView> 丙丝丗下丝丒丟三三
	{
		 get { } //Length: 8
	}

	public GameEventSetsViewChestContentTap() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public GameObject get_ResetChestGameObject() { }

	public GameObject get_ResetExcludesGameObject() { }

	public List<GameEventSetItemView> get_RollViews() { }

	public virtual void HideWindow() { }

	protected virtual void OnDisable() { }

	public void PrepareForSpin(Action 一丝丙一丅三不丒丞) { }

	public virtual void Setup(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 业东业且丅丆三世丛 丁丘丙丏丙丏万丝世) { }

	public virtual void ShowWindow() { }

	public override void Spin(int 且不丛丘丂丟丅专世, Action 丅七丌丐丕丁与丝丈, Action 一丝丙一丅三不丒丞) { }

	public void U_ResetChestState() { }

	public void U_ResetChestStateFree() { }

	public void U_ResetExcludedItems() { }

	public void U_SaveExcludedItems() { }

	private void 丁不丒丏丕丐且丕万(GameEventSetsChestCompleteView 丕世上丌丆丌丑丆且) { }

	private void 丆丁丙下万丛且丟一() { }

	private void 丆七丒且丗不上丞万(丂世丈丆丏万七下丈 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丌丐丑上丐与丑丅丁))]
	private IEnumerator 丆丐万丝不丏丕业丝(Action 一丝丙一丅三不丒丞) { }

	private 丂世丈丆丏万七下丈 万不丆丌丛丙且下专() { }

	private void 丌七不与丐丅丅丒丈(GameEventSetItemView 丘丁丌丟专丝业丙丒) { }

	protected virtual string 丏七丙专丕与丆世东() { }

	private void 丏丝丞东丝三三下丑(GameEventItemData 下三一丞丐且下丁丝) { }

	protected virtual void 丒万下上丕丒三丙专() { }

	internal virtual string 专丌七丌丈丈万丝丐() { }

	private void 丗上丛丗丕丆丝丗东(bool 与丞东专丑丁丗专丝) { }

	private void 且世丛丗丘丝丂丙丈() { }

	private void 丕丝且丙丛丅丅丙东() { }

	private void 世业丒丂丒丅丙丁业() { }

	protected virtual void 世业丗丅丙丒与专丕() { }

	private void 丘七丕丟丙专三丐不() { }

	[IteratorStateMachine(typeof(东丗东丐丝丐丑丘丆))]
	private IEnumerator 东世丒丑且与下丁丁(GameEventSetItemView 丘丁丌丟专丝业丙丒, Action 一丝丙一丅三不丒丞) { }

	private void 东丟上万不七且丗世() { }

}
