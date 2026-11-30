namespace PGCompany;

internal class ClanWarTributeChestController : Singleton<ClanWarTributeChestController>
{
	private enum 丕丆丄丑三世世丑不 : int
	{
		None = 0,
		NotInClanWar = 1,
		IncomeTimer = 2,
		Available = 3,
		UnderSiege = 4,
		NoIncome = 5,
		GoblinCollect = 6,
	}

	[SerializeField]
	private GameObject _notInWarContainer; //Field offset: 0x20
	[SerializeField]
	private GameObject _incomeTimerContainer; //Field offset: 0x28
	[SerializeField]
	private GameObject _availableContainer; //Field offset: 0x30
	[SerializeField]
	private GameObject _underSiegeContainer; //Field offset: 0x38
	[SerializeField]
	private GameObject _noIncomeContainer; //Field offset: 0x40
	[SerializeField]
	private GameObject _goblinCollectContainer; //Field offset: 0x48
	[SerializeField]
	private GameObject _buffSilverContainer; //Field offset: 0x50
	[SerializeField]
	private TextMeshBounds _timerTextMeshBounds; //Field offset: 0x58
	[SerializeField]
	private TextMeshBounds _silverTextMeshBounds; //Field offset: 0x60
	[SerializeField]
	private TextMeshBounds _silverBuffTextMeshBounds; //Field offset: 0x68
	[SerializeField]
	private TextMeshBounds _valorTextMeshBounds; //Field offset: 0x70
	private 丕丆丄丑三世世丑不 丈不专丝专丈丕丅三; //Field offset: 0x78
	private Dictionary<丕丆丄丑三世世丑不, GameObject> 不丏专丐丅三专丑丅; //Field offset: 0x80
	private Coroutine 东丝丌下与丈业丘下; //Field offset: 0x88

	public ClanWarTributeChestController() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丅丝业丛东丛不专丈() { }

	private void 且丘丟丈三一一七上(List<上丏丅东业丒三万丄> 丌丆东丒万丝业丛丘) { }

	private void 丙丕丂丐丒丞丆东下(丕丆丄丑三世世丑不 丗丁丈丒丕三丗东丅) { }

	internal void 丟丏丗丗三世丁丛且() { }

}
