namespace Rilisoft;

internal sealed class GameEventGui : AbstractGameEventGui
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__42_0; //Field offset: 0x8
		public static Func<DroppedItemData, GameEventItemData> <>9__58_2; //Field offset: 0x10
		public static Func<DroppedItemData, Boolean> <>9__58_0; //Field offset: 0x18
		public static Func<DroppedItemData, GameEventItem> <>9__58_1; //Field offset: 0x20
		public static Func<DroppedItemData, Boolean> <>9__72_0; //Field offset: 0x28
		public static Func<DroppedItemData, Boolean> <>9__72_1; //Field offset: 0x30
		public static Func<DroppedItemData, GameEventItemData> <>9__72_2; //Field offset: 0x38
		public static Func<LotteryPityViewBase, Boolean> <>9__77_0; //Field offset: 0x40
		public static Func<DroppedItemData, Boolean> <>9__78_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal bool 丁丌丛丌丁丌丅一业(GameObject desc) { }

		internal bool 丅丆丁丄上丝丘下丞(DroppedItemData item) { }

		internal GameEventItemData 丆丟丞业丗不下专丒(DroppedItemData i) { }

		internal GameEventItemData 万丞丕丘下业丄丏丏(DroppedItemData d) { }

		internal GameEventItem 不丐丙丙上丒一丄三(DroppedItemData i) { }

		internal bool 丗上丆世专丑丅丟丘(DroppedItemData item) { }

		internal bool 丛世下丏丑世丟丙丞(DroppedItemData item) { }

		internal bool 东下丁一三万丘丕丌(DroppedItemData i) { }

		internal bool 丟下丅专丞且丐丘东(LotteryPityViewBase view) { }

	}

	[CompilerGenerated]
	private sealed class 一丞三下业三七丙丌
	{
		public List<DroppedItemData> readyForDropItems; //Field offset: 0x10
		public Nullable<GameEventType> type; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20

		public 一丞三下业三七丙丌() { }

		internal void 东万丏丂业丁七丒三() { }

	}

	[CompilerGenerated]
	private sealed class 丅丙下一丁东丈丂丏
	{
		public GameEventGui <>4__this; //Field offset: 0x10
		public 七丈丂专丐丒丄专东 spinPrice; //Field offset: 0x18
		public 丘丌丑专七专七世丈 gameEvent; //Field offset: 0x20
		public int spinsCount; //Field offset: 0x28
		public bool isFreeSpin; //Field offset: 0x2C
		public 上上世丏丟丁丝一三 selectedChest; //Field offset: 0x30
		public Nullable<GameEventType> type; //Field offset: 0x38

		public 丅丙下一丁东丈丂丏() { }

		internal void 丄与丗下丟三丛丁业() { }

		internal void 上丙丂丝七丕丒丂丈() { }

	}

	[CompilerGenerated]
	private sealed class 丈丘专一丏丝不专三
	{
		public int chestId; //Field offset: 0x10

		public 丈丘专一丏丝不专三() { }

		internal bool 丟三丗丈东丌一专七(上上世丏丟丁丝一三 c) { }

	}

	[CompilerGenerated]
	private sealed class 下丘丌丟丟丞三且丞
	{
		public Action endlessScrollEndAction; //Field offset: 0x10
		public 七丈丂专丐丒丄专东 analyticsPrice; //Field offset: 0x18
		public 丗丐丝丘丄丗丂丅丘 pityBefore; //Field offset: 0x20
		public int superBefore; //Field offset: 0x28
		public 丅丙下一丁东丈丂丏 CS$<>8__locals1; //Field offset: 0x30

		public 下丘丌丟丟丞三且丞() { }

		internal void 专且丆丅丁丐丒世丙(丗丏丑丌业不业丅丛 result) { }

	}

	[CompilerGenerated]
	private sealed class 丌丕丑丈万且一丑与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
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
		public 丌丕丑丈万且一丑与(int <>1__state) { }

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
	private sealed class 丏万丄业丈丘丏丑丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		public LotteryPityViewBase pityView; //Field offset: 0x28
		public 丐三世三丄丞丛丘万 show; //Field offset: 0x30
		public Action onFinish; //Field offset: 0x38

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
		public 丏万丄业丈丘丏丑丞(int <>1__state) { }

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
	private sealed class 丐专万丅且丁丄丑专
	{
		public int chestId; //Field offset: 0x10

		public 丐专万丅且丁丄丑专() { }

		internal bool 不世丟专且丏丘三不(上上世丏丟丁丝一三 c) { }

	}

	[CompilerGenerated]
	private sealed class 且丝丐不三丛丆丄丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		private DroppedItemData <reward>5__2; //Field offset: 0x28
		private GameEventItem <eventItem>5__3; //Field offset: 0x30
		private List<GameEventItemData> <dropDatas>5__4; //Field offset: 0x38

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
		public 且丝丐不三丛丆丄丌(int <>1__state) { }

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
	private sealed class 东丙丐下丅上且一丗
	{
		public bool closed; //Field offset: 0x10

		public 东丙丐下丅上且一丗() { }

		internal void 下丆丄一丘丗丂且丐() { }

	}

	[CompilerGenerated]
	private sealed class 丝世丕丛丄下丁三丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<丈丁一丈丅且丂上丐> pending; //Field offset: 0x20
		public GameEventGui <>4__this; //Field offset: 0x28
		private 东丙丐下丅上且一丗 <>8__1; //Field offset: 0x30
		public LotteryPityViewBase pityView; //Field offset: 0x38
		private Enumerator<丈丁一丈丅且丂上丐> <>7__wrap1; //Field offset: 0x40
		private 丈丁一丈丅且丂上丐 <guarantee>5__3; //Field offset: 0x58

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
		public 丝世丕丛丄下丁三丆(int <>1__state) { }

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

	[SerializeField]
	private AbstractGameEventView _mainView; //Field offset: 0x90
	[SerializeField]
	private GameEventInfoView _infoView; //Field offset: 0x98
	[SerializeField]
	private GameEventItemsView _rewardsView; //Field offset: 0xA0
	[SerializeField]
	private GameEventItemsView _rewardsHistoryView; //Field offset: 0xA8
	[SerializeField]
	private GameObject _progressObject; //Field offset: 0xB0
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0xB8
	[SerializeField]
	private GameObject _bankHolder; //Field offset: 0xC0
	[SerializeField]
	private GameObject _buttonGoToEventHub; //Field offset: 0xC8
	[SerializeField]
	private GameObject _buttonNotificationOffers; //Field offset: 0xD0
	[SerializeField]
	private BonusPromotionsView bonusPromotionsView; //Field offset: 0xD8
	[SerializeField]
	private GameObject CameraContainer; //Field offset: 0xE0
	[HideInInspector]
	public GameEventExtendedEventInfoView ExtendedInfoEventView; //Field offset: 0xE8
	[HideInInspector]
	public GameEventRewardView RewardView; //Field offset: 0xF0
	[CompilerGenerated]
	private Action 与一丟丛丞丌丒丌万; //Field offset: 0xF8
	[CompilerGenerated]
	private Action 上丕丂专丂丟世不下; //Field offset: 0x100
	private PetRenameWindov 丕七业丅万丝丝七丞; //Field offset: 0x108
	private LotteryPityViewBase 丄丏丌一下与三丌七; //Field offset: 0x110
	private 丐三世三丄丞丛丘万 丈丁下丁三丙丌丆三; //Field offset: 0x118
	private bool 上丞丌丒丐业丏丏丟; //Field offset: 0x120
	private readonly List<DroppedItemData> 丝七不东东上七丐且; //Field offset: 0x128
	private Coroutine 不丆一丄丟丘业丞不; //Field offset: 0x130
	private bool 不丝丄丅世业专与丞; //Field offset: 0x138
	private Coroutine 专丛丛丘一丂丘三丆; //Field offset: 0x140
	private bool 丑丁丄丐三丗丐上丘; //Field offset: 0x148

	public event Action 上丕丂专丂丟世不下
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action 与一丟丛丞丌丒丌万
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal bool 一且三丁且且丌七丑
	{
		internal get { } //Length: 32
	}

	internal bool 丁业丕丆丑一丆丒丛
	{
		internal get { } //Length: 860
	}

	private static string 丂丆丛丐丒一丕丁丅
	{
		private get { } //Length: 83
	}

	internal bool 丄三丆丑七丞丝下丞
	{
		internal get { } //Length: 114
	}

	private static string 下上七专丈丐丈丅世
	{
		private get { } //Length: 83
	}

	private static string 丑丕东丏丛丕三丟三
	{
		private get { } //Length: 83
	}

	private LotteryPityViewBase 丗一上丙丂丐丕七丗
	{
		private get { } //Length: 408
	}

	public GameEventGui() { }

	[CompilerGenerated]
	public void add_OnTouchBlockerDisabled(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OnTouchBlockerEnabled(Action 丞丟丟上七丗不下丐) { }

	protected virtual void Awake() { }

	internal virtual void BackRequest() { }

	public void HandleCoinsShop() { }

	public void Hide() { }

	public virtual void HideWindow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerDisabled(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerEnabled(Action 丞丟丟上七丗不下丐) { }

	public virtual void SetContext(丘丌丑专七专七世丈 丁与丆丞且丄七下与) { }

	public virtual void ShowBuyCurrencyGui(string 丞东丙丄丑丈专丝丆) { }

	public void ShowChildEventInfo() { }

	public void ShowCurrentEventInfo(int 一丐丈万丆丌丁下且) { }

	public void ShowCurrentEventInfo() { }

	public void ShowInfo() { }

	public void ShowRewardsHistory() { }

	public virtual void ShowWindow(丘丌丑专七专七世丈 丁与丆丞且丄七下与 = null) { }

	public void Spin() { }

	public virtual void Spin(int 东不丅丞丞一与丗一) { }

	protected virtual void Start() { }

	public void U_GoToEventHub() { }

	protected virtual void Update() { }

	private static string 一丁丘丄下丞上丆丟() { }

	[IteratorStateMachine(typeof(丌丕丑丈万且一丑与))]
	private IEnumerator 一丅丂丝丛专丐丆不() { }

	private void 丁丁丗丁丕丝丂丆七() { }

	private void 丁丄下上丞丕业丞丙(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞) { }

	internal void 丁专丑丂一丄丐不与(bool 丒东专世丞丈丕东丏 = true, bool 丑丆丕与且不万专丒 = false) { }

	[IteratorStateMachine(typeof(丝世丕丛丄下丁三丆))]
	private IEnumerator 七世东丘丌不丌丌丈(LotteryPityViewBase 东丌万不上东专东丌, List<丈丁一丈丅且丂上丐> 丝丞丈业丑丘丏丛与) { }

	private void 丄下下业七丐不与丙() { }

	private void 万下丈世丆丈不丈上(bool 且丞且丄丂东一且丏) { }

	internal bool 三丞丕专下丒业业丈() { }

	internal void 丌丂丛上丐上下东丂(int 一丐丈万丆丌丁下且) { }

	internal void 丌丄丅丞丟丌下丐丐(bool 下丛万丄丈一丗丘丕) { }

	private void 丌丘丕丑丙业丐一丈() { }

	internal bool 与丙丗一上丐三丟丝() { }

	private static string 丏下丅丄丐丁上一东() { }

	private void 丏下丐业丙丞丄业丐() { }

	private static 丐三世三丄丞丛丘万 丏丝丈东丛下且丁一(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, int 东不丅丞丞一与丗一, bool 丐与丈丑与丒丆丗世, List<DroppedItemData> 业上丑万丄丒丌东丈) { }

	private LotteryPityViewBase 丑与且丆丗东一丒丕() { }

	private void 丑丗上下丟东东丅且() { }

	private bool 丑世丂丈丙业东丛万() { }

	[IteratorStateMachine(typeof(丏万丄业丈丘丏丑丞))]
	private IEnumerator 丑东上东上丈一三丛(LotteryPityViewBase 东丌万不上东专东丌, 丐三世三丄丞丛丘万 且三丆丈丙丏东丏业, Action 七丕丁丅丑丝且世下) { }

	internal virtual void 丒丙丘丐丄丝东丄业(object 世丑丆世丁丌七与专) { }

	[IteratorStateMachine(typeof(且丝丐不三丛丆丄丌))]
	private IEnumerator 丗不七且业丏业丏丂() { }

	private void 丗丙丘丒万七丒丑七() { }

	internal bool 丕丅丑丞与不不丒七() { }

	private static string 丕世东丙万丂上上七() { }

	internal void 世专一下丝丂丒上丛(bool 下丛万丄丈一丗丘丕) { }

	private void 世丘丌万专丏丐丄万(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞) { }

	private void 业万丑丑东丞下丗丞() { }

	private void 业且丟七丟三丄业专(bool 丄丌万一专丁丆丕丄) { }

	private void 丛七不丁丟丝专丞东() { }

	private void 东丕不丈丅丐业丁专() { }

	private void 东丛下七丅丘一下上() { }

	private void 丝丗且专业丈丞与七(DroppedItemData 丐丄丗丑丗丁丆万丁) { }

	private void 丝世业七丕丛万丐一() { }

	internal static void 丟万下丑不丞丝丞且(GameEventExtendedEventInfoView 丛东丝一东丏上丂三) { }

}
