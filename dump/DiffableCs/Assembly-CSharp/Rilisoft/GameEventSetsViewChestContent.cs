namespace Rilisoft;

internal sealed class GameEventSetsViewChestContent : GameEventSetsViewBase, 丙七东上下世一万丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__43_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 万丙三专丒上与世万() { }

	}

	[CompilerGenerated]
	private sealed class 丂世万丟丁丐丌丐丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView toView; //Field offset: 0x28
		public int circlesAmount; //Field offset: 0x30
		public Action onComplete; //Field offset: 0x38
		private int <leftViews>5__2; //Field offset: 0x40
		private int <lastSelectedViewIdx>5__3; //Field offset: 0x44
		private 丂世丈丆丏万七下丈 <baseState>5__4; //Field offset: 0x48
		private GameEventSetItemView <viewForSelect>5__5; //Field offset: 0x50
		private 丂世丈丆丏万七下丈 <settedState>5__6; //Field offset: 0x58
		private int <i>5__7; //Field offset: 0x5C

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
		public 丂世万丟丁丐丌丐丒(int <>1__state) { }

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
		public GameEventSetItemView view; //Field offset: 0x10

		public 万丏与丑下东丑丁丈() { }

		internal bool 且丐东下丂东丙丘世(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 与丆丑丅世丞七一丒
	{
		public int toContainer; //Field offset: 0x10
		public Action onViewRewards; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 与丆丑丅世丞七一丒() { }

		internal void 丆业东丗丘丐丂丙万() { }

		internal bool 丒一丐东丌七丈一且(GameEventSetItemView v) { }

	}

	[CompilerGenerated]
	private sealed class 丑与丞丈专丛丟丐且
	{
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x10
		public 丘丒七万丁丅下且丆 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丑与丞丈专丛丟丐且() { }

		internal void 丛上丝专丛丌上丒丈() { }

	}

	[CompilerGenerated]
	private sealed class 丕与一丑东丐业业万
	{
		public string chestName; //Field offset: 0x10

		public 丕与一丑东丐业业万() { }

		internal void 与丗且丆东丈丏下三(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 业丆丆丞丄丅丘丈与
	{
		public int containerId; //Field offset: 0x10

		public 业丆丆丞丄丅丘丈与() { }

		internal bool 丙不世丙上丛下丏丄(GameEventItemContainer c) { }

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
	private GameObject _spinButtonNotif; //Field offset: 0xC8
	private 丂世丈丆丏万七下丈 业丑专丛三世丈丞丟; //Field offset: 0xD0
	private List<GameEventSetItemView> 丅丟丅三丛业上丈丄; //Field offset: 0xD8
	private List<Int32> 丝丕专不东与丏丄丛; //Field offset: 0xE0
	private Coroutine 丟丁丄丑世丈不且丏; //Field offset: 0xE8

	public PriceView 丌万丄丛一丕丅万与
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
		 get { } //Length: 440
	}

	public GameEventSetsViewChestContent() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public List<GameEventSetItemView> get_RollViews() { }

	public PriceView get_SpinButtonView() { }

	public virtual void HideWindow() { }

	protected virtual void OnDisable() { }

	public virtual void Setup(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 业东业且丅丆三世丛 丁丘丙丏丙丏万丝世) { }

	public virtual void ShowWindow() { }

	public override void Spin(int 且不丛丘丂丟丅专世, Action 丅七丌丐丕丁与丝丈, Action 一丝丙一丅三不丒丞) { }

	public void U_ResetChestState() { }

	public void U_ResetChestStateFree() { }

	public void U_ResetExcludedItems() { }

	public void U_SaveExcludedItems() { }

	private void 丁不丒丏丕丐且丕万(GameEventSetsChestCompleteView 丕世上丌丆丌丑丆且) { }

	internal void 丁东且丆丙不丛丗丏(Action 一丝丙一丅三不丒丞) { }

	private void 丆丁丙下万丛且丟一() { }

	private void 丆七丒且丗不上丞万(丂世丈丆丏万七下丈 丞丟丙丅下万丒丙七) { }

	private 丂世丈丆丏万七下丈 万不丆丌丛丙且下专() { }

	private void 丌七不与丐丅丅丒丈(GameEventSetItemView 丘丁丌丟专丝业丙丒) { }

	protected virtual string 丏七丙专丕与丆世东() { }

	protected virtual void 丒万下上丕丒三丙专() { }

	[IteratorStateMachine(typeof(丂世万丟丁丐丌丐丒))]
	private IEnumerator 丒丒东世丟丒不丞且(GameEventSetItemView 七业上与三丐丙丌丛, int 丘上丕丁丞丈丁丐丌, Action 一丝丙一丅三不丒丞) { }

	internal virtual string 专丌七丌丈丈万丝丐() { }

	private void 丗上丛丗丕丆丝丗东(bool 与丞东专丑丁丗专丝) { }

	private void 且世丛丗丘丝丂丙丈() { }

	private void 丕丝且丙丛丅丅丙东() { }

	private void 世业丒丂丒丅丙丁业() { }

	protected virtual void 世业丗丅丙丒与专丕() { }

	private void 丘七丕丟丙专三丐不() { }

	private void 东丟上万不七且丗世() { }

}
