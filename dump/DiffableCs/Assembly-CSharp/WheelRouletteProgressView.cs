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
	private sealed class 丂且丐世下丗丏一丏
	{
		public 七世丒丂不万上丅东 resultCell; //Field offset: 0x10

		public 丂且丐世下丗丏一丏() { }

		internal bool 丘丝丕丂丞丛丕业与(WheelProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 丄丄丛世丞业东丌专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 丂丒丞丙三世丑且业 spinResultData; //Field offset: 0x28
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
		public 丄丄丛世丞业东丌专(int <>1__state) { }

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
	private sealed class 不不丒丟丅七业丝不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 丂丒丞丙三世丑且业 spinResultData; //Field offset: 0x28
		private Enumerator<七世丒丂不万上丅东> <>7__wrap1; //Field offset: 0x40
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
		public 不不丒丟丅七业丝不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 下三丆丝上丝下下万() { }

		private void 丛丘万业业七丗丙世() { }

	}

	private static readonly HashSet<Int32> 丐丆专七丄丁丁丈丟; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 专且丞丂丗上丑丕一; //Field offset: 0x8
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
	private ReusableRewardedVideo 世上丆万丕丝且万丌; //Field offset: 0x190
	private 与丁丛丈不七一东世 不丐三万上与丛东丛; //Field offset: 0x198
	protected List<WheelProgressCellView> 且丁丕业丅丘丕丞丌; //Field offset: 0x1A0
	private int 丗丗世丅丂上丈丙丈; //Field offset: 0x1A8
	private IDisposable 丁丌业丌万丌丗丗丑; //Field offset: 0x1B0
	private Coroutine 丈丟丕丏业丟丙七丏; //Field offset: 0x1B8
	private 七上丅东丝且丁丂丛 丝世丙丈且丕丂下丕; //Field offset: 0x1C0

	internal static event Action<Int32> 专且丞丂丗上丑丕一
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal ReusableRewardedVideo 丑不上丅丑丆一不三
	{
		internal get { } //Length: 384
	}

	internal 与丁丛丈不七一东世 丙丐丞丂东业丁丈丂
	{
		internal get { } //Length: 8
	}

	private static WheelRouletteProgressView() { }

	public WheelRouletteProgressView() { }

	protected virtual void OnDisable() { }

	public void U_SpinPaid() { }

	internal 与丁丛丈不七一东世 丁丗丄丞丑丒万丛丌() { }

	private void 丂丝丌丅丁下丐丐丂() { }

	private void 七丆世丌万丝丝不丁(丂丒丞丙三世丑且业 丘丅丂丒不且丗七丘) { }

	[CompilerGenerated]
	internal static void 丄丐丑与业与丞专丁(Action<Int32> 丞丟丟上七丗不下丐) { }

	private void 丆丅七上世丒与与且() { }

	internal virtual void 三丄丕丟丕三业丞丝() { }

	private void 上丏丈一丈丝丒且东() { }

	[CompilerGenerated]
	private void 丌丈丅丐丗丁七万且(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	internal static void 丑丘丑丞丒东不丛丞(int 上三丗业丟上丆三丌, bool 丈丑丐三七丙丝上专) { }

	[CompilerGenerated]
	internal static void 丒丛三丑丟丁丅业不(Action<Int32> 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(不不丒丟丅七业丝不))]
	protected override IEnumerator 专丁丙丙丑丞专丙丅(丂丒丞丙三世丑且业 丘丅丂丒不且丗七丘) { }

	private void 丗丄专丌丑且上一不() { }

	[CompilerGenerated]
	private void 丕七且万丈丆丞丏丝(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	private void 世丄世丆丒专丝丛丅(int 且丌丑丟丟一世不丙) { }

	protected void 世丆丒七专万下丒丁() { }

	internal virtual void 丙一丈丞上万丑业丝(七一东丅丛丞东不丙 丈丟丌丞丕丛东丛丄) { }

	private void 丙三下丁丌丅丘丐丑() { }

	protected virtual void 业丁丞上丅丕专三丄() { }

	internal ReusableRewardedVideo 业世七下丄三丑专丒() { }

	internal static bool 业丛丒一丄丑丄丛丅(int 上三丗业丟上丆三丌) { }

	[CompilerGenerated]
	private bool 丝丈业丘丙丞东丞丆(ViewSettings 丈丞丗丞丞丂世丆丒) { }

	[IteratorStateMachine(typeof(丄丄丛世丞业东丌专))]
	private IEnumerator 丟且丅丙上世丂丏丈(丂丒丞丙三世丑且业 丘丅丂丒不且丗七丘) { }

}
