//Type is in global namespace

internal sealed class LootBoxClanCellComponent : SPViewComponentBase
{
	public sealed class DevisionViewData
	{
		[SerializeField]
		internal 与丟专丟丑丘丂上丆 division; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> gameObjects; //Field offset: 0x18

		public DevisionViewData() { }

	}

	[SerializeField]
	private InventoryItemView superLootBoxPintsView; //Field offset: 0x58
	[SerializeField]
	private InventoryItemView rankPointsView; //Field offset: 0x60
	[SerializeField]
	private GameObject enableIfNotSuperLootBox; //Field offset: 0x68
	[SerializeField]
	private GameObject enableIfSuperLootBox; //Field offset: 0x70
	[SerializeField]
	private GameObject enableIfBarFull; //Field offset: 0x78
	[SerializeField]
	private GameObject enableIfBarNotFull; //Field offset: 0x80
	[SerializeField]
	private UILabel _divisionLabel; //Field offset: 0x88
	[SerializeField]
	private UISprite _divisionSprite; //Field offset: 0x90
	[SerializeField]
	private GameObject lockedByDivision; //Field offset: 0x98
	[SerializeField]
	private UISprite _divisionLockedSprite; //Field offset: 0xA0
	[SerializeField]
	private UILabel _divisionLockedLabel; //Field offset: 0xA8
	[SerializeField]
	private UILabel _divisionLockedDescriptionLabel; //Field offset: 0xB0
	[SerializeField]
	private List<DevisionViewData> devisionViewDataList; //Field offset: 0xB8

	public LootBoxClanCellComponent() { }

	public void SetDivisionView(与丟专丟丑丘丂上丆 丗丏丏丛丈丞东丅万) { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

}
