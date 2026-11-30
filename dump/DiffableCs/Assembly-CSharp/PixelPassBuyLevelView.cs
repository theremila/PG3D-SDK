//Type is in global namespace

internal sealed class PixelPassBuyLevelView : PGBehaviour
{
	[SerializeField]
	private InventoryItemView price; //Field offset: 0x50
	[SerializeField]
	private UILabel priceLabel; //Field offset: 0x58
	[SerializeField]
	private Color canBuyColor; //Field offset: 0x60
	[SerializeField]
	private Color cantBuyColor; //Field offset: 0x70
	[SerializeField]
	private UILabel levelCountLabel; //Field offset: 0x80
	[SerializeField]
	private AudioClip buySound; //Field offset: 0x88
	private 丒丏专下一丅丆上丐 丗丄丅丛与下丑丛丆; //Field offset: 0x90
	private int 与丒世丛与丕七丙丟; //Field offset: 0x98

	internal 丒丏专下一丅丆上丐 丝业一丁丗丆丘丌下
	{
		internal get { } //Length: 8
	}

	public PixelPassBuyLevelView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_BuyLevelPressed() { }

	public void U_CancelBuyLevelPressed() { }

	private void 丒丛东丒丏世且业丆() { }

	internal 丒丏专下一丅丆上丐 丕丒专丄且七丁丞丛() { }

	internal void 丙一丈丞上万丑业丝(丒丏专下一丅丆上丐 丞东万业且业丙丂丒, int 丄丙下丒丗丑丆七丗) { }

}
