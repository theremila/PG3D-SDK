namespace PGCompany;

internal class ClanWarTributeChestController : Singleton<ClanWarTributeChestController>
{
	private enum 丈不丄丄丑丘世与丑 : int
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
	private 丈不丄丄丑丘世与丑 业丑专丛三世丈丞丟; //Field offset: 0x78
	private Dictionary<丈不丄丄丑丘世与丑, GameObject> 丞丆丛丙丄丁与上下; //Field offset: 0x80
	private Coroutine 与丂业丑丆丌东丒丑; //Field offset: 0x88

	public ClanWarTributeChestController() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丌丛不丒丝丏丄丂丙(丈不丄丄丑丘世与丑 丒丕三丗七且丑丄且) { }

	private void 丒不丑一丑上上业丟(List<且与丄丕业七丝业丌> 与万丒东东丗丕下丑) { }

	private void 丒丐不下七三丅上上() { }

	internal void 世业不世世东丑丒丐() { }

}
