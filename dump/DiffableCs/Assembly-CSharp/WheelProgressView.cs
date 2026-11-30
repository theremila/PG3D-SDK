//Type is in global namespace

internal sealed class WheelProgressView : BaseProgressView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<七世丒丂不万上丅东, Boolean> <>9__47_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 与丆丑丌万丌丛三丞(七世丒丂不万上丅东 x) { }

	}

	[CompilerGenerated]
	private sealed class 丁丆世丐丛下丝丝丌
	{
		public 七世丒丂不万上丅东 cell; //Field offset: 0x10

		public 丁丆世丐丛下丝丝丌() { }

		internal bool 业丟丂专丕丐丝丒丆(BaseProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 丏丐丅业上丛上丅丝
	{
		public WheelProgressView <>4__this; //Field offset: 0x10
		public WheelProgressCellView resultCell; //Field offset: 0x18

		public 丏丐丅业上丛上丅丝() { }

		internal void 丅不丙不丈丅三丞专() { }

	}

	[CompilerGenerated]
	private sealed class 丟丄丒丏丂丁专丝丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丂丒丞丙三世丑且业 spinResultData; //Field offset: 0x20
		public WheelProgressView <>4__this; //Field offset: 0x38
		private 七上丅东丝且丁丂丛 <serverRoll>5__2; //Field offset: 0x40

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
		public 丟丄丒丏丂丁专丝丒(int <>1__state) { }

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
	protected IDisposable 丁丌业丌万丌丗丗丑; //Field offset: 0x1C8
	private ReusableRewardedVideo 世上丆万丕丝且万丌; //Field offset: 0x1D0
	private 与丁丛丈不七一东世 不丐三万上与丛东丛; //Field offset: 0x1D8
	private List<WheelProgressCellView> 丛丗丁专丏与上世丒; //Field offset: 0x1E0
	[CompilerGenerated]
	private bool <丌丆丛与丗与丕丑万>k__BackingField; //Field offset: 0x1E8
	private Coroutine 丅业丅一东七丙丙且; //Field offset: 0x1F0
	private bool 业业业丂丘上丑与不; //Field offset: 0x1F8
	private bool 丁丄丑万东丗不万丐; //Field offset: 0x1F9
	private WheelProgressCellView 丆下丝丛一丂三丛不; //Field offset: 0x200
	private 七上丅东丝且丁丂丛 丝世丙丈且丕丂下丕; //Field offset: 0x208

	internal bool 丌丁丕丗七丞丝万丝
	{
		internal get { } //Length: 8
	}

	internal ReusableRewardedVideo 丑不上丅丑丆一不三
	{
		internal get { } //Length: 384
	}

	internal 与丁丛丈不七一东世 丙丐丞丂东业丁丈丂
	{
		internal get { } //Length: 8
	}

	internal bool 东丟丝一丟与与丌丏
	{
		internal get { } //Length: 8
	}

	internal bool 丟下丈万专世世东上
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public WheelProgressView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_SkipSpinRewardAnimation() { }

	public void U_SpinPaid() { }

	private void 一丑丕世丞丟丞专一() { }

	internal 与丁丛丈不七一东世 丁丗丄丞丑丒万丛丌() { }

	[CompilerGenerated]
	private void 丂上业七丅三不丗万(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	private void 丂丝丌丅丁下丐丐丂() { }

	private void 七丆世丌万丝丝不丁(丂丒丞丙三世丑且业 丘丅丂丒不且丗七丘) { }

	private void 七丞丘七三丞与世丗() { }

	[CompilerGenerated]
	internal bool 丄东七业丒下丝丒东() { }

	private void 丅一丁丛下丝丈七一() { }

	internal bool 丆丌丟丘丁万七丌丈() { }

	protected virtual void 丈丛丗业丗丗丁丙丑() { }

	internal virtual void 三丄丕丟丕三业丞丝() { }

	internal bool 上七丁丅丞丙业丙七(WheelProgressCellView 丁万丙丕丘丛且丑丐) { }

	[CompilerGenerated]
	internal void 上专丝世丛丆丌丈业(bool 丞丟丟上七丗不下丐) { }

	private void 下丝丝丌丆丏下丁丘(与丁丛丈不七一东世 丟丁丄丄专丝丐丘丂, 下下丞丆丐丁丐下丄 业七丟丛丏丞专丒丂) { }

	[CompilerGenerated]
	private void 不万与丏丆丂业丆世(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	internal bool 不丑世上丟丙丅丒丏() { }

	private void 丏丆丕与丗丄丞丕且(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, 丏丄上丑丆丏丝丘业 上东丄世丂丁七丈丝) { }

	internal void 丐丄丄上丛丙丏世丌(WheelSpinnerBase 东丘且丟一三丄丁且, IReadOnlyList<WheelProgressCellView> 丐丆七一一七七丒丐) { }

	private void 丑丙丞丅丟丟丕丗丄() { }

	protected virtual void 专丛与丝七东丛不一() { }

	private void 丗丄专丌丑且上一不() { }

	internal void 且万世丐丝三丒上且() { }

	private void 丕丗丘丈万丒丌专不() { }

	private void 世丄世丆丒专丝丛丅(int 且丌丑丟丟一世不丙, bool 东丞丟上上专上丗专 = false) { }

	internal static bool 世世丁万上七丏丈丗(bool 下丆丄丄丄三丞丘丏, bool 一丕万且与与丛丞丘, 与丁丛丈不七一东世 丄丛东不三万丟丘万, 与丁丛丈不七一东世 丟丁丄丄专丝丐丘丂, bool 丅与丝万下丗三丅丈) { }

	private void 丘三与不丞世世世万(WheelSpinnerBase 东丘且丟一三丄丁且) { }

	internal virtual void 丙一丈丞上万丑业丝(七一东丅丛丞东不丙 丈丟丌丞丕丛东丛丄) { }

	protected virtual void 业丁丞上丅丕专三丄() { }

	protected virtual void 业丕丗世与世专与丞() { }

	internal ReusableRewardedVideo 业世七下丄三丑专丒() { }

	private void 丛下丒丑一丝丑丈三(WheelSpinnerBase 东丘且丟一三丄丁且) { }

	private void 丛丞东丝丙丈丙丅丞() { }

	private void 丝丁丅七丑丘丆丁丈() { }

	[IteratorStateMachine(typeof(丟丄丒丏丂丁专丝丒))]
	private IEnumerator 丞丒丈业三丙丞不丑(丂丒丞丙三世丑且业 丘丅丂丒不且丗七丘) { }

}
