//Type is in global namespace

internal sealed class ClanBuildingProgress : PGBehaviour
{
	internal enum 东丘丁专丄上业丐上 : int
	{
		None = 0,
		Normal = 1,
		NeedUpgrade = 2,
		MaxLevel = 3,
	}

	[SerializeField]
	private GameObject state_Normal; //Field offset: 0x50
	[SerializeField]
	private GameObject state_NeedUpgrade; //Field offset: 0x58
	[SerializeField]
	private GameObject state_MaxLevel; //Field offset: 0x60
	[SerializeField]
	private ClanBuildingPointsView pointsView; //Field offset: 0x68
	[SerializeField]
	private ClanBuildingUpgradeBanner upgradeBanner; //Field offset: 0x70
	[SerializeField]
	private UILabel needLevelLabel; //Field offset: 0x78
	[SerializeField]
	private GameObject fortIcon; //Field offset: 0x80
	[SerializeField]
	private GameObject tankIcon; //Field offset: 0x88
	[SerializeField]
	private GameObject devUI; //Field offset: 0x90
	private 东丘丁专丄上业丐上 丌东丗丘丆东与一丂; //Field offset: 0x98
	private 东丘丁专丄上业丐上 七丄丐丏东丐且且丆; //Field offset: 0x9C
	internal 丗丝丁丙丈丗与三丒 丄丐且丏丂丙丒丐丙; //Field offset: 0xA0

	public ClanBuildingProgress() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_DEV_LevelDown() { }

	public void U_DEV_LevelUp() { }

	public void U_ShowInfo() { }

	private 东丘丁专丄上业丐上 万七下上丐且不丆丕() { }

	private void 与丆丕丘专下丄且丒(int 丝丗一丞丛业丗丅丐) { }

	private void 丑丂丅丐七下丈丕丁() { }

	private void 丒丁万丄与丕一专丆() { }

	private void 专丏三丈下丁一七丛() { }

	private void 丕丈与下丑丆丂三丐() { }

	internal void 世丅专与且万丌丗七(丗丝丁丙丈丗与三丒 丑丞丟丕且业与丄丁) { }

	private void 世下丏丈丁丏丆一三() { }

}
