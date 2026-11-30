namespace Rilisoft;

internal sealed class GameEventSetsViewChestContent : GameEventSetsViewBase, 丁丄丆不丘世与丑丌
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__43_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 世且业三业丟丟丟丏() { }

	}

	[CompilerGenerated]
	private sealed class 丅与且三丏业上不东
	{
		public int containerId; //Field offset: 0x10

		public 丅与且三丏业上不东() { }

		internal bool 世丛丛专丅丗下三丐(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 上丁与一不下丝万丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView toView; //Field offset: 0x28
		public int circlesAmount; //Field offset: 0x30
		public Action onComplete; //Field offset: 0x38
		private int <leftViews>5__2; //Field offset: 0x40
		private int <lastSelectedViewIdx>5__3; //Field offset: 0x44
		private 与丝世丏丂丝丈丌丗 <baseState>5__4; //Field offset: 0x48
		private GameEventSetItemView <viewForSelect>5__5; //Field offset: 0x50
		private 与丝世丏丂丝丈丌丗 <settedState>5__6; //Field offset: 0x58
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
		public 上丁与一不下丝万丐(int <>1__state) { }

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

	private enum 与丝世丏丂丝丈丌丗 : int
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
	}

	[CompilerGenerated]
	private sealed class 丙丕丆业丆与丒七东
	{
		public int toContainer; //Field offset: 0x10
		public Action onViewRewards; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 丙丕丆业丆与丒七东() { }

		internal bool 上丙丂丝七丕丒丂丈(GameEventSetItemView v) { }

		internal void 专且丆丅丁丐丒世丙() { }

	}

	[CompilerGenerated]
	private sealed class 丛丟丙丄业丗丐丆丗
	{
		public string chestName; //Field offset: 0x10

		public 丛丟丙丄业丗丐丆丗() { }

		internal void 一丂丐丝业丛业丄丁(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 东专丐丗万丗丂上丛
	{
		public GameEventSetItemView view; //Field offset: 0x10

		public 东专丐丗万丗丂上丛() { }

		internal bool 丅丐且丆丞上丟万一(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 东丘丆丘三丘丝丆丒
	{
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x10
		public 七丈丂专丐丒丄专东 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 东丘丆丘三丘丝丆丒() { }

		internal void 丈东下丘丟与专丈世() { }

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
	private 与丝世丏丂丝丈丌丗 丈不专丝专丈丕丅三; //Field offset: 0xD0
	private List<GameEventSetItemView> 丞丆丝丁丙丆丏丙丂; //Field offset: 0xD8
	private List<Int32> 不七上丕丈丅三三丆; //Field offset: 0xE0
	private Coroutine 丄业专丘丗丌万丟丝; //Field offset: 0xE8

	internal virtual string 丁七丙丆丙三丟丘丞
	{
		internal get { } //Length: 44
	}

	public List<GameEventSetItemView> 且下丐三不丗世东丝
	{
		 get { } //Length: 440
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

	public PriceView 丝丙万丗丑万一专且
	{
		 get { } //Length: 8
	}

	public GameEventSetsViewChestContent() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public List<GameEventSetItemView> get_RollViews() { }

	public PriceView get_SpinButtonView() { }

	public virtual void HideWindow() { }

	protected virtual void OnDisable() { }

	public virtual void Setup(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 丕丗东丑丒专丒丆丛 业丕丆且丞与万上丈) { }

	public virtual void ShowWindow() { }

	public override void Spin(int 东丘业丐一世丏丞丒, Action 三东不丁丄丄丄丂下, Action 丙下丝丒丌下丛七丌) { }

	public void U_ResetChestState() { }

	public void U_ResetChestStateFree() { }

	public void U_ResetExcludedItems() { }

	public void U_SaveExcludedItems() { }

	[IteratorStateMachine(typeof(上丁与一不下丝万丐))]
	private IEnumerator 丁三丒丕世且丕丗丞(GameEventSetItemView 丛丅丒业丈专丟丑下, int 丕且三丅丑丐三丘一, Action 丙下丝丒丌下丛七丌) { }

	protected virtual void 丁业专丗丐且丌丆丙() { }

	internal virtual string 丂丒下丘丛丐丝丄丅() { }

	private void 七一丞丕丁丛世丞丐(GameEventSetsChestCompleteView 且丄丐丄丒丌东丙万) { }

	private void 丅丒且丟丙上丛不不() { }

	internal void 上丑丗丂丟丟上丒丗(Action 丙下丝丒丌下丛七丌) { }

	protected virtual void 丌丈七丁七不丟上上() { }

	private void 丌丞丒丅丂上业三丅() { }

	private void 与业业丟丐七与丂丑() { }

	private void 丏丒丁丈万丅丙丑丄(与丝世丏丂丝丈丌丗 丞丟丟上七丗不下丐) { }

	private void 丗与丟丆丐丕业七丘(bool 丑丁七三东七丙丝东) { }

	private void 且世七丛一丅丟丁丟() { }

	private void 世丌一丂丏丂丟丞丞(GameEventSetItemView 丄丈下丑丕丟丗且丛) { }

	private void 业丕丗世与世专与丞() { }

	protected virtual string 丛丕专丝丙且丑万不() { }

	private 与丝世丏丂丝丈丌丗 丞丂业丛丕丒丐丙且() { }

	private void 丞上下丟丗与丒丘丞() { }

}
