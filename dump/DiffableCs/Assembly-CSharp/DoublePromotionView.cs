//Type is in global namespace

internal sealed class DoublePromotionView : MainStorePromotionView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丂七丙丟丛东丄丑丑> <>9__8_0; //Field offset: 0x8
		public static Predicate<丂七丙丟丛东丄丑丑> <>9__8_1; //Field offset: 0x10
		public static Action<MainStorePromotionView> <>9__12_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丈上业丟业丘丛丒丝(丂七丙丟丛东丄丑丑 it) { }

		internal bool 三丘丘丁丙世丟丕下(丂七丙丟丛东丄丑丑 it) { }

		internal void 东业丑丟丒丝且东丑(MainStorePromotionView view) { }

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

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

	public void U_CheckConfirmByPurchaseFirstPromotion() { }

	public void U_HideConfirmWindow() { }

	internal virtual bool 三丄丕丟丕三业丞丝() { }

	private void 丟与一上丁丟丅与七(StoreCharacterHelper 丄丑丄丛丞丒丈丆专, 丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

}
