//Type is in global namespace

internal sealed class ClanBuildingProgress : PGBehaviour
{
	internal enum 丛一万丒丕丏丅丐且 : int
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
	private 丛一万丒丕丏丅丐且 不三万不七丕丒丟丂; //Field offset: 0x98
	private 丛一万丒丕丏丅丐且 丌丄丛丘丛一下世三; //Field offset: 0x9C
	internal 丂丑丒业七丆上不专 丆东且且丘丏世世专; //Field offset: 0xA0

	public ClanBuildingProgress() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_DEV_LevelDown() { }

	public void U_DEV_LevelUp() { }

	public void U_ShowInfo() { }

	private 丛一万丒丕丏丅丐且 一万丄丒丙丕丟丏丞() { }

	private void 丅丌一丐七不下三丘(int 丟丛丙丏丅丗丗丘丝) { }

	private void 三丄丕丟丕三业丞丝() { }

	private void 专一丘丙丞丘丕丝丝() { }

	private void 世丆一下东且一丒一() { }

	internal void 丙一丈丞上万丑业丝(丂丑丒业七丆上不专 专丅丗丟七丟丆丐丟) { }

	private void 丛世丗丅丘丑与丒与() { }

	private void 丟丘丟丅丝丏丛丄丛() { }

}
