namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentField : GameEventSetsViewBase, 丙七东上下世一万丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__48_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丛丅丐丆丆丘丘丏上() { }

	}

	private enum 丂世丈丆丏万七下丈 : int
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
		LapsCompleted = 5,
	}

	[CompilerGenerated]
	private sealed class 上业丄丅丙丐不丙丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x20
		private 与东丆丙一丒丝与丟 <>8__1; //Field offset: 0x28
		private GameEventItem <reward>5__2; //Field offset: 0x30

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
		public 上业丄丅丙丐不丙丏(int <>1__state) { }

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
	private sealed class 丌下丟丂上与丛丂丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int toViewIdx; //Field offset: 0x20
		public int fromViewIdx; //Field offset: 0x24
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x28
		public bool blink; //Field offset: 0x30
		private int <leftViews>5__2; //Field offset: 0x34
		private int <lastSelectedViewIdx>5__3; //Field offset: 0x38
		private GameEventSetItemView <toView>5__4; //Field offset: 0x40
		private GameEventSetItemView <viewForSelect>5__5; //Field offset: 0x48
		private 丂世丈丆丏万七下丈 <settedState>5__6; //Field offset: 0x50
		private bool <lastDollActive>5__7; //Field offset: 0x54
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__8; //Field offset: 0x58
		private int <i>5__9; //Field offset: 0x60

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
		public 丌下丟丂上与丛丂丅(int <>1__state) { }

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
	private sealed class 与不丂丌一不且三东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int toContainer; //Field offset: 0x20
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x28
		private 丑与丞丈专丛丟丐且 <>8__1; //Field offset: 0x30
		private 与业丈专丝丁不三丈 <>8__2; //Field offset: 0x38
		public Action onComplete; //Field offset: 0x40
		private GameEventItemContainer <lastDropped>5__2; //Field offset: 0x48
		private int <previousLap>5__3; //Field offset: 0x50
		private int <previousViewIdx>5__4; //Field offset: 0x54
		private GameEventSetItemView <prevView>5__5; //Field offset: 0x58
		private int <currentLap>5__6; //Field offset: 0x60
		private List<GameEventItemContainer> <allContainers>5__7; //Field offset: 0x68
		private GameEventItemContainer <lastDroppedContainer>5__8; //Field offset: 0x70
		private GameEventSetItemView <startCell>5__9; //Field offset: 0x78
		private int <i>5__10; //Field offset: 0x80
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__11; //Field offset: 0x88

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
		public 与不丂丌一不且三东(int <>1__state) { }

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
	private sealed class 与业丈专丝丁不三丈
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 与业丈专丝丁不三丈() { }

		internal void 丟丐不丛且丛万丏丘() { }

	}

	[CompilerGenerated]
	private sealed class 与东丆丙一丒丝与丟
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 与东丆丙一丒丝与丟() { }

		internal void 丈丂丏丌专丅世丄丄() { }

	}

	[CompilerGenerated]
	private sealed class 丑与丞丈专丛丟丐且
	{
		public GameEventItemContainer previousDropped; //Field offset: 0x10
		public bool animPlaying; //Field offset: 0x18
		public int toContainer; //Field offset: 0x1C

		public 丑与丞丈专丛丟丐且() { }

		internal bool 上与东丒且丙丈七丒(GameEventSetItemView v) { }

		internal bool 下丛丕三丗且下世丈(GameEventSetItemView v) { }

		internal void 专与丛上丌东专与丑() { }

		internal bool 业与丝不丁丙丏丗丟(GameEventSetItemView v) { }

		internal bool 东丏丘上上业与丙丅() { }

	}

	[CompilerGenerated]
	private sealed class 专与丑丑上丒丈业丁
	{
		public string chestName; //Field offset: 0x10

		public 专与丑丑上丒丈业丁() { }

		internal void 与丗且丆东丈丏下三(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 且丞丞丁丕一丕下丟
	{
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public Action onComplete; //Field offset: 0x18

		public 且丞丞丁丕一丕下丟() { }

		internal void 丒一丐东丌七丈一且() { }

	}

	[CompilerGenerated]
	private sealed class 丘丕丞丑且丘丘专上
	{
		public int containerId; //Field offset: 0x10

		public 丘丕丞丑且丘丘专上() { }

		internal bool 丙不世丙上丛下丏丄(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丞一丙丁丟丐丁一七
	{
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public 丘丒七万丁丅下且丆 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丞一丙丁丟丐丁一七() { }

		internal void 丛上丝专丛丌上丒丈() { }

	}

	[SerializeField]
	private List<UILabel> _chestNameLabels; //Field offset: 0x68
	[SerializeField]
	private UILabel _detailsCountLabel; //Field offset: 0x70
	[SerializeField]
	private Transform _rollViewsContainer; //Field offset: 0x78
	[SerializeField]
	private PriceView _spinButtonView; //Field offset: 0x80
	[SerializeField]
	private PriceView _resetButtonView; //Field offset: 0x88
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0x90
	[SerializeField]
	private GameEventExcludeChestsView _excludeChestsView; //Field offset: 0x98
	[SerializeField]
	private GameObject _resetExcludesGameObject; //Field offset: 0xA0
	[SerializeField]
	private GameObject _resetChestGameObject; //Field offset: 0xA8
	[SerializeField]
	private GameObject _playerGotNotif; //Field offset: 0xB0
	[SerializeField]
	private GameEventSetsChestCompleteView _chestCompleteView; //Field offset: 0xB8
	[SerializeField]
	private AudioClip _spinClip; //Field offset: 0xC0
	[SerializeField]
	private GameEventDiceView _diceView; //Field offset: 0xC8
	[SerializeField]
	private GameEventChestLapsView _lapsView; //Field offset: 0xD0
	[SerializeField]
	private GameObject _spinButtonNotif; //Field offset: 0xD8
	private Coroutine 与丟万丟丙不万丕丁; //Field offset: 0xE0
	private 丂世丈丆丏万七下丈 业丑专丛三世丈丞丟; //Field offset: 0xE8
	private List<GameEventSetItemView> 丅丟丅三丛业上丈丄; //Field offset: 0xF0
	private List<Int32> 丝丕专不东与丏丄丛; //Field offset: 0xF8
	private Coroutine 丟丁丄丑世丈不且丏; //Field offset: 0x100
	[CompilerGenerated]
	private Action 万七上三七丅东丗丛; //Field offset: 0x108

	private event Action 万七上三七丅东丗丛
	{
		[CompilerGenerated]
		private add { } //Length: 162
		[CompilerGenerated]
		private remove { } //Length: 162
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

	private List<GameEventSetItemView> 丙丝丗下丝丒丟三三
	{
		private get { } //Length: 440
	}

	public GameEventSetsViewChestContentField() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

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

	[CompilerGenerated]
	private void 丅丈丌下专丟东丟东(Action 丞丟丙丅下万丒丙七) { }

	private void 丆丁丙下万丛且丟一() { }

	private void 丆七丒且丗不上丞万(丂世丈丆丏万七下丈 丞丟丙丅下万丒丙七) { }

	private 丂世丈丆丏万七下丈 万不丆丌丛丙且下专() { }

	[CompilerGenerated]
	private void 三丞丌下世丟丟丈丂(Action 丞丟丙丅下万丒丙七) { }

	private void 丌七不与丐丅丅丒丈(GameEventSetItemView 丘丁丌丟专丝业丙丒) { }

	protected virtual string 丏七丙专丕与丆世东() { }

	[IteratorStateMachine(typeof(丌下丟丂上与丛丂丅))]
	private IEnumerator 丐与丘丞丄丟业三且(int 丆丕丂不丙世丕丛丁, int 丌东与丁丈丞专与丙, bool 丝丌丄下丈丅丁丈三) { }

	private List<GameEventSetItemView> 丑三与丟丝三丝丅丙() { }

	[IteratorStateMachine(typeof(上业丄丅丙丐不丙丏))]
	private IEnumerator 丑上丏丆七专东丑丞() { }

	protected virtual void 丒万下上丕丒三丙专() { }

	[IteratorStateMachine(typeof(与不丂丌一不且三东))]
	private IEnumerator 丒丒东世丟丒不丞且(int 且不丛丘丂丟丅专世, Action 一丝丙一丅三不丒丞) { }

	internal virtual string 专丌七丌丈丈万丝丐() { }

	private void 丗上丛丗丕丆丝丗东(bool 与丞东专丑丁丗专丝) { }

	private void 且世丛丗丘丝丂丙丈() { }

	private void 丕丝且丙丛丅丅丙东() { }

	private void 世业丒丂丒丅丙丁业() { }

	protected virtual void 世业丗丅丙丒与专丕() { }

	private void 丘七丕丟丙专三丐不() { }

	private GameEventSetItemView 丛丐业上与上丗丛丁() { }

	private void 东丟上万不七且丗世() { }

}
