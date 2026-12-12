//Type is in global namespace

internal sealed class ClanBuildingView : PGBehaviour
{
	internal enum 东丘丁专丄上业丐上 : int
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
	internal 丗丝丁丙丈丗与三丒 丄丐且丏丂丙丒丐丙; //Field offset: 0xF8
	private 东丘丁专丄上业丐上 丌东丗丘丆东与一丂; //Field offset: 0x100
	private 东丘丁专丄上业丐上 七丄丐丏东丐且且丆; //Field offset: 0x104

	public ClanBuildingView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GetPartsButtonPressed() { }

	public void U_ShowBuildingInfoBunner() { }

	public void U_SpeedUpBuildButtonPressed() { }

	public void U_StartBuildButtonPressed() { }

	public void UpdateView() { }

	private 东丘丁专丄上业丐上 万七下上丐且不丆丕() { }

	private void 丈万丅下丙三丟丐与(int 丝丗一丞丛业丗丅丐) { }

	private void 与丆丕丘专下丄且丒(int 丝丗一丞丛业丗丅丐) { }

	private void 丑丂丅丐七下丈丕丁() { }

	private void 丒业丟七一与上下丁() { }

	[CompilerGenerated]
	private bool 且与上丆丑丝下一丘(丗丝丁丙丈丗与三丒 丂业上丁七丆丐七且) { }

	private void 丕丈与下丑丆丂三丐() { }

	internal void 世丅专与且万丌丗七(丗丝丁丙丈丗与三丒 丘丝丕丗且丘丞丝丈) { }

	private void 丘上丞不丅一专丑东() { }

	private void 业丄丆丐三丐与丞三() { }

	private void 丞丈一丌丑世丌东丐() { }

}
