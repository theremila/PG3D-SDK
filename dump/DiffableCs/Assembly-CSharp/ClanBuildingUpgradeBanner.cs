//Type is in global namespace

internal sealed class ClanBuildingUpgradeBanner : SimpleBunner
{
	internal enum 东丘丁专丄上业丐上 : int
	{
		None = 0,
		Normal = 1,
		NeedUpgrade = 2,
		MaxLevel = 3,
		WaitResponse = 4,
	}

	internal static readonly List<丌丗丈下丟丈丙世丙> 且丄专上丘丕一丙丐; //Field offset: 0x0
	[SerializeField]
	private GameObject state_Normal; //Field offset: 0x60
	[SerializeField]
	private GameObject state_NeedUpgrade; //Field offset: 0x68
	[SerializeField]
	private GameObject state_MaxLevel; //Field offset: 0x70
	[SerializeField]
	private GameObject state_WaitResponse; //Field offset: 0x78
	[SerializeField]
	private ClanBuildingProgress buildingProgress; //Field offset: 0x80
	[SerializeField]
	private UILabel mainTextLabel; //Field offset: 0x88
	[SerializeField]
	private UIBasicSprite bigTexture; //Field offset: 0x90
	[SerializeField]
	private InventoryItemView investPriceView; //Field offset: 0x98
	private List<上丕丂业丈丐七丆上> 丁丂丑东三万业丞业; //Field offset: 0xA0
	private 东丘丁专丄上业丐上 丌东丗丘丆东与一丂; //Field offset: 0xA8
	private 东丘丁专丄上业丐上 七丄丐丏东丐且且丆; //Field offset: 0xAC
	internal 丗丝丁丙丈丗与三丒 丄丐且丏丂丙丒丐丙; //Field offset: 0xB0
	private int 丅三丌下丈丕丆丁丒; //Field offset: 0xB8

	private static ClanBuildingUpgradeBanner() { }

	public ClanBuildingUpgradeBanner() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_GoToBank() { }

	public void U_UpgradeButton() { }

	private void 丆丂丂丞丈万丗且丗() { }

	private 东丘丁专丄上业丐上 万七下上丐且不丆丕() { }

	private void 丑丂丅丐七下丈丕丁() { }

	private void 丑七丞丆三丙丕丁万() { }

	private void 丒丁万丄与丕一专丆() { }

	private void 丒与一丒与丆丛专丌(string 丕丑丂丛业丅东丐丙, bool 丙一丕丏丏丆专丌上) { }

	private void 专丏三丈下丁一七丛() { }

	private void 丕丈与下丑丆丂三丐() { }

	internal void 世丅专与且万丌丗七(丗丝丁丙丈丗与三丒 丑丞丟丕且业与丄丁) { }

	private void 世下丏丈丁丏丆一三() { }

	private void 丛丂丁专上丏丒不七(int 丝丗一丞丛业丗丅丐) { }

}
