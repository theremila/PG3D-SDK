//Type is in global namespace

internal sealed class USPViewComponentOldPrice : SPViewComponentBase
{
	[SerializeField]
	private UILabel textLabel; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite countIcon; //Field offset: 0x60
	[SerializeField]
	private WidgetLayout layout; //Field offset: 0x68
	[SerializeField]
	private GameObject holder; //Field offset: 0x70
	[SerializeField]
	private bool hideIfCantPurchase; //Field offset: 0x78
	[SerializeField]
	private bool hideIfCanBeGifted; //Field offset: 0x79
	[Header("Store cell: bare price, strike line fits printed text")]
	[SerializeField]
	private bool priceOnly; //Field offset: 0x7A
	[SerializeField]
	private UIWidget strikeLine; //Field offset: 0x80
	[SerializeField]
	private int strikePadding; //Field offset: 0x88
	[SerializeField]
	private int iconGap; //Field offset: 0x8C

	public USPViewComponentOldPrice() { }

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

	private void 丟丅七与专丟丒丏东() { }

}
