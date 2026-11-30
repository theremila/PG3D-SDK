//Type is in global namespace

internal class BaseProgressView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BaseProgressCellView, Boolean> <>9__60_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丘下且丒丅三丆丐丟(BaseProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 丅丁丙丏丌丌上三丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseProgressView <>4__this; //Field offset: 0x20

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
		public 丅丁丙丏丌丌上三丘(int <>1__state) { }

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
	private static Action<七一东丅丛丞东不丙> 上世且丘丗丈丈丟丆; //Field offset: 0x0
	[SerializeField]
	protected bool randomizeCells; //Field offset: 0x50
	[SerializeField]
	protected MiniPoolMonoBehaviour cellsPool; //Field offset: 0x58
	[SerializeField]
	protected Transform cellsHolder; //Field offset: 0x60
	[SerializeField]
	protected WidgetLayout cellsLayout; //Field offset: 0x68
	[SerializeField]
	protected UIGrid cellsGrid; //Field offset: 0x70
	[SerializeField]
	protected ProgressAllCollectedBanner progressAllCollectedBanner; //Field offset: 0x78
	[SerializeField]
	protected ProgressLastCollectedBanner progressLastCollectedBanner; //Field offset: 0x80
	[SerializeField]
	protected ProgressCompletedBanner progressCompletedBanner; //Field offset: 0x88
	[SerializeField]
	protected ItemListFromInventoryUI progressCurrencyListUI; //Field offset: 0x90
	[SerializeField]
	protected List<GameObject> enableIfAllCollected; //Field offset: 0x98
	[SerializeField]
	protected List<GameObject> disableIfAllCollected; //Field offset: 0xA0
	[SerializeField]
	protected List<GameObject> enableIfCompleted; //Field offset: 0xA8
	[SerializeField]
	protected List<GameObject> disableIfCompleted; //Field offset: 0xB0
	[SerializeField]
	protected List<GameObject> enableIfAllOpened; //Field offset: 0xB8
	[SerializeField]
	protected List<GameObject> disableIfAllOpened; //Field offset: 0xC0
	[FormerlySerializedAs("enableIfAnyCellAvailable")]
	[SerializeField]
	protected List<GameObject> enableIfAnyCellAvailableReward; //Field offset: 0xC8
	[SerializeField]
	protected List<GameObject> enableIfProgressLocked; //Field offset: 0xD0
	[SerializeField]
	protected List<GameObject> disableIfProgressLocked; //Field offset: 0xD8
	[SerializeField]
	private SimpleBunner buyOffersView; //Field offset: 0xE0
	[SerializeField]
	private SimpleBunner buyPremiumView; //Field offset: 0xE8
	[SerializeField]
	private SimpleBunner getBanner; //Field offset: 0xF0
	protected bool 丟专万丌丕丌丅万丂; //Field offset: 0xF8
	protected BaseProgressCellView 丞上丗丞七丞不丆丄; //Field offset: 0x100
	protected 七一东丅丛丞东不丙 丙丟丒三丈丁一丘丆; //Field offset: 0x108
	private List<TemplateEventProgressViewComonentBase> 丕丝专万丑丛下丕且; //Field offset: 0x110
	protected List<BaseProgressCellView> 丝丅丒业丅下东万丘; //Field offset: 0x118
	private bool 丞上丏上丄丐丅专丅; //Field offset: 0x120
	private Coroutine 三丞不丛丗世丈丛丛; //Field offset: 0x128

	internal static event Action<七一东丅丛丞东不丙> 上世且丘丗丈丈丟丆
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal SimpleBunner 下下丌一东不且丂丅
	{
		internal get { } //Length: 8
	}

	internal BaseProgressCellView 不丄不丝下丄上业且
	{
		internal get { } //Length: 8
	}

	internal string 丐丑丞上不丐丗业丁
	{
		internal get { } //Length: 83
	}

	internal List<TemplateEventProgressViewComonentBase> 专丒丒丘不与丟丑上
	{
		internal get { } //Length: 8
	}

	internal bool 且丑七丘七与一丌三
	{
		internal get { } //Length: 8
	}

	internal IReadOnlyList<BaseProgressCellView> 世丆丐丒丑丞丞丆丑
	{
		internal get { } //Length: 8
	}

	internal 七一东丅丛丞东不丙 世丙丂业丁丈丘丘丅
	{
		internal get { } //Length: 8
	}

	protected bool 业丝与丈且丂丑一丒
	{
		 get { } //Length: 185
	}

	public BaseProgressView() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_GetTransitionAndMove() { }

	private void 一丄丒世与一一七不() { }

	private void 丁上丟丅世七丗世丞(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	private void 丁上丟丅世七丗世丞(专三业七丟下丟丗丐 三丘世丂七丞业丐丆 = null) { }

	internal IReadOnlyList<BaseProgressCellView> 丄丂且丌且与丆丗丅() { }

	private void 丅一丌丈丅丗一业丏(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三) { }

	internal SimpleBunner 丅丌丛业丛专东丏丄() { }

	internal List<TemplateEventProgressViewComonentBase> 丆世不不丛丙丏且专() { }

	[CompilerGenerated]
	internal static void 丈丗丕丘东一丞丒丕(Action<七一东丅丛丞东不丙> 丞丟丟上七丗不下丐) { }

	protected override void 丈丛丗业丗丗丁丙丑() { }

	internal override void 三丄丕丟丕三业丞丝() { }

	protected bool 丌丄丒丒东丏业专丆() { }

	internal BaseProgressCellView 丏丂丗丛丑丁下上与() { }

	[CompilerGenerated]
	internal static void 丏且丝丗三与丗丑丞(Action<七一东丅丛丞东不丙> 丞丟丟上七丗不下丐) { }

	private void 丐丞上不丅丁专丐丅(七一东丅丛丞东不丙 丈丟丌丞丕丛东丛丄) { }

	protected override List<七世丒丂不万上丅东> 丑丂丛东世丙丅丛丝() { }

	private void 丑丈丆丂且丞丂丗丂(七一东丅丛丞东不丙 丈丟丌丞丕丛东丛丄) { }

	private void 丑专丞丞丞丙丂丂世(七一东丅丛丞东不丙 丈丟丌丞丕丛东丛丄) { }

	private void 丒丌丞丙丌丟且不丄(BaseProgressCellView 丁万丙丕丘丛且丑丐) { }

	protected void 丒丌丞丙丌丟且不丄() { }

	protected override void 专丛与丝七东丛不一() { }

	private void 丗专丐不丗七下丕丑(BaseProgressCellView 丁万丙丕丘丛且丑丐) { }

	private void 丗丘三丂丑且万一与(七一东丅丛丞东不丙 丈丟丌丞丕丛东丛丄) { }

	private void 丕下一丁丑一丌丙丅() { }

	internal override void 丙一丈丞上万丑业丝(七一东丅丛丞东不丙 丈丟丌丞丕丛东丛丄) { }

	internal 七一东丅丛丞东不丙 丙丟世专专丌不丁业() { }

	protected override void 业丁丞上丅丕专三丄() { }

	protected override void 业丕丗世与世专与丞() { }

	protected override void 丝一与丒丐万不丆业() { }

	internal bool 丝一丛万丄丂丁丁丆() { }

	internal string 丝丌丞与丞丑丗丏一() { }

	[IteratorStateMachine(typeof(丅丁丙丏丌丌上三丘))]
	private IEnumerator 丞丞丁丄业丈丘丂不() { }

}
