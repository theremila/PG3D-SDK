namespace PGCompany;

internal class MainStorePromotionInfoUI : StorePromotionInfoUIAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<上丕丂业丈丐七丆上> <>9__23_0; //Field offset: 0x8
		public static Predicate<上丕丂业丈丐七丆上> <>9__23_1; //Field offset: 0x10
		public static Predicate<上丕丂业丈丐七丆上> <>9__23_2; //Field offset: 0x18
		public static Predicate<上丕丂业丈丐七丆上> <>9__23_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 丁丄专丟与丌丆东丐(上丕丂业丈丐七丆上 x) { }

		internal bool 丁丙丑且三丗丄丏上(上丕丂业丈丐七丆上 x) { }

		internal bool 丂丑丆且丑七丒丌丘(上丕丂业丈丐七丆上 x) { }

		internal bool 丏东丗丞丑且三丏丅(上丕丂业丈丐七丆上 x) { }

	}

	internal enum 丁与丈专丁七且七七 : int
	{
		None = 0,
		Adaptive = 1,
		DailyTier = 2,
		Bonuses = 3,
		OffersLobby = 4,
	}

	internal enum 业业三且不且丞丌丟 : int
	{
		None = 0,
		Lobby = 1,
		Weapon = 2,
		Gadget = 3,
		Currency = 4,
	}

	[SerializeField]
	private bool collectViewComponentsAutomatic; //Field offset: 0x88
	private List<SPViewComponentBase> 丐丅丗丌丂丏东上专; //Field offset: 0x90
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
	private IDisposable 下丞专一业丙世丝丂; //Field offset: 0x100

	public MainStorePromotionInfoUI() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_Show_PreviewLobbyPack() { }

	private 业业三且不且丞丌丟 七丂丌七丁东丌丗三() { }

	private void 丌丛一丅丁一丛丅丐() { }

	private 丁与丈专丁七且七七 不丆专丟丒三丈丈丝() { }

	protected virtual void 丒丁万丄与丕一专丆() { }

	private void 丒世丝丞丙业世丕世() { }

	internal virtual void 世丅专与且万丌丗七(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不, object 上丗丝万七丅丏万且 = null, 丐丒上丅丆丌丛丟丒 下丁专七丏东不世世 = 0) { }

	private void 丘丟三三丁丁丅丂丛() { }

}
