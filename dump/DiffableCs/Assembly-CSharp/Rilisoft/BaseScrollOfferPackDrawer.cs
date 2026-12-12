namespace Rilisoft;

public abstract class BaseScrollOfferPackDrawer : BaseOfferPackDrawer, 丂丑且丅业丁不丅丁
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

		internal bool 万丂丂丞丁丘不下丘(OfferItem i) { }

		internal bool 与不丌专丂业丐业三(OfferItem i) { }

		internal bool 丐丘七东丏且世丈丂(OfferItem t) { }

		internal bool 丙丛丐专丂丕七一丒(OfferItem i) { }

	}

	[CompilerGenerated]
	private sealed class 且丘丁丐万丙万丞丕 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丘丁丐万丙万丞丕(int <>1__state) { }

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
	private bool 不丁丛丙与丈丈丝丁; //Field offset: 0x160
	private float 丂三丄丟东七丞丛丂; //Field offset: 0x164
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x168
	[SerializeField]
	protected Transform _scrollCenterObject; //Field offset: 0x170
	[SerializeField]
	protected int _scrollVisibleItemsCount; //Field offset: 0x178
	private Color 不丛与丈丛丌丄一丘; //Field offset: 0x17C
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x190
	private bool 丙丏一东专丞与上丞; //Field offset: 0x198

	protected BaseScrollOfferPackDrawer() { }

	protected virtual void Awake() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual bool Show(丈丌不丟丟万丌上世 丌丈上丈不丛丁丕一, BonusData 丄丝丁业且丙丛丈丐) { }

	protected virtual void Update() { }

	private BaseOfferItemCellView 一业万丟丏下且万丆(OfferItem 丁丒丛专丒丂专下丏) { }

	protected override void 丂丆丙不且丆万丅丌() { }

	protected virtual void 七丌一且且业丄丕专() { }

	private GameObject 七专上丞不与丐一三() { }

	protected override int 丅丈丈专不丑丑三丗(OfferItem 一一业丏万三丟丆不, OfferItem 丙丒丂丆丛专丟丟专) { }

	[IteratorStateMachine(typeof(且丘丁丐万丙万丞丕))]
	private IEnumerator 万丁丘丟万丅专丛一() { }

	private void 下丒东丐丁丂七丌丈() { }

	private void 下业丈万丕丐丈上丕(BaseOfferItemCellView 丝丅上且丂七丝丅上) { }

	protected int 丌丐七三丈世丂东丅(BaseOfferItemCellView 丝丅上且丂七丝丅上) { }

	protected abstract void 丌丘丘丁丂丛且专与(BaseOfferItemCellView 且丆丑不丄且丂东与, BaseOfferItemCellView 丌丆丆丘丞丁一丘且) { }

	private void 丏丑丝丐丂专丒丙丏(BaseOfferItemCellView 丝丅上且丂七丝丅上) { }

	private OfferItem 丐与丏一万丂一丝上() { }

	private static int 专丟丞丒与万丕丕三(OfferItem 一一业丏万三丟丆不, OfferItem 丙丒丂丆丛专丟丟专) { }

	private void 丛丈丌丛丝丘东专丘(GameObject 丂丄丝丂业一丝丆丟, int 丌丂丟丁不丕万丆丙, int 与丞丙丟丁丄且丄丕) { }

	private BaseOfferItemCellView 东丄丒世丒丌业丄丈() { }

}
