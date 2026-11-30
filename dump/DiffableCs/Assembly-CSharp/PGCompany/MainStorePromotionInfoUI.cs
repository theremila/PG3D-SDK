namespace PGCompany;

internal class MainStorePromotionInfoUI : StorePromotionInfoUIAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丂七丙丟丛东丄丑丑> <>9__23_0; //Field offset: 0x8
		public static Predicate<丂七丙丟丛东丄丑丑> <>9__23_1; //Field offset: 0x10
		public static Predicate<丂七丙丟丛东丄丑丑> <>9__23_2; //Field offset: 0x18
		public static Predicate<丂七丙丟丛东丄丑丑> <>9__23_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 丄东且世与丙万丏丅(丂七丙丟丛东丄丑丑 x) { }

		internal bool 上丝丂丝不丄丛万丈(丂七丙丟丛东丄丑丑 x) { }

		internal bool 世丌丞丗丁且丐丐丏(丂七丙丟丛东丄丑丑 x) { }

		internal bool 丟丗不丈丑丑上业丄(丂七丙丟丛东丄丑丑 x) { }

	}

	internal enum 丅丙不一与丐丗丈丕 : int
	{
		None = 0,
		Lobby = 1,
		Weapon = 2,
		Gadget = 3,
		Currency = 4,
	}

	internal enum 世丑业七丌万与丈丙 : int
	{
		None = 0,
		Adaptive = 1,
		DailyTier = 2,
		Bonuses = 3,
		OffersLobby = 4,
	}

	[SerializeField]
	private bool collectViewComponentsAutomatic; //Field offset: 0x88
	private List<SPViewComponentBase> 不丄丞丁一丆丂不丌; //Field offset: 0x90
	public GuiApplyersGroup guiApplyersGroup; //Field offset: 0x98
	[SerializeField]
	private MainStorePromotionView promotionView; //Field offset: 0xA0
	[SerializeField]
	private List<UIBasicSprite> pixelManTextures; //Field offset: 0xA8
	[SerializeField]
	private GameObject contentNoneView; //Field offset: 0xB0
	[SerializeField]
	private GameObject contentLobbyView; //Field offset: 0xB8
	[SerializeField]
	private GameObject contentWeaponView; //Field offset: 0xC0
	[SerializeField]
	private GameObject contentGadgetView; //Field offset: 0xC8
	[SerializeField]
	private GameObject contentCurrencyView; //Field offset: 0xD0
	[SerializeField]
	private GameObject sectionDefaultView; //Field offset: 0xD8
	[SerializeField]
	private GameObject sectionAdaptiveView; //Field offset: 0xE0
	[SerializeField]
	private GameObject sectionDailyTierView; //Field offset: 0xE8
	[SerializeField]
	private GameObject sectionBonusesView; //Field offset: 0xF0
	[SerializeField]
	private GameObject sectionOffersLobbyView; //Field offset: 0xF8
	private IDisposable 丗丟丐七下不丆丅丕; //Field offset: 0x100

	public MainStorePromotionInfoUI() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_Show_PreviewLobbyPack() { }

	private 丅丙不一与丐丗丈丕 七丅下业丕三丂丂丞() { }

	private void 丆不丆丆丄与万世丕() { }

	protected virtual void 三丄丕丟丕三业丞丝() { }

	private 世丑业七丌万与丈丙 与丗万丈七丘丗且丞() { }

	private void 丒丂丕丂丛丁丝丙丒() { }

	internal virtual void 丙一丈丞上万丑业丝(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈, object 丗不专下丒丗丞丝丄 = null, 与丑不丙丞丅丒丒丐 三三三丛丒丂丙丟丒 = 0) { }

	private void 东丁丌丈丗万丄丂东() { }

}
