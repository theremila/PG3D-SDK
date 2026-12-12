//Type is in global namespace

internal sealed class WheelProgressView : BaseProgressView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<与丙丐丄丟万丏专东, Boolean> <>9__47_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 下丂三丕丙业丕丅丆(与丙丐丄丟万丏专东 x) { }

	}

	[CompilerGenerated]
	private sealed class 一上一丏丒丗丏丈丘
	{
		public WheelProgressView <>4__this; //Field offset: 0x10
		public WheelProgressCellView resultCell; //Field offset: 0x18

		public 一上一丏丒丗丏丈丘() { }

		internal void 一丅丙一丈下世万丄() { }

	}

	[CompilerGenerated]
	private sealed class 七丝丁上丗丄七丕丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丟丄丅上业丟不不丄 spinResultData; //Field offset: 0x20
		public WheelProgressView <>4__this; //Field offset: 0x38
		private 且与七丙万不丌与丝 <serverRoll>5__2; //Field offset: 0x40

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
		public 七丝丁上丗丄七丕丌(int <>1__state) { }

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
	private sealed class 丞三不世丒万丟丐丐
	{
		public 与丙丐丄丟万丏专东 cell; //Field offset: 0x10

		public 丞三不世丒万丟丐丐() { }

		internal bool 丅丒专且丗七丙丆业(BaseProgressCellView x) { }

	}

	[SerializeField]
	private WheelSpinnerBase wheelSpinner; //Field offset: 0x130
	[SerializeField]
	private WheelLayout wheelLayout; //Field offset: 0x138
	[SerializeField]
	private MiniPoolGroup poolGroup; //Field offset: 0x140
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0x148
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0x150
	[SerializeField]
	[Space]
	[Space]
	private MessageBannerView messageBannerView; //Field offset: 0x158
	[SerializeField]
	private string locKeyProgressNotStarted; //Field offset: 0x160
	[SerializeField]
	private string locKeyNotEnoughPrice; //Field offset: 0x168
	[SerializeField]
	private string locKeyNotAvailable; //Field offset: 0x170
	[SerializeField]
	private string locKeyNotNeededAvailableCells; //Field offset: 0x178
	[SerializeField]
	[Space]
	[Space]
	private List<InventoryItemView> spinPrice; //Field offset: 0x180
	[SerializeField]
	private WheelSounds wheelSounds; //Field offset: 0x188
	[SerializeField]
	private TemplateEventViewComonentInfoBanner infoBanner; //Field offset: 0x190
	[SerializeField]
	internal TimerUI timerUntilStart; //Field offset: 0x198
	[SerializeField]
	private AdsUniversalView adsView; //Field offset: 0x1A0
	[SerializeField]
	private float spinResultAnimationTime; //Field offset: 0x1A8
	[SerializeField]
	private TextMesh leftCellsCount; //Field offset: 0x1B0
	[SerializeField]
	private UILabel totalCellsCount; //Field offset: 0x1B8
	[SerializeField]
	private string cellViewNameCustom; //Field offset: 0x1C0
	protected IDisposable 丆丆丙丆东丏丑上丗; //Field offset: 0x1C8
	private ReusableRewardedVideo 一丛专不丐丘专上丄; //Field offset: 0x1D0
	private 丈丌三丏丂上丟东丒 丞丕一丞丕丝丐丕上; //Field offset: 0x1D8
	private List<WheelProgressCellView> 一丁丕东丒上丆不万; //Field offset: 0x1E0
	[CompilerGenerated]
	private bool <业丛一专三丅丕丆世>k__BackingField; //Field offset: 0x1E8
	private Coroutine 丕丒一丆且丄丄丕丗; //Field offset: 0x1F0
	private bool 专丅丟丄业与丐东业; //Field offset: 0x1F8
	private bool 东不丒丕丑丌丂丌丏; //Field offset: 0x1F9
	private WheelProgressCellView 万专丞丙一丑与丗上; //Field offset: 0x200
	private 且与七丙万不丌与丝 丟丌三丞丞丙专丄且; //Field offset: 0x208

	internal bool 三丂一丌与丑丂丄一
	{
		internal get { } //Length: 8
	}

	internal 丈丌三丏丂上丟东丒 世业丘丞专丞专丘丄
	{
		internal get { } //Length: 8
	}

	internal ReusableRewardedVideo 丙丆上丝东丙丕丆东
	{
		internal get { } //Length: 384
	}

	internal bool 丙且丝丝丘丟丕丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal bool 丞七丑丑且万东丒七
	{
		internal get { } //Length: 8
	}

	public WheelProgressView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_SkipSpinRewardAnimation() { }

	public void U_SpinPaid() { }

	private void 一七业丐丌丄三一七(WheelSpinnerBase 万丟丆不丁丆丞且丞) { }

	private void 丁不万丈万上丒丟丆() { }

	internal bool 丂东三丙下丒丙丆丕() { }

	internal 丈丌三丏丂上丟东丒 丅丅丏丘与丅万万丑() { }

	protected virtual void 丆丁丙下万丛且丟一() { }

	private void 丆丒丈东一丆丟丈三() { }

	private void 丆丒上业丕丂丆三万() { }

	private void 万丆丗三丈下丟丗万(与丙丐丄丟万丏专东 丗丞丏与万业丘专业, 丗丅丗丆丁专上丁丅 丅丙与丈专丑丅丝业) { }

	private void 下丂丕丁丁下不专丏(int 丗丟世下不不丂丄丁, bool 丌丂世东丐七丟丁丐 = false) { }

	[CompilerGenerated]
	internal void 下丅专丛丈不上丟上(bool 丞丟丙丅下万丒丙七) { }

	private void 下上丌丗丄丂丄丁丄() { }

	internal void 丌七丏丄丂丆丝丆丝(WheelSpinnerBase 万丟丆不丁丆丞且丞, IReadOnlyList<WheelProgressCellView> 丈丛东丟业丘丛丗丕) { }

	private void 丌七专丆三上丆丐丛() { }

	private void 丌且下与丒丞万丞丕(WheelSpinnerBase 万丟丆不丁丆丞且丞) { }

	internal void 丏七与丑丐东丞丗丈() { }

	internal static bool 丐丗且丏丈丏丕七东(bool 丟丅万三业三业丁下, bool 丈丁丌丑丛丄丙丛丒, 丈丌三丏丂上丟东丒 丏丙丆丅专七万丅七, 丈丌三丏丂上丟东丒 丛世丞丈七丑且丆东, bool 丘万丂丅不丝丟一丙) { }

	protected virtual void 丐且世万丏世丘一丌() { }

	[CompilerGenerated]
	private void 丐业丘丈丐东丗世丆(InventoryItemView 丛丟丆丅丆丞丟丗丁) { }

	internal virtual void 丒丁万丄与丕一专丆() { }

	internal bool 丒丁业丛丈专丂丏丈() { }

	private void 专丂丄七丌东丁丘丕() { }

	protected virtual void 专丞丁东与专不丄丏() { }

	protected virtual void 且与丂世丟丝丅专丝() { }

	[CompilerGenerated]
	internal bool 且丛丄万上丙丙丙七() { }

	private void 丕丗丒丞七业丁万丈() { }

	private void 丕且丕东一丈与东上(丟丄丅上业丟不不丄 东不且丕三丘丄一丛) { }

	internal virtual void 世丅专与且万丌丗七(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	private void 世与丞与丘丆与一且() { }

	[IteratorStateMachine(typeof(七丝丁上丗丄七丕丌))]
	private IEnumerator 丘专不丒丛世一丝丟(丟丄丅上业丟不不丄 东不且丕三丘丄一丛) { }

	internal bool 业不丛一上业丟东丕(WheelProgressCellView 丝丅上且丂七丝丅上) { }

	internal ReusableRewardedVideo 丛且七丄丛丞丝丌丐() { }

	private void 丝与丆与不丈丕上丘(丈丌三丏丂上丟东丒 丛世丞丈七丑且丆东, 七业丟丅丘丄丏上丛 丁专七世丈一丐丌丙) { }

	private void 丝且不丄下专丅业上() { }

	[CompilerGenerated]
	private void 丞丑丙一丑七丟三丈(InventoryItemView 丛丟丆丅丆丞丟丗丁) { }

}
