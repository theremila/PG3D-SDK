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

		internal bool 一且丞丌且丛丁与专(DroppedItemData i) { }

		internal bool 一丘世丒丑丁丝丆丙(DroppedItemData item) { }

		internal bool 丂丒丛丂丂丙丝不与(GameObject desc) { }

		internal GameEventItem 三东丅丟世丆丐不上(DroppedItemData i) { }

		internal GameEventItemData 与丛三七丂丒万且丅(DroppedItemData d) { }

		internal bool 且上丌且丐丞且丘与(LotteryPityViewBase view) { }

		internal bool 且丝丙三丞丑丄且丆(DroppedItemData item) { }

		internal GameEventItemData 东丅丈丙不丏丟丁且(DroppedItemData i) { }

		internal bool 东丛丝丏丘一丂丐丄(DroppedItemData item) { }

	}

	[CompilerGenerated]
	private sealed class 丅丘丆丒丏丟丁七且
	{
		public GameEventGui <>4__this; //Field offset: 0x10
		public 丘丒七万丁丅下且丆 spinPrice; //Field offset: 0x18
		public 丝丒七不丟丄丕下丄 gameEvent; //Field offset: 0x20
		public int spinsCount; //Field offset: 0x28
		public bool isFreeSpin; //Field offset: 0x2C
		public 丙丁丁丗丌丗丁丘丝 selectedChest; //Field offset: 0x30
		public Nullable<GameEventType> type; //Field offset: 0x38

		public 丅丘丆丒丏丟丁七且() { }

		internal void 丒一丐东丌七丈一且() { }

		internal void 丕万丛与丛三丛丝丛() { }

	}

	[CompilerGenerated]
	private sealed class 万丗丛上三专三丂东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<丙专下丙万丂东万万> pending; //Field offset: 0x20
		public GameEventGui <>4__this; //Field offset: 0x28
		private 丙丘东丑丐丒丒丘且 <>8__1; //Field offset: 0x30
		public LotteryPityViewBase pityView; //Field offset: 0x38
		private Enumerator<丙专下丙万丂东万万> <>7__wrap1; //Field offset: 0x40
		private 丙专下丙万丂东万万 <guarantee>5__3; //Field offset: 0x58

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
		public 万丗丛上三专三丂东(int <>1__state) { }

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
	private sealed class 上丏丐丕七一丏东万
	{
		public Action endlessScrollEndAction; //Field offset: 0x10
		public 丘丒七万丁丅下且丆 analyticsPrice; //Field offset: 0x18
		public 一丙东丛下丛丂丁丆 pityBefore; //Field offset: 0x20
		public int superBefore; //Field offset: 0x28
		public 丅丘丆丒丏丟丁七且 CS$<>8__locals1; //Field offset: 0x30

		public 上丏丐丕七一丏东万() { }

		internal void 丆业东丗丘丐丂丙万(且丐丟丕丕万世丄丂 result) { }

	}

	[CompilerGenerated]
	private sealed class 丌丗七丗丒三东万一
	{
		public int chestId; //Field offset: 0x10

		public 丌丗七丗丒三东万一() { }

		internal bool 且三丞与丞丟七丗丗(丙丁丁丗丌丗丁丘丝 c) { }

	}

	[CompilerGenerated]
	private sealed class 丒丆丅业丑丟丘丝万
	{
		public int chestId; //Field offset: 0x10

		public 丒丆丅业丑丟丘丝万() { }

		internal bool 丒丒丘丝七丒下丘下(丙丁丁丗丌丗丁丘丝 c) { }

	}

	[CompilerGenerated]
	private sealed class 丒与丌丅丗上万丐三
	{
		public List<DroppedItemData> readyForDropItems; //Field offset: 0x10
		public Nullable<GameEventType> type; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20

		public 丒与丌丅丗上万丐三() { }

		internal void 丏丑丒丑丞丁丈丛丐() { }

	}

	[CompilerGenerated]
	private sealed class 且丈专丟丈一一且丞 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丈专丟丈一一且丞(int <>1__state) { }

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
	private sealed class 丙丗丆丂东三丁专万 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙丗丆丂东三丁专万(int <>1__state) { }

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
	private sealed class 丙丘东丑丐丒丒丘且
	{
		public bool closed; //Field offset: 0x10

		public 丙丘东丑丐丒丒丘且() { }

		internal void 业下丄丙万丁丒与丑() { }

	}

	[CompilerGenerated]
	private sealed class 丟丞且丑世丌业丝且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		public LotteryPityViewBase pityView; //Field offset: 0x28
		public 与丑万丙丒丟丑丒丟 show; //Field offset: 0x30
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
		public 丟丞且丑世丌业丝且(int <>1__state) { }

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
	private Action 七丐业丗丕七丒丙不; //Field offset: 0xF8
	[CompilerGenerated]
	private Action 东丗丗丕丞且丛丒下; //Field offset: 0x100
	private PetRenameWindov 一丏且东丑丏丞丛丄; //Field offset: 0x108
	private LotteryPityViewBase 七丑且丆专丂丂万与; //Field offset: 0x110
	private 与丑万丙丒丟丑丒丟 与丛三丂丝丑丗丝丕; //Field offset: 0x118
	private bool 丂与丝丘上下丗上且; //Field offset: 0x120
	private readonly List<DroppedItemData> 东三丝丙丏丒丈丙东; //Field offset: 0x128
	private Coroutine 丄丘丘丕专丞丝丁丂; //Field offset: 0x130
	private bool 丒与丗一专丞东丈丝; //Field offset: 0x138
	private Coroutine 一业丝三万丆丘七丂; //Field offset: 0x140
	private bool 丟丝丆且东丒业丄丗; //Field offset: 0x148

	public event Action 七丐业丗丕七丒丙不
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action 东丗丗丕丞且丛丒下
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal bool 一丙七与且与七上丞
	{
		internal get { } //Length: 32
	}

	private static string 丄三丛一上三丑一丌
	{
		private get { } //Length: 83
	}

	private static string 丅七丞万丝专七与专
	{
		private get { } //Length: 83
	}

	internal bool 万丕丘业丞丝丙世丑
	{
		internal get { } //Length: 860
	}

	private static string 丈专下丙万丝下三丏
	{
		private get { } //Length: 83
	}

	internal bool 丗丙丛丐丑丈专下丞
	{
		internal get { } //Length: 114
	}

	private LotteryPityViewBase 丟丒丆丅三东丆且丌
	{
		private get { } //Length: 408
	}

	public GameEventGui() { }

	[CompilerGenerated]
	public void add_OnTouchBlockerDisabled(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnTouchBlockerEnabled(Action 丞丟丙丅下万丒丙七) { }

	protected virtual void Awake() { }

	internal virtual void BackRequest() { }

	public void HandleCoinsShop() { }

	public void Hide() { }

	public virtual void HideWindow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerDisabled(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerEnabled(Action 丞丟丙丅下万丒丙七) { }

	public virtual void SetContext(丝丒七不丟丄丕下丄 丁丝七丟丅丑丁丛丌) { }

	public virtual void ShowBuyCurrencyGui(string 丕丑丂丛业丅东丐丙) { }

	public void ShowChildEventInfo() { }

	public void ShowCurrentEventInfo(int 丟万丙丙丘且丛三下) { }

	public void ShowCurrentEventInfo() { }

	public void ShowInfo() { }

	public void ShowRewardsHistory() { }

	public virtual void ShowWindow(丝丒七不丟丄丕下丄 丁丝七丟丅丑丁丛丌 = null) { }

	public void Spin() { }

	public virtual void Spin(int 一丐丘丅丛丑丆丈丞) { }

	protected virtual void Start() { }

	public void U_GoToEventHub() { }

	protected virtual void Update() { }

	internal void 一丞丘丅万丄丑丏业(int 丟万丙丙丘且丛三下) { }

	private void 丁丂丗七世与丂万七() { }

	private static 与丑万丙丒丟丑丒丟 丁与东且下丘东丁丁(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, int 一丐丘丅丛丑丆丈丞, bool 丟丈丞世且一下上丘, List<DroppedItemData> 丟不丑丐下丏丂丝不) { }

	private void 丁专丗丞丟丐丘专东() { }

	private void 丁丞不丝专丟与业丌() { }

	internal void 丄万业世丅一不丗丘(bool 且丒丂上丈专世上丛 = true, bool 一且且七丗丟上东下 = false) { }

	private void 丄丈三专丂丅丅丛业() { }

	private static string 丄不丄丑三一丏丅丏() { }

	private void 丄丗下与世丆丄上丞(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	private void 丅七丝万专下丝丐世(bool 丐丂上丁丂万且且不) { }

	internal void 丅且且丐丄世丑下丟(bool 一丕丝且丌业丕不业) { }

	private void 丅丝丑三上丛丗万一(bool 丗三丛丄与丁丆丗丆) { }

	internal static void 万丗丂万丈上丛丐东(GameEventExtendedEventInfoView 丌丒丞丏丅世丙万且) { }

	private bool 万丘业丒专丟丌丗丈() { }

	internal bool 三世三丅三且下上丄() { }

	[IteratorStateMachine(typeof(万丗丛上三专三丂东))]
	private IEnumerator 三丞万丆一丗丏丈丗(LotteryPityViewBase 不丆与丏丗不丅东丆, List<丙专下丙万丂东万万> 丆丙一丟丙一丄不丈) { }

	private static string 下一丒一世万丅丛丒() { }

	private LotteryPityViewBase 下丆丌与业专丑丂丝() { }

	private void 丌丄下丘丈七丛下上() { }

	private void 丌丙东下与万一上业() { }

	private void 与业业丏丒丞上丒业() { }

	[IteratorStateMachine(typeof(丟丞且丑世丌业丝且))]
	private IEnumerator 丏三丙丆丅不不上丂(LotteryPityViewBase 不丆与丏丗不丅东丆, 与丑万丙丒丟丑丒丟 专丙丏丒不三三三与, Action 丝丏丈丗丌丅丈丙丟) { }

	internal bool 丐丁上东丈丝且丐三() { }

	private void 丒丄丌不丞丅与丄丅() { }

	[IteratorStateMachine(typeof(且丈专丟丈一一且丞))]
	private IEnumerator 丒专丐丆丘不丘三丐() { }

	private void 丒丙业专不东丙世丅() { }

	internal bool 丗下丆丆东丑丝丅世() { }

	private void 且丁且丆丏下专丑丗(DroppedItemData 与丟丒下上世丒丗上) { }

	private static string 世丑东丂丘丁且丝三() { }

	[IteratorStateMachine(typeof(丙丗丆丂东三丁专万))]
	private IEnumerator 世丕且丏丂专丒不且() { }

	internal void 丘万丝丞一专丟一万(bool 一丕丝且丌业丕不业) { }

	private void 业丆世丘丈丁丑世丟() { }

	internal virtual void 业丛丒丂东万东丈丏(object 丞一专下丝业丐下丒) { }

	private void 丛丙丝丟丏东丘丄三(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	private void 丞丕丂丘丁丞丌丗三() { }

}
