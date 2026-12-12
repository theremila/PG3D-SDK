//Type is in global namespace

internal sealed class DoublePromotionView : MainStorePromotionView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<上丕丂业丈丐七丆上> <>9__8_0; //Field offset: 0x8
		public static Predicate<上丕丂业丈丐七丆上> <>9__8_1; //Field offset: 0x10
		public static Action<MainStorePromotionView> <>9__12_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丂丑世东丒丐丌业丙(上丕丂业丈丐七丆上 it) { }

		internal bool 丏下世丞东丝丙万三(上丕丂业丈丐七丆上 it) { }

		internal void 丑专丏丟丟与专丒丈(MainStorePromotionView view) { }

	}

	[SerializeField]
	private List<MainStorePromotionView> promoViews; //Field offset: 0xE8
	[SerializeField]
	private TimerUI _timerUI; //Field offset: 0xF0
	[SerializeField]
	private UILabel _diffSalesLabel; //Field offset: 0xF8
	[SerializeField]
	private GameObject _confirmWindow; //Field offset: 0x100
	[SerializeField]
	private MainStorePromotionView _firstMainStorePromotionView; //Field offset: 0x108
	[SerializeField]
	private List<StoreCharacterHelper> _characters; //Field offset: 0x110
	[SerializeField]
	private GameObject _3dCameraGO; //Field offset: 0x118
	[SerializeField]
	private List<GameObject> _shootButtons; //Field offset: 0x120

	public DoublePromotionView() { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	public void U_CheckConfirmByPurchaseFirstPromotion() { }

	public void U_HideConfirmWindow() { }

	internal virtual bool 丒丁万丄与丕一专丆() { }

	private void 丙业丝丗丝不一世丛(StoreCharacterHelper 与丘丌丁上七丘东一, 丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

}
