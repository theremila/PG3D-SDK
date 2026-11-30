//Type is in global namespace

internal sealed class ClanBuildingView : PGBehaviour
{
	internal enum 丛一万丒丕丏丅丐且 : int
	{
		None = 0,
		NotBuilt = 1,
		Building = 2,
		Built = 3,
		NeedUpgrade = 4,
		BuildingLocked = 5,
	}

	[SerializeField]
	private InventoryItemView buildingItemView; //Field offset: 0x50
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x58
	[SerializeField]
	private ClanBuildingInfoBunner buildingInfoBunner; //Field offset: 0x60
	[SerializeField]
	private ClanBuildingCunstructionBunner cunstructionBunner; //Field offset: 0x68
	[SerializeField]
	private UILabel notBuilt_Label; //Field offset: 0x70
	[SerializeField]
	private UILabel building_Label; //Field offset: 0x78
	[SerializeField]
	private UISprite building_Bar; //Field offset: 0x80
	[SerializeField]
	private UILabel built_Label; //Field offset: 0x88
	[SerializeField]
	private UISprite built_Bar; //Field offset: 0x90
	[SerializeField]
	private UILabel needUpgrade_Label; //Field offset: 0x98
	[SerializeField]
	private UILabel buildingLocked_Label; //Field offset: 0xA0
	[SerializeField]
	private GameObject getPartsButton; //Field offset: 0xA8
	[SerializeField]
	private ClanBuildingEnterButton enterButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject startBuildButton; //Field offset: 0xB8
	[SerializeField]
	private GameObject speedUpBuildButton; //Field offset: 0xC0
	[SerializeField]
	private ClanBuildingGraphicView buildingGraphicView; //Field offset: 0xC8
	[SerializeField]
	private GameObject state_notBuilt; //Field offset: 0xD0
	[SerializeField]
	private GameObject state_building; //Field offset: 0xD8
	[SerializeField]
	private GameObject state_built; //Field offset: 0xE0
	[SerializeField]
	private GameObject state_needUpgrade; //Field offset: 0xE8
	[SerializeField]
	private GameObject state_buildingLocked; //Field offset: 0xF0
	internal 丂丑丒业七丆上不专 丆东且且丘丏世世专; //Field offset: 0xF8
	private 丛一万丒丕丏丅丐且 不三万不七丕丒丟丂; //Field offset: 0x100
	private 丛一万丒丕丏丅丐且 丌丄丛丘丛一下世三; //Field offset: 0x104

	public ClanBuildingView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GetPartsButtonPressed() { }

	public void U_ShowBuildingInfoBunner() { }

	public void U_SpeedUpBuildButtonPressed() { }

	public void U_StartBuildButtonPressed() { }

	public void UpdateView() { }

	private 丛一万丒丕丏丅丐且 一万丄丒丙丕丟丏丞() { }

	[CompilerGenerated]
	private bool 丂丈丑一丅丕丕丄一(丂丑丒业七丆上不专 丆丅专一丑世丕丞丟) { }

	private void 丅丌一丐七不下三丘(int 丟丛丙丏丅丗丗丘丝) { }

	private void 丅丕万与丘丛下下世() { }

	private void 丆丅一丙一丅下丟不() { }

	private void 上专丘丁上且丛不丄(int 丟丛丙丏丅丗丗丘丝) { }

	private void 下丕丒丞丒且丕与与() { }

	private void 专一丘丙丞丘丕丝丝() { }

	private void 且丂与丈七丆不上丁() { }

	internal void 丙一丈丞上万丑业丝(丂丑丒业七丆上不专 丞丘不上丅丏一下三) { }

	private void 丛世丗丅丘丑与丒与() { }

}
