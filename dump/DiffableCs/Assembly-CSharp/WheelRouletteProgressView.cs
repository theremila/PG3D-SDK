//Type is in global namespace

internal class WheelRouletteProgressView : BaseProgressView
{
	public class ViewSettings
	{
		[SerializeField]
		internal int cellsCount; //Field offset: 0x10
		[SerializeField]
		internal GameObject background; //Field offset: 0x18
		[SerializeField]
		internal List<BaseProgressCellView> cellViews; //Field offset: 0x20

		public ViewSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丆丁丏丐不与不专万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 丟丄丅上业丟不不丄 spinResultData; //Field offset: 0x28
		private Enumerator<与丙丐丄丟万丏专东> <>7__wrap1; //Field offset: 0x40
		private WheelProgressCellView <resultCellView>5__3; //Field offset: 0x58
		private Enumerator<WheelProgressCellView> <>7__wrap3; //Field offset: 0x60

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
		public 丆丁丏丐不与不专万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丌丐专不且专丛丅下() { }

		private void 丞且下七且丒三且专() { }

	}

	[CompilerGenerated]
	private sealed class 丆丕丁丅丆东丆专丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 丟丄丅上业丟不不丄 spinResultData; //Field offset: 0x28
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
		public 丆丕丁丅丆东丆专丒(int <>1__state) { }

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
	private sealed class 丌丐丟上东丈东且丒
	{
		public 与丙丐丄丟万丏专东 resultCell; //Field offset: 0x10

		public 丌丐丟上东丈东且丒() { }

		internal bool 世丕丈七一丝丆丞世(WheelProgressCellView x) { }

	}

	private static readonly HashSet<Int32> 丐丂不丞与丑丈丕丗; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 丆丛丝专丐东且丘三; //Field offset: 0x8
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0x130
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0x138
	[SerializeField]
	private MessageBannerView messageBannerView; //Field offset: 0x140
	[SerializeField]
	private List<InventoryItemView> spinPrice; //Field offset: 0x148
	[SerializeField]
	private List<WheelProgressCellView> allCellViews; //Field offset: 0x150
	[SerializeField]
	private GameObject blockPanel; //Field offset: 0x158
	[SerializeField]
	private List<ViewSettings> viewSettingsList; //Field offset: 0x160
	[SerializeField]
	private AdsUniversalView adsView; //Field offset: 0x168
	[SerializeField]
	protected float spinPassAnimationTime; //Field offset: 0x170
	[SerializeField]
	protected float spinResultAnimationTime; //Field offset: 0x174
	[SerializeField]
	protected AudioSource spinLoopSource; //Field offset: 0x178
	[SerializeField]
	protected AudioClip dropClip; //Field offset: 0x180
	[SerializeField]
	private TemplateEventExchangeWindow templateEventExchangeWindow; //Field offset: 0x188
	private ReusableRewardedVideo 一丛专不丐丘专上丄; //Field offset: 0x190
	private 丈丌三丏丂上丟东丒 丞丕一丞丕丝丐丕上; //Field offset: 0x198
	protected List<WheelProgressCellView> 丑专丛丙丈丅丞专丐; //Field offset: 0x1A0
	private int 丗丁丈三三下丂丘世; //Field offset: 0x1A8
	private IDisposable 丆丆丙丆东丏丑上丗; //Field offset: 0x1B0
	private Coroutine 丞丛丟万丆且丄丐丒; //Field offset: 0x1B8
	private 且与七丙万不丌与丝 丟丌三丞丞丙专丄且; //Field offset: 0x1C0

	internal static event Action<Int32> 丆丛丝专丐东且丘三
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal 丈丌三丏丂上丟东丒 世业丘丞专丞专丘丄
	{
		internal get { } //Length: 8
	}

	internal ReusableRewardedVideo 丙丆上丝东丙丕丆东
	{
		internal get { } //Length: 384
	}

	private static WheelRouletteProgressView() { }

	public WheelRouletteProgressView() { }

	protected virtual void OnDisable() { }

	public void U_SpinPaid() { }

	[IteratorStateMachine(typeof(丆丕丁丅丆东丆专丒))]
	private IEnumerator 一丒丐下与丁不丏丅(丟丄丅上业丟不不丄 东不且丕三丘丄一丛) { }

	protected void 丄丏丕丄一丁丆丐丏() { }

	internal static void 丅丂丁丁丁业三与业(int 丙丝不一且一七下丈, bool 丁一万丆丛七世七且) { }

	internal 丈丌三丏丂上丟东丒 丅丅丏丘与丅万万丑() { }

	[CompilerGenerated]
	private bool 丅丑不七丄且世且丗(ViewSettings 丛丟丆丅丆丞丟丗丁) { }

	internal static bool 三下丒上丝丟丙不不(int 丙丝不一且一七下丈) { }

	private void 下丂丕丁丁下不专丏(int 丗丟世下不不丂丄丁) { }

	protected virtual void 丐且世万丏世丘一丌() { }

	internal virtual void 丒丁万丄与丕一专丆() { }

	private void 丒丐丛不丂丌丕三上() { }

	[IteratorStateMachine(typeof(丆丁丏丐不与不专万))]
	protected override IEnumerator 专不世下丗丘丒丅丛(丟丄丅上业丟不不丄 东不且丕三丘丄一丛) { }

	[CompilerGenerated]
	private void 且上丐丁业世丆丆丗(InventoryItemView 丛丟丆丅丆丞丟丗丁) { }

	private void 丕且丕东一丈与东上(丟丄丅上业丟不不丄 东不且丕三丘丄一丛) { }

	internal virtual void 世丅专与且万丌丗七(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	private void 世与丞与丘丆与一且() { }

	[CompilerGenerated]
	internal static void 世丕丗上三丗与与丞(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 业丂丁丈与丁丁万业(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丛专丕三丞丒丁丘丁(InventoryItemView 丛丟丆丅丆丞丟丗丁) { }

	internal ReusableRewardedVideo 丛且七丄丛丞丝丌丐() { }

	private void 丛丛丆丕丏丆丝下丘() { }

	private void 丝丌丙丂丂丐丈丅下() { }

	private void 丝且不丄下专丅业上() { }

}
