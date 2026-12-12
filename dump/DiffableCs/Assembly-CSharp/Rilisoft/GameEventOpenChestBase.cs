namespace Rilisoft;

internal abstract class GameEventOpenChestBase : BannerWindowWithBack
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丙丁丁丗丌丗丁丘丝, Boolean> <>9__40_0; //Field offset: 0x8
		public static Func<Int32, 与丐丙丟上一丙丌丌, Boolean> <>9__44_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 一下丏丏丑不丕丌七(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 世丄万丝万丛上七丕(int chestId, 与丐丙丟上一丙丌丌 type) { }

	}

	[CompilerGenerated]
	private sealed class 七丘丘丝丝丝不上丙 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七丘丘丝丝丝不上丙(int <>1__state) { }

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
	private sealed class 丛世下丆丑万且丝东
	{
		public GameEventOpenChestBase <>4__this; //Field offset: 0x10
		public 丝丒七不丟丄丕下丄 gameEvent; //Field offset: 0x18
		public 丙丁丁丗丌丗丁丘丝 chest; //Field offset: 0x20
		public Action endlessScrollEndAction; //Field offset: 0x28
		public 丘丒七万丁丅下且丆 spinPrice; //Field offset: 0x30

		public 丛世下丆丑万且丝东() { }

		internal void 业丈丘丕七丆丅丂丛(且丐丟丕丕万世丄丂 result) { }

	}

	[CompilerGenerated]
	private static Action 丑且丆世万与东丂七; //Field offset: 0x0
	internal static BannerWindowType 七丗丁丘丛丏三丙丄; //Field offset: 0x8
	internal static int 丙一丈丕丛一且不丁; //Field offset: 0xC
	[SerializeField]
	private ThreeChestsGameEventView _spinView; //Field offset: 0x1A8
	[SerializeField]
	private GEGuiObjectApplyer _chestApplyer; //Field offset: 0x1B0
	[SerializeField]
	private TextGroup _chestName; //Field offset: 0x1B8
	private GameEventRewardView 下世且丞丁不世丘丞; //Field offset: 0x1C0
	[CompilerGenerated]
	private 丝丒七不丟丄丕下丄 <三丛上万丗丆专与七>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private 丙丁丁丗丌丗丁丘丝 <丝不丕下丄世七业丈>k__BackingField; //Field offset: 0x1D0
	private bool 丛万不丑专丌丆丂上; //Field offset: 0x1D8
	private bool 丌七丈世与上丝丄不; //Field offset: 0x1D9
	private bool 丞丞丗丂七丛丄丒丆; //Field offset: 0x1DA
	private bool 东丂丌不丟丅丆丘万; //Field offset: 0x1DB
	private bool 丙丕丙丐东丂三世丂; //Field offset: 0x1DC
	private bool 丙东不丕万丑东丄丆; //Field offset: 0x1DD
	private bool 丛丝丘丝业丒丌丘丘; //Field offset: 0x1DE
	private bool 东丞且上业丁业丒丌; //Field offset: 0x1DF
	private Color 丕丁丈专一业丈与丏; //Field offset: 0x1E0
	private bool 丗丞丑丈上丐丌三丞; //Field offset: 0x1F0
	protected Nullable<Single> 一丄且丒丆七东丏不; //Field offset: 0x1F4
	private Coroutine 丟丌丂丁丞丅丅万世; //Field offset: 0x200

	internal static event Action 丑且丆世万与东丂七
	{
		[CompilerGenerated]
		internal add { } //Length: 238
		[CompilerGenerated]
		internal remove { } //Length: 238
	}

	internal static bool 丁不七且丞世一三与
	{
		internal get { } //Length: 82
	}

	internal static bool 上丏丝世丁丙三丝专
	{
		internal get { } //Length: 559
	}

	internal 丙丁丁丗丌丗丁丘丝 丏且丏丟丝丟万一丆
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	protected bool 世且丒不东万专下三
	{
		 get { } //Length: 12
	}

	internal 丝丒七不丟丄丕下丄 东三丕东丟万世专丆
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private static GameEventOpenChestBase() { }

	protected GameEventOpenChestBase() { }

	public virtual void Back() { }

	public virtual void Hide() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	[CompilerGenerated]
	private void 丁丘丈丝丐丗下七丕(丝丒七不丟丄丕下丄 丞丟丙丅下万丒丙七) { }

	internal static void 丂三丁丗丘丛与下丁(int 丟万丙丙丘且丛三下, BannerWindowType 丁丒丏丁下丕丝丂丘) { }

	internal static void 丂三丁丗丘丛与下丁(BankBannersHolder 下丑丆丘专丙丌与丆, int 丟万丙丙丘且丛三下, BannerWindowType 丁丒丏丁下丕丝丂丘, 丛专世丗不世且丛专 丕专丅世丅丟丌丘丞 = null, Action<BannerWindow> 丗丝丁下下东一七下 = null, Action 业丛丙丅丗不丕丞上 = null) { }

	private void 七丟丐七丕丘上丈万() { }

	internal static Nullable<与丐丙丟上一丙丌丌> 丅丐丁与丅丟丈丟且(int 丟万丙丙丘且丛三下, Func<Int32, 与丐丙丟上一丙丌丌, Boolean> 丑丞上丁与专丆丂丑) { }

	protected override void 丅丑丞万丟丑丒万丌(bool 丟一三丘丛专丛丂不) { }

	private void 三丄专丘上上且且丕() { }

	protected override void 三丘七丛东且丕丈世() { }

	protected abstract void 上世丟丐丈丘丛丝丝() { }

	protected bool 下下丑丈丝丁丐丌三() { }

	[CompilerGenerated]
	private void 与丈专丈万丂丑一丘(丙丁丁丗丌丗丁丘丝 丞丟丙丅下万丒丙七) { }

	internal static bool 丏丂丆丅业丅丐专丆() { }

	private void 丏丂丗业丄丂丄丗上() { }

	private void 丐不丈业丗丗不丌丟() { }

	[CompilerGenerated]
	internal 丙丁丁丗丌丗丁丘丝 丐业不丙上丒丕丙丕() { }

	private void 丒七一丑七三专丑丝() { }

	internal static bool 且丕丕丈一下业下丅() { }

	[CompilerGenerated]
	internal static void 丕丁丅不丞万丕不丟(Action 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(七丘丘丝丝丝不上丙))]
	private IEnumerator 世丕且丏丂专丒不且() { }

	[CompilerGenerated]
	internal 丝丒七不丟丄丕下丄 业丝下三丝万丐丈万() { }

	[CompilerGenerated]
	internal static void 丝丄丗丌丄丌丛七万(Action 丞丟丙丅下万丒丙七) { }

	protected override void 丝丞丄下丝且丞丙丒() { }

	private void 丞下丟不丘丙丁丞丙() { }

	private void 丞丞丟丝三丟丁万丝() { }

}
