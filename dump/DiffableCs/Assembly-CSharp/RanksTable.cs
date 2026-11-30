//Type is in global namespace

public class RanksTable : MonoBehaviour
{
	private const int 且丐不丟不丝万不万; //Field offset: 0x0
	private const int 丟业丂七丆丐上专丘; //Field offset: 0x0
	private const int 不丕丘一丁上丐丗丏; //Field offset: 0x0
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
	private Vector3 丌丐七不丌丝专丒且; //Field offset: 0x1B8
	private Vector3 丄丏世三丑东万丘丛; //Field offset: 0x1C4
	private Vector3 且丅丆丒丕丗丁世专; //Field offset: 0x1D0
	private Vector3 三下丗丗且丕丘丒丑; //Field offset: 0x1DC
	private List<NetworkStartTable> 且且且丈上丙三不丒; //Field offset: 0x1E8
	private List<NetworkStartTable> 丝下业一丟丅东一丈; //Field offset: 0x1F0
	private List<NetworkStartTable> 丕三丅与丄丝专三且; //Field offset: 0x1F8
	private List<NetworkStartTable> 丘一丌丄丏丈专丗业; //Field offset: 0x200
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
	private bool 丆业丝业丙丏丁丂丐; //Field offset: 0x260
	private string 丈三世与丈丅丛丞七; //Field offset: 0x268
	private bool 不丒丒丆业丄丙三丐; //Field offset: 0x270
	public int totalBlue; //Field offset: 0x274
	public int totalRed; //Field offset: 0x278
	public int sumBlue; //Field offset: 0x27C
	public int sumRed; //Field offset: 0x280
	private Vector3 万不丑丑专丌丙丟丝; //Field offset: 0x284
	private Vector3 丏万与丙丒丏丏七丁; //Field offset: 0x290
	private bool 业丈上与不下丝丗且; //Field offset: 0x29C

	public RanksTable() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	private void 一下下七丂丏世丟万() { }

	private void 一丞上专丟丄丄丌丙(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丁七与丂三世业丏丞() { }

	private void 丂业丕东丈一丒不万() { }

	private void 丂丛且丝丂丅世世丘(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丅三东丁业万丞丕上() { }

	private void 丅丏业丄丅丕丗丞丕() { }

	private void 丅丐丂与三万世丁不(UILabel[] 丒不丘丕丏专不丛一, string 丗世丛丛丙东丂丂业) { }

	private void 丅丗世下丅东丐丐丏(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丆丙丕一丑丕下丅三() { }

	private void 丈丏万东业丂世不一(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丈丘丑丟丆不丁丟丁() { }

	private void 三丟上丂丈丙丄丝且(ActionInTableButton 不丌丕三丛丘万丙丐, 丟一丌业丒三东七业 世不下不三丝下不丐, int 丌业丄丅丑丘丙三丛 = 0) { }

	private void 下丗万丅世丟丒丆丗() { }

	private void 下丝丞业丄丐丅世且() { }

	internal void 下丟下东丂专世丑万(bool 下丛万丄丈一丗丘丕, int 丏丗丛一丝丏业丟丈 = 0) { }

	private void 丌丈三丄丑丙专丑丐(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丌丐丕丁丏三七丗与(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丐丐丄一三丘丄丄丗(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丑丂丗丕三丐丕一丌(ActionInTableButton 不丌丕三丛丘万丙丐, NetworkStartTable 上不丝三丟丟上丟业, int 丐上丞且万不世丂且, int 丌业丄丅丑丘丙三丛 = 0) { }

	private bool 丑丄业丂丒丙丞东丒() { }

	internal void 丒业丘丏丘丘业丘不() { }

	private void 丗丑丑丛丝丑一业与(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	private void 丘下丌丕万三丘丗丂(bool 丁丝丆丝丝丘丅丈丝 = false) { }

	internal void 业业丝万不丁丄下万(int 业丂丅丂与一一且丅) { }

	internal void 丛丛世下丁七七丈丅(bool 下丛万丄丈一丗丘丕) { }

}
