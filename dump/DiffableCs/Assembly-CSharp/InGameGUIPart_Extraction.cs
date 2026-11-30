//Type is in global namespace

internal sealed class InGameGUIPart_Extraction : InGameGUIPartContainer
{
	internal struct 丑上丝丙丙且丈丐丗
	{
		public float 与三一上丆不丞丑东; //Field offset: 0x0
		public float 丁丑丘丑下丕万上与; //Field offset: 0x4
		public int 与丝丞丅东丆专丅丏; //Field offset: 0x8
		public bool 业丘业丛丕丟且丆业; //Field offset: 0xC
		public bool 丛丐丁下丄丟丏丐丈; //Field offset: 0xD

		public 丑上丝丙丙且丈丐丗(int 丅东丗丝丛三丏且丕 = 0, bool 下丂丏丈丝七丅三丘 = false, float 专万业三丙丝与与万 = 0, float 丌丛丅专丘丁丏专丟 = 0, bool 与丞丒且东丗丒一丟 = false) { }

	}

	private const float 不丕丑丟丁七专丐丕; //Field offset: 0x0
	public GameObject messageObject_onMatchStart; //Field offset: 0x28
	public GameObject messageObject_onMatchStartOutro; //Field offset: 0x30
	public GameObject messageObject_evacuationStart; //Field offset: 0x38
	[SerializeField]
	private GameObject evacuationStart_step1; //Field offset: 0x40
	[SerializeField]
	private GameObject evacuationStart_step2; //Field offset: 0x48
	[SerializeField]
	private GameObject evacuationOnPointHolder; //Field offset: 0x50
	[SerializeField]
	private GameObject evacuationOutsidePointHolder; //Field offset: 0x58
	public GameObject messageObject_evacuationRun; //Field offset: 0x60
	public GameObject messageObject_bossAppeared; //Field offset: 0x68
	public GameObject messageObject_bossHpHolder; //Field offset: 0x70
	public UIProgressBar bossHpBar; //Field offset: 0x78
	public GameObject messageObject_briefing; //Field offset: 0x80
	public GameObject messageObject_wanted; //Field offset: 0x88
	public GameObject messageObject_onEvacZone; //Field offset: 0x90
	public GameObject endMatchHolder; //Field offset: 0x98
	public GameObject messageObject_youMadeItAndTookPortalium; //Field offset: 0xA0
	public UILabel portaliumCountMadeItLabel; //Field offset: 0xA8
	public GameObject messageObject_youDidNotGetOut; //Field offset: 0xB0
	public UILabel playersLeftLabel; //Field offset: 0xB8
	public UILabel timeLeftLabel; //Field offset: 0xC0
	public GameObject iconTimer; //Field offset: 0xC8
	public GameObject iconEvacuation; //Field offset: 0xD0
	public UILabel evacuationTimeLeftLabel; //Field offset: 0xD8
	public GameObject holderTotalScore; //Field offset: 0xE0
	public UILabel scoreLabel; //Field offset: 0xE8
	public GameObject messageObject_onScoreIncrease; //Field offset: 0xF0
	public SimpleTweenePlayer messageObject_onScoreIncreaseTween; //Field offset: 0xF8
	public GameObject holderExtractionObjectiveProgress; //Field offset: 0x100
	public UISprite healthMainBar; //Field offset: 0x108
	public UISprite healthTakeHealBar; //Field offset: 0x110
	public UISprite healthTakeDamageBar; //Field offset: 0x118
	public UISprite armorMainBar; //Field offset: 0x120
	public UISprite armorTakeHealBar; //Field offset: 0x128
	public UISprite armorTakeDamageBar; //Field offset: 0x130
	public GameObject multiplicatorLayoutHolder; //Field offset: 0x138
	public GameObject timesInfoHolder; //Field offset: 0x140
	public ExtractionMultiplicatorUpgradeFillBar[] multiplicatorUpgradeFillBars; //Field offset: 0x148
	public ExtractionMultiplicatorUpgradeFillEffect[] multiplicatorUpgradeFillEffects; //Field offset: 0x150
	public UILabel wantedLevelLabel; //Field offset: 0x158
	public UILabel portaliumProgressBarLabel; //Field offset: 0x160
	public GameObject portaliumProgressBarHolderGather; //Field offset: 0x168
	public GameObject portaliumProgressBarHolderOpened; //Field offset: 0x170
	public GameObject holderHaunted; //Field offset: 0x178
	private bool 丝上万丙业丟七丒丏; //Field offset: 0x180
	public Dictionary<GameObject, 丑上丝丙丙且丈丐丗> messagesBase; //Field offset: 0x188
	[SerializeField]
	private GameObject healthBarHolder; //Field offset: 0x190
	[SerializeField]
	private GameObject armorBarHolder; //Field offset: 0x198
	private float 丕丙上万丙丂丑丌丒; //Field offset: 0x1A0
	private float 丁世万丑与丆丏世丞; //Field offset: 0x1A4
	[SerializeField]
	private GameObject healthBarHDamage; //Field offset: 0x1A8
	[SerializeField]
	private GameObject healthBarHHeal; //Field offset: 0x1B0
	private float 丆丘丗丗丂丂丄一丈; //Field offset: 0x1B8
	private float 丌且与丆丈世丟业丞; //Field offset: 0x1BC
	[SerializeField]
	private GameObject armorBarHDamage; //Field offset: 0x1C0
	[SerializeField]
	private GameObject armorBarHHeal; //Field offset: 0x1C8
	public float barsChangeTime; //Field offset: 0x1D0

	public InGameGUIPart_Extraction() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void SetBossHpFill(float 丌丆丛与丙丕丑三且) { }

	public void ShowMessageBossHp(bool 专丂丘与下丕专一东 = true) { }

	public void ShowMessageBossSpawn() { }

	public void ShowMessageBriefing(bool 专丂丘与下丕专一东 = true, float 丑世万丝与上七丗丗 = 3) { }

	public void ShowMessageEvacuationStart(bool 且三丆丈丙丏东丏业 = true) { }

	public void ShowMessageLose() { }

	public void ShowMessageOnEvacuationZone(bool 专丂丘与下丕专一东 = true) { }

	public void ShowMessageOnMatchStart() { }

	public void ShowMessageOnScoreIncrease() { }

	public void ShowMessageWanted() { }

	public void ShowMessageWin(string 丈专不丞三丆丗丈上) { }

	public void ShowTotalScoreHolder(bool 专丂丘与下丕专一东 = true) { }

	public void ShowWorldMap(bool 且三丆丈丙丏东丏业) { }

	private void Start() { }

	private void Update() { }

	private void 丂丝上丅丗丌东丂丆() { }

	private void 与万丄丞下万丁丅东(GameObject 丕丆万业丗丛七专且, bool 且三丆丈丙丏东丏业, float 丗不七丘且丘世东丂 = 3, float 丈丒丆世丂丞丛丕业 = 0) { }

	private void 丏七三不与丗丙下丘() { }

	private void 丗丐丅丑上专丂丝丙() { }

	internal void 且三七丁一丗丂丑丐() { }

	private void 且丛业七不世丆七丑() { }

	private void 丞七三丂丟丙丌丌丘() { }

}
