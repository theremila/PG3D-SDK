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

		internal bool 丙丌丒不丒万丆世丆(BaseProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 丐专一且丑世专丆与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐专一且丑世专丆与(int <>1__state) { }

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
	private static Action<与万丒丆丟丏丂丘万> 与丞不丙丂不东七业; //Field offset: 0x0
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
	protected bool 业丝丝业万世专专丆; //Field offset: 0xF8
	protected BaseProgressCellView 丕丟三丒丙万业丄丕; //Field offset: 0x100
	protected 与万丒丆丟丏丂丘万 不丛丌丄丙且七丑丂; //Field offset: 0x108
	private List<TemplateEventProgressViewComonentBase> 丟丄上丕三一丝下丛; //Field offset: 0x110
	protected List<BaseProgressCellView> 丏且与与丘丌丐三上; //Field offset: 0x118
	private bool 丆丟丞丘丐丌丛丂七; //Field offset: 0x120
	private Coroutine 与丂丕丛业丗丘丌且; //Field offset: 0x128

	internal static event Action<与万丒丆丟丏丂丘万> 与丞不丙丂不东七业
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal BaseProgressCellView 丂下丐丏专丆丕丞上
	{
		internal get { } //Length: 8
	}

	internal IReadOnlyList<BaseProgressCellView> 下丞丟丁万丞东丏丞
	{
		internal get { } //Length: 8
	}

	protected bool 丌丞丌上与且不七丝
	{
		 get { } //Length: 185
	}

	internal 与万丒丆丟丏丂丘万 且丅丞丙丌丄丈丒丄
	{
		internal get { } //Length: 8
	}

	internal string 丘且专七丐丘丄丅丝
	{
		internal get { } //Length: 83
	}

	internal bool 丘丘丈丏下丈丟东不
	{
		internal get { } //Length: 8
	}

	internal List<TemplateEventProgressViewComonentBase> 业丒丝丙七不七丏丈
	{
		internal get { } //Length: 8
	}

	internal SimpleBunner 丝丏丌下上业丗丈丙
	{
		internal get { } //Length: 8
	}

	public BaseProgressView() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_GetTransitionAndMove() { }

	private void 丁万丁丁丈不丘七专(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆) { }

	[CompilerGenerated]
	internal static void 丁东丏丝丕一丆丐丟(Action<与万丒丆丟丏丂丘万> 丞丟丙丅下万丒丙七) { }

	internal BaseProgressCellView 丂丒丐丘专专丗丘丒() { }

	private void 七丄丟丌专丄一丁丒() { }

	protected override void 丆丁丙下万丛且丟一() { }

	private void 万丄业七丅下丕丆万(BaseProgressCellView 丝丅上且丂七丝丅上) { }

	private void 万上丗丘丏丑丐三丕(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	internal 与万丒丆丟丏丂丘万 万丟与丝世三丝丈丌() { }

	internal IReadOnlyList<BaseProgressCellView> 丈丈丂上丕丙丑上丆() { }

	protected override void 三丐不三七丟丕丟丌() { }

	protected override List<与丙丐丄丟万丏专东> 上万丌丘丛丟丏万丙() { }

	[IteratorStateMachine(typeof(丐专一且丑世专丆与))]
	private IEnumerator 上业丒一丞丕上丕丟() { }

	private void 下且丕丐不丞丐丗专(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	internal List<TemplateEventProgressViewComonentBase> 丏丅三丒东上世一丌() { }

	internal bool 丏丏万丒丟上世丙丙() { }

	protected override void 丐且世万丏世丘一丌() { }

	internal override void 丒丁万丄与丕一专丆() { }

	protected override void 专丞丁东与专不丄丏() { }

	private void 且丌丆不丑与丅丁丆() { }

	protected override void 且与丂世丟丝丅专丝() { }

	[CompilerGenerated]
	internal static void 丕丐丐丅不丂与丞丁(Action<与万丒丆丟丏丂丘万> 丞丟丙丅下万丒丙七) { }

	internal override void 世丅专与且万丌丗七(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	internal SimpleBunner 丙一上丗丘丏丏丞专() { }

	private void 业一丙丅丟丝东丑世(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	private void 丛专七丏下丝东丄丘(丅丛丘丂丅丂丙丕丄 三万下丈丂丝不丞丈 = null) { }

	private void 丛专七丏下丝东丄丘(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	private void 丝世丟七上东世且不(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	private void 丞丂上世东丌丟万与(BaseProgressCellView 丝丅上且丂七丝丅上) { }

	protected void 丞丂上世东丌丟万与() { }

	protected bool 丞万三与专下丛丌上() { }

	internal string 丞丐丅丝丗丒丙万丘() { }

}
