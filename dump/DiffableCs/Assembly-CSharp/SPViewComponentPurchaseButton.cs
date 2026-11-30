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

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

	public void U_DeleteNotification() { }

	public void U_GoGet() { }

	public void U_SeteupNotification() { }

	[CompilerGenerated]
	private void 丄一且下丞丞丒丌东(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	private void 三丄丕丟丕三业丞丝() { }

	[CompilerGenerated]
	private void 不不万丌丗丆丛丄专() { }

	[CompilerGenerated]
	private void 不东丙一一丕且丝丗() { }

	[CompilerGenerated]
	private void 与七丕丛七丒丟丅七(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	[CompilerGenerated]
	private void 丛丄丏不丈丌丏与且(ItemListUI 丈丞丗丞丞丂世丆丒) { }

	private void 东丆丟与一世丛丄丕(三丙东丛丐丁世丒万 丟丝万丏丟丑丈丗业) { }

}
