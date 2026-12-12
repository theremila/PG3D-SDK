//Type is in global namespace

public class RanksTable : MonoBehaviour
{
	private const int 下丘丁丈下专丝丟丙; //Field offset: 0x0
	private const int 丛丄丒丄且下丐丞下; //Field offset: 0x0
	private const int 丏丕东东丂丕万丆丐; //Field offset: 0x0
	[SerializeField]
	private NetworkStartTableNGUIController _networkStartTableNGUIController; //Field offset: 0x20
	public GameObject panelRanks; //Field offset: 0x28
	public GameObject panelRanksTeam; //Field offset: 0x30
	public GameObject panelRanksTeamDuel; //Field offset: 0x38
	public GameObject tekPanel; //Field offset: 0x40
	public GameObject panelRanksBattleRoyale; //Field offset: 0x48
	public GameObject panelRanksBattleRoyaleList; //Field offset: 0x50
	public GameObject panelRanksDungeons; //Field offset: 0x58
	public GameObject panelRanksScroll; //Field offset: 0x60
	public GameObject panelRanksArmRace; //Field offset: 0x68
	public GameObject panelRanksPlantTheBomb; //Field offset: 0x70
	[SerializeField]
	internal MutationTable panelRanksMutation; //Field offset: 0x78
	[SerializeField]
	internal PixelLegendsTable panelRanksPixelLegends; //Field offset: 0x80
	[SerializeField]
	internal HoldPositionsLargeTable panelRanksHoldPositionsLarge; //Field offset: 0x88
	[SerializeField]
	internal PixelLegendsTable panelRanksPumpkinHunting; //Field offset: 0x90
	public GameObject modePC1; //Field offset: 0x98
	public GameObject modeFC1; //Field offset: 0xA0
	public GameObject modeTDM1; //Field offset: 0xA8
	public GameObject modeSiege; //Field offset: 0xB0
	public ImposterRoomSettings imposterRoomSettingsPanel; //Field offset: 0xB8
	public ActionInTableButton[] playersButtonsDeathmatch; //Field offset: 0xC0
	public ActionInTableButton[] playersButtonsTeamFight; //Field offset: 0xC8
	public ActionInTableButton[] playersButtonsTeamDuel; //Field offset: 0xD0
	public ActionInTableButton[] playersButtonsBattleRoyale; //Field offset: 0xD8
	public ActionInTableButton[] playersButtonsArmRace; //Field offset: 0xE0
	public ActionInTableButton[] playersButtonsPlantTheBomb; //Field offset: 0xE8
	public ActionInTableButton[] playersButtonsMutation; //Field offset: 0xF0
	public DungeonTableItem[] playersButtonsDungeons; //Field offset: 0xF8
	public UILabel[] totalBlueTeam; //Field offset: 0x100
	public UILabel[] totalRedTeam; //Field offset: 0x108
	public UILabel[] totalBlueTeamDuel; //Field offset: 0x110
	public UILabel[] totalRedTeamDuel; //Field offset: 0x118
	public UILabel[] totalBlueTeamPlantTheBomb; //Field offset: 0x120
	public UILabel[] totalRedTeamPlantTheBomb; //Field offset: 0x128
	public UILabel teamOneLabel; //Field offset: 0x130
	public UILabel teamTwoLabel; //Field offset: 0x138
	public UILabel teamDuelOneLabel; //Field offset: 0x140
	public UILabel teamDuelTwoLabel; //Field offset: 0x148
	public UILabel plantTheBombTeamOneLabel; //Field offset: 0x150
	public UILabel plantTheBombTeamTwoLabel; //Field offset: 0x158
	public GameObject teamOneWinner; //Field offset: 0x160
	public GameObject teamTwoWinner; //Field offset: 0x168
	public GameObject teamDuelOneWinner; //Field offset: 0x170
	public GameObject teamDuelTwoWinner; //Field offset: 0x178
	public GameObject plantTheBombTeamOneWinner; //Field offset: 0x180
	public GameObject plantTheBombTeamTwoWinner; //Field offset: 0x188
	public GameObject plantTheBombChangeSidesLabelObject; //Field offset: 0x190
	public UILabel revBlueScore; //Field offset: 0x198
	public UILabel revBlueKills; //Field offset: 0x1A0
	public UILabel revRedLvl; //Field offset: 0x1A8
	public UILabel revRedNick; //Field offset: 0x1B0
	private Vector3 下丛一丁与丆专上且; //Field offset: 0x1B8
	private Vector3 万丆丂丛不丏丘世一; //Field offset: 0x1C4
	private Vector3 丌丞丑丙丙丏一丏七; //Field offset: 0x1D0
	private Vector3 一丈丝且丏丆东业下; //Field offset: 0x1DC
	private List<NetworkStartTable> 东七丆东丞一丑丝丁; //Field offset: 0x1E8
	private List<NetworkStartTable> 丈三东丕专丐上丝丄; //Field offset: 0x1F0
	private List<NetworkStartTable> 丗丝上丄与丏丕业世; //Field offset: 0x1F8
	private List<NetworkStartTable> 丑三丟丙丑丛不丒丞; //Field offset: 0x200
	public bool isShowRanks; //Field offset: 0x208
	public bool isShowTableWin; //Field offset: 0x209
	public GameObject revengeContainer; //Field offset: 0x210
	public bool isShowOldRanks; //Field offset: 0x218
	public ActionInTableButton playerButtonItemInScroll; //Field offset: 0x220
	public List<ActionInTableButton> playerButtonsInScroll; //Field offset: 0x228
	public UIScrollView playersScroll; //Field offset: 0x230
	public UIGrid playersGrid; //Field offset: 0x238
	public ActionInTableButton playerButtonItemInScrollTableScroll; //Field offset: 0x240
	public List<ActionInTableButton> playerButtonsInScrollTableScroll; //Field offset: 0x248
	public UIScrollView playersScrollTableScroll; //Field offset: 0x250
	public UIGrid playersGridTableScroll; //Field offset: 0x258
	private bool 丒下丌丝丏丌不丏下; //Field offset: 0x260
	private string 丒丟不丒专丌丐万丅; //Field offset: 0x268
	private bool 丄七丌丏丟丏丏万丐; //Field offset: 0x270
	public int totalBlue; //Field offset: 0x274
	public int totalRed; //Field offset: 0x278
	public int sumBlue; //Field offset: 0x27C
	public int sumRed; //Field offset: 0x280
	private Vector3 丈三一丅丆丂丕万丗; //Field offset: 0x284
	private Vector3 一且专丌与丄丙丈且; //Field offset: 0x290
	private bool 丐丆丗丛丏丒三丟七; //Field offset: 0x29C

	public RanksTable() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	private void 一三丂下上丒专丆丆(UILabel[] 上丌丛丏丒丆业丁丂, string 且且丈丛丂丘万世万) { }

	private void 丁丂丞一丙丘丙万丁() { }

	private void 丁万丕不上专丈业丝(bool 丑丑七丕丗丆丅丑丙 = false) { }

	internal void 丄一丐一万丐业且丁(bool 一丕丝且丌业丕不业, int 不丑世丅丝丐丏丘丂 = 0) { }

	private void 丄下丐一七丐丆丒丙(bool 丑丑七丕丗丆丅丑丙 = false) { }

	private void 丄丑丂丗丒世不且丞() { }

	internal void 丆丅七丆业丂丏七且() { }

	internal void 上丄丈丟丂东丅丒丛(bool 一丕丝且丌业丕不业) { }

	private void 上且万丈丂七丈专丕() { }

	private void 上丕丐丗丂丆与不东() { }

	private void 丌丞七丐业丞丏丛丙() { }

	private void 不丆丗丁丂不三丆丞(ActionInTableButton 丑丑东且上不丅丛丙, 丆不一专万丒下上丅 三三丞专丘专丞丛东, int 上三丐一丙丙上丞丙 = 0) { }

	private bool 不丌丒不丌丝业丆业() { }

	private void 不专丆丞丏丅丘丟世(bool 丑丑七丕丗丆丅丑丙 = false) { }

	private void 丏三业丈万业上世丕(bool 丑丑七丕丗丆丅丑丙 = false) { }

	private void 丐丏丒丛丁一丟上七() { }

	private void 丐丘下世丅一专丄与(bool 丑丑七丕丗丆丅丑丙 = false) { }

	private void 专丛丏三丆下丆东上(bool 丑丑七丕丗丆丅丑丙 = false) { }

	internal void 且丞丞丅丂万东丞丝(int 丙丌丈丞丈东丛下丆) { }

	private void 丙丙且丆丛专且世丁() { }

	private void 丙业丝业丈丅世下上() { }

	private void 业东丁世与丌丒东丌(ActionInTableButton 丑丑东且上不丅丛丙, NetworkStartTable 丅丙丅丑上丂东丑丝, int 业与丏丆业与丏丟丟, int 上三丐一丙丙上丞丙 = 0) { }

	private void 丝东丝且丈一万丗且(bool 丑丑七丕丗丆丅丑丙 = false) { }

	private void 丞丆丈七下三丏丂丂(bool 丑丑七丕丗丆丅丑丙 = false) { }

	private void 丞与丂且丝丌上丟且(bool 丑丑七丕丗丆丅丑丙 = false) { }

	private void 丞专不下丐丒丑丛丞() { }

}
