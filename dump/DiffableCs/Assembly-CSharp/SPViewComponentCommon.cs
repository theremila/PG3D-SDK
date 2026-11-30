//Type is in global namespace

internal class SPViewComponentCommon : SPViewComponentBase
{
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x58
	[SerializeField]
	private UILabel descriptionLabel; //Field offset: 0x60
	[SerializeField]
	private TimerUI timerUI; //Field offset: 0x68
	[SerializeField]
	private UILabel firstItemTitleLabel; //Field offset: 0x70
	[SerializeField]
	private UILabel rarityLabel; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite mainTexture; //Field offset: 0x80
	[SerializeField]
	private InventoryItemView mainItemCountView; //Field offset: 0x88
	[SerializeField]
	private TagSpecificObject tagSpecificObject; //Field offset: 0x90
	[SerializeField]
	private GameObject blockContainer; //Field offset: 0x98
	[SerializeField]
	private GameObject previewLobbyButton; //Field offset: 0xA0

	public SPViewComponentCommon() { }

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

}
