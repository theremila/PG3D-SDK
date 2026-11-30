namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentField : GameEventSetsViewBase, 丁丄丆不丘世与丑丌
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__48_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 一丛万东丅丌不丗丑() { }

	}

	[CompilerGenerated]
	private sealed class 一丝丛万丞丟丌万专
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 一丝丛万丞丟丌万专() { }

		internal void 丝丞丆丘丛与与丁万() { }

	}

	[CompilerGenerated]
	private sealed class 万丞且丙东丏丕丛丛
	{
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public Action onComplete; //Field offset: 0x18

		public 万丞且丙东丏丕丛丛() { }

		internal void 上丙丂丝七丕丒丂丈() { }

	}

	[CompilerGenerated]
	private sealed class 丈丕丙上丅丛世丛丘
	{
		public string chestName; //Field offset: 0x10

		public 丈丕丙上丅丛世丛丘() { }

		internal void 一丂丐丝业丛业丄丁(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 三东世丞丗丑万丘丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		private 与丝世丏丂丝丈丌丗 <settedState>5__6; //Field offset: 0x50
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
		public 三东世丞丗丑万丘丏(int <>1__state) { }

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
	private sealed class 丌七丙丈东丞丛一丅
	{
		public int containerId; //Field offset: 0x10

		public 丌七丙丈东丞丛一丅() { }

		internal bool 世丛丛专丅丗下三丐(GameEventItemContainer c) { }

	}

	private enum 与丝世丏丂丝丈丌丗 : int
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
		LapsCompleted = 5,
	}

	[CompilerGenerated]
	private sealed class 丑一丞丆丄一且丈丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x20
		private 一丝丛万丞丟丌万专 <>8__1; //Field offset: 0x28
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
		public 丑一丞丆丄一且丈丗(int <>1__state) { }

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
	private sealed class 丑世业且世丘东万三
	{
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public 七丈丂专丐丒丄专东 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丑世业且世丘东万三() { }

		internal void 丈东下丘丟与专丈世() { }

	}

	[CompilerGenerated]
	private sealed class 世丆丏丌丒丂丆一一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int toContainer; //Field offset: 0x20
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x28
		private 东丘丆丘三丘丝丆丒 <>8__1; //Field offset: 0x30
		private 丛丗三七与三不丞且 <>8__2; //Field offset: 0x38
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
		public 世丆丏丌丒丂丆一一(int <>1__state) { }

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
	private sealed class 丛丗三七与三不丞且
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 丛丗三七与三不丞且() { }

		internal void 丕三丛丄丏丆且且丅() { }

	}

	[CompilerGenerated]
	private sealed class 东丘丆丘三丘丝丆丒
	{
		public GameEventItemContainer previousDropped; //Field offset: 0x10
		public bool animPlaying; //Field offset: 0x18
		public int toContainer; //Field offset: 0x1C

		public 东丘丆丘三丘丝丆丒() { }

		internal bool 丈丕丅丅丅业丁丕丒() { }

		internal bool 上丏丂丝不七下丒丘(GameEventSetItemView v) { }

		internal bool 上丐丕丞且丘丂下丏(GameEventSetItemView v) { }

		internal bool 丕丈不丌丂上丌与丗(GameEventSetItemView v) { }

		internal void 丞不七丘丝丌东丄东() { }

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
	private Coroutine 一东丙上丛丗丟七丆; //Field offset: 0xE0
	private 与丝世丏丂丝丈丌丗 丈不专丝专丈丕丅三; //Field offset: 0xE8
	private List<GameEventSetItemView> 丞丆丝丁丙丆丏丙丂; //Field offset: 0xF0
	private List<Int32> 不七上丕丈丅三三丆; //Field offset: 0xF8
	private Coroutine 丄业专丘丗丌万丟丝; //Field offset: 0x100
	[CompilerGenerated]
	private Action 丛丒不一丄丈丙七与; //Field offset: 0x108

	private event Action 丛丒不一丄丈丙七与
	{
		[CompilerGenerated]
		private add { } //Length: 162
		[CompilerGenerated]
		private remove { } //Length: 162
	}

	internal virtual string 丁七丙丆丙三丟丘丞
	{
		internal get { } //Length: 44
	}

	private List<GameEventSetItemView> 且下丐三不丗世东丝
	{
		private get { } //Length: 440
	}

	public GameEventSetsChestCompleteView 丘七丟丞丟世丁世丆
	{
		 get { } //Length: 8
	}

	private 与丝世丏丂丝丈丌丗 丛丅丏万丁丌世丒世
	{
		private get { } //Length: 7
		private set { } //Length: 35
	}

	public GameEventSetsViewChestContentField() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public virtual void HideWindow() { }

	protected virtual void OnDisable() { }

	public void PrepareForSpin(Action 丙下丝丒丌下丛七丌) { }

	public virtual void Setup(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 丕丗东丑丒专丒丆丛 业丕丆且丞与万上丈) { }

	public virtual void ShowWindow() { }

	public override void Spin(int 东丘业丐一世丏丞丒, Action 三东不丁丄丄丄丂下, Action 丙下丝丒丌下丛七丌) { }

	public void U_ResetChestState() { }

	public void U_ResetChestStateFree() { }

	public void U_ResetExcludedItems() { }

	public void U_SaveExcludedItems() { }

	[IteratorStateMachine(typeof(世丆丏丌丒丂丆一一))]
	private IEnumerator 丁三丒丕世且丕丗丞(int 东丘业丐一世丏丞丒, Action 丙下丝丒丌下丛七丌) { }

	protected virtual void 丁业专丗丐且丌丆丙() { }

	internal virtual string 丂丒下丘丛丐丝丄丅() { }

	private void 七一丞丕丁丛世丞丐(GameEventSetsChestCompleteView 且丄丐丄丒丌东丙万) { }

	private void 丅丒且丟丙上丛不不() { }

	private GameEventSetItemView 三且丛上丟业业丆专() { }

	protected virtual void 丌丈七丁七不丟上上() { }

	private void 丌丞丒丅丂上业三丅() { }

	private void 与业业丟丐七与丂丑() { }

	private void 丏丒丁丈万丅丙丑丄(与丝世丏丂丝丈丌丗 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丐丁丂丑丛丒丛丘丛(Action 丞丟丟上七丗不下丐) { }

	private void 丗与丟丆丐丕业七丘(bool 丑丁七三东七丙丝东) { }

	[IteratorStateMachine(typeof(三东世丞丗丑万丘丏))]
	private IEnumerator 且丕丝与丕丞丙专丌(int 丆丂上业下与丒丞丐, int 丟丞三上丅丏七且三, bool 下上丁丗下世丛不且) { }

	private void 且世七丛一丅丟丁丟() { }

	private void 世丌一丂丏丂丟丞丞(GameEventSetItemView 丄丈下丑丕丟丗且丛) { }

	[IteratorStateMachine(typeof(丑一丞丆丄一且丈丗))]
	private IEnumerator 业丐丈一丞丑万丁丘() { }

	private void 业丕丗世与世专与丞() { }

	protected virtual string 丛丕专丝丙且丑万不() { }

	[CompilerGenerated]
	private void 东与丏丁丐与丗丄丗(Action 丞丟丟上七丗不下丐) { }

	private List<GameEventSetItemView> 丝且丗丒丛一丏丏丕() { }

	private 与丝世丏丂丝丈丌丗 丞丂业丛丕丒丐丙且() { }

	private void 丞上下丟丗与丒丘丞() { }

}
