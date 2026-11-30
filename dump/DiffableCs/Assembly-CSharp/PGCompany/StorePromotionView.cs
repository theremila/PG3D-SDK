namespace PGCompany;

internal class StorePromotionView : PromotionViewAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丝万专丙丈上丏丞上> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丆丄不一上专丗丙专(丝万专丙丈上丏丞上 p) { }

	}

	[CompilerGenerated]
	private sealed class 丂且丐世下丗丏一丏
	{
		public 专三业七丟下丟丗丐 obtainSpec; //Field offset: 0x10

		public 丂且丐世下丗丏一丏() { }

		internal bool 丛上丛世丌丝丑丞丝(丂七丙丟丛东丄丑丑 it) { }

	}

	[CompilerGenerated]
	private sealed class 七三丄丕丅世丏丞丏
	{
		public 丂七丙丟丛东丄丑丑 spendItem; //Field offset: 0x10

		public 七三丄丕丅世丏丞丏() { }

		internal bool 丐世丝万丛下丏东丒(丂七丙丟丛东丄丑丑 it) { }

	}

	private static Dictionary<OfferItemType, String> 丈丒不丞丑丅东专七; //Field offset: 0x0
	[CompilerGenerated]
	private Action<丌与丁丆丞丂下一丙, Object> 与丗专丄不且丂不丂; //Field offset: 0x60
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

	internal event Action<丌与丁丆丞丂下一丙, Object> 与丗专丄不且丂不丂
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

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

	public virtual void TryPurchase() { }

	public void U_ClickOnInfo() { }

	public void U_ClickOnMultiInfo() { }

	public override void U_Purchase() { }

	private void 一丈万丆丟世丛万万() { }

	[CompilerGenerated]
	internal void 丁丐且丗丞七丄业丞(Action<丌与丁丆丞丂下一丙, Object> 丞丟丟上七丗不下丐) { }

	internal virtual void 丆丄丟世丑东丑且业() { }

	private void 万七丝东丅七专世丌(专三业七丟下丟丗丐 三丘世丂七丞业丐丆) { }

	internal virtual bool 三丄丕丟丕三业丞丝() { }

	[CompilerGenerated]
	internal void 丐丑三丒且丗丛专丑(Action<丌与丁丆丞丂下一丙, Object> 丞丟丟上七丗不下丐) { }

	private void 丑上下丑丅七丌专业(丆东丛万七一丗与七 世丅丐丆丘业丂丒丂) { }

	private void 丗专世丟万丞丅一丆(丂七丙丟丛东丄丑丑 专丈丆世丐丆三上与) { }

	internal virtual void 丗专丘丈丆且三世丘() { }

	private void 且与丙与业且专一丟() { }

	private void 东下丘丑丘丄丈丐丄() { }

	internal virtual void 丞丐丅丐丟丄丘丌三() { }

}
