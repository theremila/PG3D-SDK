//Type is in global namespace

internal sealed class USPViewComponentPrice : SPViewComponentBase
{
	[SerializeField]
	private UILabel textLabel; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite countIcon; //Field offset: 0x60
	[SerializeField]
	private WidgetLayout layout; //Field offset: 0x68
	[SerializeField]
	private ItemListUI priceList; //Field offset: 0x70
	[SerializeField]
	private GameObject holder; //Field offset: 0x78
	[SerializeField]
	private bool hideIfCantPurchase; //Field offset: 0x80
	[SerializeField]
	private bool hideIfFree; //Field offset: 0x81

	public USPViewComponentPrice() { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

}
