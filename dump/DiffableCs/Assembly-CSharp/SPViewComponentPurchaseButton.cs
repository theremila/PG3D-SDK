//Type is in global namespace

internal sealed class SPViewComponentPurchaseButton : SPViewComponentBase
{
	[SerializeField]
	private GameObject enableIfPurchased; //Field offset: 0x58
	[SerializeField]
	private GameObject enableIfFree; //Field offset: 0x60
	[SerializeField]
	private GameObject enableIfWatch; //Field offset: 0x68
	[SerializeField]
	private GameObject enableIfView; //Field offset: 0x70
	[SerializeField]
	private GameObject enableIfInvalidServerTime; //Field offset: 0x78
	[SerializeField]
	private GameObject enableIfRealPrice; //Field offset: 0x80
	[SerializeField]
	private GameObject enableIfItemPrice; //Field offset: 0x88
	[SerializeField]
	private GameObject timerContainer; //Field offset: 0x90
	[SerializeField]
	private TimerUI timer; //Field offset: 0x98
	[SerializeField]
	private GameObject noServerTime; //Field offset: 0xA0
	[SerializeField]
	private GameObject giftButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject giftAndBuyButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject lockedByAttribute; //Field offset: 0xB8
	[SerializeField]
	private GameObject locked; //Field offset: 0xC0
	[SerializeField]
	private GameObject notifHolder; //Field offset: 0xC8
	[SerializeField]
	private TimerUI notifTimer; //Field offset: 0xD0
	[SerializeField]
	private GameObject notifSubButton; //Field offset: 0xD8
	[SerializeField]
	private GameObject notifUnsubButton; //Field offset: 0xE0
	public List<UILabel> purchaseButtonLabels; //Field offset: 0xE8
	public List<InventoryItemView> priceView; //Field offset: 0xF0
	public List<InventoryItemView> priceViewAlwaysShow; //Field offset: 0xF8
	public List<ItemListUI> priceListViews; //Field offset: 0x100
	[SerializeField]
	private WidgetLayoutConstrainedFixed layoutConstrainedFixed; //Field offset: 0x108

	public SPViewComponentPurchaseButton() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	public void U_DeleteNotification() { }

	public void U_GoGet() { }

	public void U_SeteupNotification() { }

	[CompilerGenerated]
	private void 一丟丁丙东丒不丏下(ItemListUI 丛丟丆丅丆丞丟丗丁) { }

	[CompilerGenerated]
	private void 丂七丆业丂丂一万丅() { }

	private void 七丘丛丌丗世一丘丁(丛世与丌专丌三且丘 三丄丛丛丌丂三丂丏) { }

	[CompilerGenerated]
	private void 丄丞丞与丒七丕丄下() { }

	[CompilerGenerated]
	private void 丈下丆专不业丕丘丟(InventoryItemView 丛丟丆丅丆丞丟丗丁) { }

	[CompilerGenerated]
	private void 不七上丟七业与丈与(InventoryItemView 丛丟丆丅丆丞丟丗丁) { }

	private void 丒丁万丄与丕一专丆() { }

}
