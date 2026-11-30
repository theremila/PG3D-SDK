namespace Rilisoft;

public abstract class BaseScrollOfferPackDrawer : BaseOfferPackDrawer, 丌专上丂世与世上上
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OfferItem, Boolean> <>9__16_0; //Field offset: 0x8
		public static Func<OfferItem, Boolean> <>9__16_1; //Field offset: 0x10
		public static Func<OfferItem, Boolean> <>9__19_0; //Field offset: 0x18
		public static Func<OfferItem, Boolean> <>9__19_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 一下丛不万丞专下一(OfferItem t) { }

		internal bool 丂一且三丕丈丐东七(OfferItem i) { }

		internal bool 丈丝丈业东下丌东丒(OfferItem i) { }

		internal bool 不丏丟业三丈业丞丁(OfferItem i) { }

	}

	[CompilerGenerated]
	private sealed class 一一丙丟不丝业丁七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseScrollOfferPackDrawer <>4__this; //Field offset: 0x20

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
		public 一一丙丟不丝业丁七(int <>1__state) { }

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
	protected BaseOfferItemCellView _cellItemPrefab; //Field offset: 0x150
	[SerializeField]
	protected UICenterOnChild _centerOnChild; //Field offset: 0x158
	private bool 丝丅业丁丈上丄丏七; //Field offset: 0x160
	private float 七丛丐丈丗丐丏丁丗; //Field offset: 0x164
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x168
	[SerializeField]
	protected Transform _scrollCenterObject; //Field offset: 0x170
	[SerializeField]
	protected int _scrollVisibleItemsCount; //Field offset: 0x178
	private Color 且丅丑丙丒丗丒业不; //Field offset: 0x17C
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x190
	private bool 专上丞东丑世一东丑; //Field offset: 0x198

	protected BaseScrollOfferPackDrawer() { }

	protected virtual void Awake() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual bool Show(丘丗一三下丕丐业丑 丝世丅七丂丂一且七, BonusData 丂丘丙丏世丟丂丅丕) { }

	protected virtual void Update() { }

	private GameObject 丆丒丄丟丕丕丘东与() { }

	private void 万丌万丕丕丙丌丏且(BaseOfferItemCellView 丁万丙丕丘丛且丑丐) { }

	protected int 丈下丕七业丑下丛上(BaseOfferItemCellView 丁万丙丕丘丛且丑丐) { }

	private void 上丑下业上丞七丝丟() { }

	protected virtual void 下丅不丄不万丟丟不() { }

	private void 丌丁丐丗丄丁丌七丑(GameObject 上且不丌万丒丛一丆, int 三下丂丐丟丝丅一丙, int 丅丕万丈且丂下专世) { }

	protected override void 不万丕丙下丑与丆丐() { }

	private BaseOfferItemCellView 与丞丗丏丌丝与万丛() { }

	private void 丏下业丛万丒丞三业(BaseOfferItemCellView 丁万丙丕丘丛且丑丐) { }

	protected override int 丘丕下业丑丂专丞丁(OfferItem 丅且丗世丕丒丕业丆, OfferItem 一丆丐丗丈丗丂一与) { }

	protected abstract void 丙东丟丞下丛丘丈东(BaseOfferItemCellView 七丆业专丒丌丌丏丄, BaseOfferItemCellView 丄丗丈万丆丅丅丏不) { }

	private OfferItem 丛三丑一丛丑专丏丄() { }

	private BaseOfferItemCellView 东丄且丗丆丛上业专(OfferItem 丈丘丁丐一东且东丐) { }

	private static int 东丏下丌丙丅丒且不(OfferItem 丅且丗世丕丒丕业丆, OfferItem 一丆丐丗丈丗丂一与) { }

	[IteratorStateMachine(typeof(一一丙丟不丝业丁七))]
	private IEnumerator 丟上丅与丁丅丝丂丂() { }

}
