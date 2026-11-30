namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentTap : GameEventSetsViewBase, 丁丄丆不丘世与丑丌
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

		internal Vector3 万东丌丆七且丄丞东(GameEventSetItemView v) { }

		internal void 丌丕丝不丞且专专丛() { }

		internal void 专一东丅三东丐专丞() { }

	}

	[CompilerGenerated]
	private sealed class 七与丕丑丗七丑不一
	{
		public int containerId; //Field offset: 0x10

		public 七与丕丑丗七丑不一() { }

		internal bool 丟丒下专丌世万丌丘(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丄且丒且丗业丁东丘
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public int toContainer; //Field offset: 0x18
		public Action onViewRewards; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 丄且丒且丗业丁东丘() { }

		internal bool 丄与丗下丟三丛丁业(GameEventSetItemView v) { }

		internal bool 上丙丂丝七丕丒丂丈(GameEventSetItemView v) { }

		internal void 丏上丂业丝丞丈丁一() { }

		internal bool 专且丆丅丁丐丒世丙(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 不丅丁丒丁丘不下与
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public 七丈丂专丐丒丄专东 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 不丅丁丒丁丘不下与() { }

		internal void 丈东下丘丟与专丈世() { }

	}

	[CompilerGenerated]
	private sealed class 与丄丘丏与业丂丕七 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与丄丘丏与业丂丕七(int <>1__state) { }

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
	private sealed class 丑世业且世丘东万三
	{
		public GameEventSetItemView view; //Field offset: 0x10

		public 丑世业且世丘东万三() { }

		internal bool 丅丐且丆丞上丟万一(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 世下丏丌一丌丌丌丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世下丏丌一丌丌丌丝(int <>1__state) { }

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
	private sealed class 东专丐丗万丗丂上丛
	{
		public string chestName; //Field offset: 0x10

		public 东专丐丗万丗丂上丛() { }

		internal void 世丐丘一七一丌丛丟(UILabel l) { }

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
	private 与丝世丏丂丝丈丌丗 丈不专丝专丈丕丅三; //Field offset: 0xF0
	private Coroutine 丅东丛与丁丌一下丅; //Field offset: 0xF8
	private int 丂丗丏一丘丆专丈丛; //Field offset: 0x100
	private List<GameEventSetItemView> 丞丆丝丁丙丆丏丙丂; //Field offset: 0x108
	private List<Int32> 不七上丕丈丅三三丆; //Field offset: 0x110
	private Coroutine 东丕丅七上丆丄专丑; //Field offset: 0x118
	private List<Vector3> 东上丅丆丙丄丟丟三; //Field offset: 0x120

	internal virtual string 丁七丙丆丙三丟丘丞
	{
		internal get { } //Length: 44
	}

	public GameObject 丒三丆上丑专下上丌
	{
		 get { } //Length: 8
	}

	public List<GameEventSetItemView> 且下丐三不丗世东丝
	{
		 get { } //Length: 8
	}

	public GameEventSetsChestCompleteView 丘七丟丞丟世丁世丆
	{
		 get { } //Length: 8
	}

	public GameObject 丘上丂丙七不丒丁专
	{
		 get { } //Length: 8
	}

	private 与丝世丏丂丝丈丌丗 丛丅丏万丁丌世丒世
	{
		private get { } //Length: 7
		private set { } //Length: 35
	}

	public GameEventSetsViewChestContentTap() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public GameObject get_ResetChestGameObject() { }

	public GameObject get_ResetExcludesGameObject() { }

	public List<GameEventSetItemView> get_RollViews() { }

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

	private void 一业丟东丒丑丈丒东(GameEventItemData 丒业丙丙丁丑丁不丝) { }

	protected virtual void 丁业专丗丐且丌丆丙() { }

	internal virtual string 丂丒下丘丛丐丝丄丅() { }

	private void 七一丞丕丁丛世丞丐(GameEventSetsChestCompleteView 且丄丐丄丒丌东丙万) { }

	private void 丅丒且丟丙上丛不不() { }

	[IteratorStateMachine(typeof(与丄丘丏与业丂丕七))]
	private IEnumerator 上与专丄且七丟上丒(GameEventSetItemView 丄丈下丑丕丟丗且丛, Action 丙下丝丒丌下丛七丌) { }

	[IteratorStateMachine(typeof(世下丏丌一丌丌丌丝))]
	private IEnumerator 下丙一丑且丙上丞丈(Action 丙下丝丒丌下丛七丌) { }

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
