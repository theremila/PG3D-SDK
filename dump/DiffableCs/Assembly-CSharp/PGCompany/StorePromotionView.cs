namespace PGCompany;

internal class StorePromotionView : PromotionViewAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丟丕丆丑丞丏世丂万> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 下丅丛上丒丒丙丑丏(丟丕丆丑丞丏世丂万 p) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丟上东丈东且丒
	{
		public 丅丛丘丂丅丂丙丕丄 obtainSpec; //Field offset: 0x10

		public 丌丐丟上东丈东且丒() { }

		internal bool 东丘丄丝丟与丈下业(上丕丂业丈丐七丆上 it) { }

	}

	[CompilerGenerated]
	private sealed class 丗丁丒丆丆下丑丌丅
	{
		public 上丕丂业丈丐七丆上 spendItem; //Field offset: 0x10

		public 丗丁丒丆丆下丑丌丅() { }

		internal bool 东业丛丌与丌丘丙丅(上丕丂业丈丐七丆上 it) { }

	}

	private static Dictionary<OfferItemType, String> 专不世丞七丞丐丟东; //Field offset: 0x0
	[CompilerGenerated]
	private Action<丁万丟丒丒丕一丂丝, Object> 下丟且丑丕丈丘且专; //Field offset: 0x60
	[SerializeField]
	protected UILabel _titleLabel; //Field offset: 0x68
	[SerializeField]
	protected UILabel _descriptionLabel; //Field offset: 0x70
	[SerializeField]
	private UIBasicSprite _mainTexture; //Field offset: 0x78
	[SerializeField]
	protected UILabel _countLabel; //Field offset: 0x80
	[SerializeField]
	protected InventoryItemView _priceUI; //Field offset: 0x88
	[SerializeField]
	protected InventoryItemView _itemView; //Field offset: 0x90
	[SerializeField]
	protected GameObject _infoButtonContainer; //Field offset: 0x98
	[SerializeField]
	protected GameObject _saleContainer; //Field offset: 0xA0
	[SerializeField]
	protected GameObject _enableIfCanBuy; //Field offset: 0xA8
	[SerializeField]
	protected UILabel _saleLabel; //Field offset: 0xB0
	[Header("Details")]
	[SerializeField]
	protected GameObject _detailsContainer; //Field offset: 0xB8
	[SerializeField]
	protected UILabel _detailsCountLabel; //Field offset: 0xC0
	[SerializeField]
	protected UILabel _detailsDescriptionLabel; //Field offset: 0xC8
	[SerializeField]
	protected UISprite _detailsSprite; //Field offset: 0xD0
	[SerializeField]
	protected GameObject _enoughToCraft; //Field offset: 0xD8
	[SerializeField]
	internal GameObject clanRankValue; //Field offset: 0xE0
	[SerializeField]
	internal UILabel clanRankExpLabel; //Field offset: 0xE8
	[SerializeField]
	private UILabel _timeLabel; //Field offset: 0xF0
	[SerializeField]
	private UILabel _coefLable; //Field offset: 0xF8
	[SerializeField]
	private TimerUI _timerUi; //Field offset: 0x100
	[SerializeField]
	private List<SPViewComponentBase> viewComponents; //Field offset: 0x108

	internal event Action<丁万丟丒丒丕一丂丝, Object> 下丟且丑丕丈丘且专
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	private static StorePromotionView() { }

	public StorePromotionView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	public virtual void TryPurchase() { }

	public void U_ClickOnInfo() { }

	public void U_ClickOnMultiInfo() { }

	public override void U_Purchase() { }

	private void 一东丛不业丅丐丗丄() { }

	private void 七三丂丛一万丕丁丆(丅丛丘丂丅丂丙丕丄 三万下丈丂丝不丞丈) { }

	internal virtual void 丄专三上世丗丐丞丟() { }

	private void 丄丞丗丟下专丘七丗(丟七世丄一世一丘上 万丙且丕丑丛丕下下) { }

	[CompilerGenerated]
	internal void 丆万丅世丒专丄万丂(Action<丁万丟丒丒丕一丂丝, Object> 丞丟丙丅下万丒丙七) { }

	internal virtual void 下丘丑三且丐丅丒丙() { }

	private void 与且世丝三业丘三丕() { }

	[CompilerGenerated]
	internal void 丑上世丞三丌与丆不(Action<丁万丟丒丒丕一丂丝, Object> 丞丟丙丅下万丒丙七) { }

	internal virtual bool 丒丁万丄与丕一专丆() { }

	internal virtual void 丕丈丛世世东丏丑七() { }

	private void 丕业丌且丛且丆与丟(上丕丂业丈丐七丆上 下丞一丒丒丗上下与) { }

	private void 丛不业丑丒丛丈丛丟() { }

}
