namespace Rilisoft;

internal abstract class GameEventOpenChestBase : BannerWindowWithBack
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上上世丏丟丁丝一三, Boolean> <>9__40_0; //Field offset: 0x8
		public static Func<Int32, 丑丐三一三专丙专丝, Boolean> <>9__44_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 万丒不丙丝丛丅不丁(int chestId, 丑丐三一三专丙专丝 type) { }

		internal bool 不丁七世业丂下丙专(上上世丏丟丁丝一三 c) { }

	}

	[CompilerGenerated]
	private sealed class 且丐丂丙下下与一丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventOpenChestBase <>4__this; //Field offset: 0x20
		private DroppedItemData <reward>5__2; //Field offset: 0x28
		private GameEventItemContainer <container>5__3; //Field offset: 0x30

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
		public 且丐丂丙下下与一丅(int <>1__state) { }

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
	private sealed class 丘丄不丘专专丗三丕
	{
		public GameEventOpenChestBase <>4__this; //Field offset: 0x10
		public 丘丌丑专七专七世丈 gameEvent; //Field offset: 0x18
		public 上上世丏丟丁丝一三 chest; //Field offset: 0x20
		public Action endlessScrollEndAction; //Field offset: 0x28
		public 七丈丂专丐丒丄专东 spinPrice; //Field offset: 0x30

		public 丘丄不丘专专丗三丕() { }

		internal void 且丝丈且三丂丏丕丗(丗丏丑丌业不业丅丛 result) { }

	}

	[CompilerGenerated]
	private static Action 与丗丂上丏丙丒下不; //Field offset: 0x0
	internal static BannerWindowType 专下业丒丆业丅丗业; //Field offset: 0x8
	internal static int 且丐与与东丄专丐丈; //Field offset: 0xC
	[SerializeField]
	private ThreeChestsGameEventView _spinView; //Field offset: 0x1A8
	[SerializeField]
	private GEGuiObjectApplyer _chestApplyer; //Field offset: 0x1B0
	[SerializeField]
	private TextGroup _chestName; //Field offset: 0x1B8
	private GameEventRewardView 东一丂丅丛丁丐丞丛; //Field offset: 0x1C0
	[CompilerGenerated]
	private 丘丌丑专七专七世丈 <与丌丄专东业上丐丑>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private 上上世丏丟丁丝一三 <丟丄丁丕丛东丂丘丈>k__BackingField; //Field offset: 0x1D0
	private bool 丛且丌丒与专东三一; //Field offset: 0x1D8
	private bool 丒丏丂专东七丒东丈; //Field offset: 0x1D9
	private bool 一丟丐世东与丌丒丆; //Field offset: 0x1DA
	private bool 下东丘且丘专丘世丆; //Field offset: 0x1DB
	private bool 三世丑丕丘与丒业丏; //Field offset: 0x1DC
	private bool 丛丂丁丌丗丆一丆丂; //Field offset: 0x1DD
	private bool 七丄下丑丙丙丟东丝; //Field offset: 0x1DE
	private bool 丂丁一东丑丅下丝且; //Field offset: 0x1DF
	private Color 丝丑丁丐三丝丒丅专; //Field offset: 0x1E0
	private bool 万丏丕丄丏丛丁世丕; //Field offset: 0x1F0
	protected Nullable<Single> 丒专丟丛三七万上万; //Field offset: 0x1F4
	private Coroutine 丛东丅上丏且丗且下; //Field offset: 0x200

	internal static event Action 与丗丂上丏丙丒下不
	{
		[CompilerGenerated]
		internal add { } //Length: 238
		[CompilerGenerated]
		internal remove { } //Length: 238
	}

	protected bool 丂丝业丆丘丛丂丘丈
	{
		 get { } //Length: 12
	}

	internal static bool 万世业下丑世下业东
	{
		internal get { } //Length: 82
	}

	internal 上上世丏丟丁丝一三 三丁万不丞丄丆上丛
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丘丌丑专七专七世丈 与丐七与下丞丘丘丐
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal static bool 且丄丆上丌丁东上丕
	{
		internal get { } //Length: 559
	}

	private static GameEventOpenChestBase() { }

	protected GameEventOpenChestBase() { }

	public virtual void Back() { }

	public virtual void Hide() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	[CompilerGenerated]
	internal static void 一丁不丗丛一丅丟与(Action 丞丟丟上七丗不下丐) { }

	protected abstract void 一丗丛专下世业丑丐() { }

	[CompilerGenerated]
	private void 一丛丞不东丗丅丄业(上上世丏丟丁丝一三 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丁丐七丂丄丌与不丒(丘丌丑专七专七世丈 丞丟丟上七丗不下丐) { }

	private void 丄万丕丆丙东专丄丑() { }

	private void 三丏丕七且丘丏丄丘() { }

	protected override void 三专丝丗丄丘丑下业(bool 三丗万丅且专丑丆且) { }

	private void 三丕丏丗丒丛与丑丏() { }

	protected bool 三丞丈且丄下与丘七() { }

	private void 上丗丛丕一丑七丅业() { }

	internal static void 上业万丘丆业丑丝丝(int 一丐丈万丆丌丁下且, BannerWindowType 丗下丏丄丝东丒三丞) { }

	internal static void 上业万丘丆业丑丝丝(BankBannersHolder 世丆七丆丐丝丗七丁, int 一丐丈万丆丌丁下且, BannerWindowType 丗下丏丄丝东丒三丞, 丕丅丅丒丒万丗丏丅 丕丄丅专丑下丙丙丁 = null, Action<BannerWindow> 丝丟丙下丗专上丘丕 = null, Action 丐业丙丐万与且丘丁 = null) { }

	[CompilerGenerated]
	internal 上上世丏丟丁丝一三 丌一与丕丈七丂丝东() { }

	internal static Nullable<丑丐三一三专丙专丝> 不与三丏与丂丏丝丁(int 一丐丈万丆丌丁下且, Func<Int32, 丑丐三一三专丙专丝, Boolean> 丌丞丅丙上丞丅丂七) { }

	[CompilerGenerated]
	internal static void 不丛丗丒丐丛丂丈东(Action 丞丟丟上七丗不下丐) { }

	private void 与丒丘丈丝与三丏业() { }

	private void 丐万丕丛丗七丟丞丙() { }

	internal static bool 丐丕且丞丅与丄上万() { }

	internal static bool 专世不丌丙不上丏与() { }

	[IteratorStateMachine(typeof(且丐丂丙下下与一丅))]
	private IEnumerator 丗不七且业丏业丏丂() { }

	protected override void 丕下丟上下三万丒丁() { }

	[CompilerGenerated]
	internal 丘丌丑专七专七世丈 丙上丞丕世丆三丟与() { }

	protected override void 东不丞东丂不丄不丕() { }

	private void 丟丅一不丕丞下与丗() { }

}
