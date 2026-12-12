//Type is in global namespace

internal sealed class InGameGUIPart_Extraction : InGameGUIPartContainer
{
	internal struct 东丕丞丆三丙丞丌丂
	{
		public float 丙丝丟一七世丕三丙; //Field offset: 0x0
		public float 一丙丘丄丐丈上丒丏; //Field offset: 0x4
		public int 万下丗不专丒东丛丛; //Field offset: 0x8
		public bool 丂丟丅专三丂业下上; //Field offset: 0xC
		public bool 东万七专丐丑丌丑不; //Field offset: 0xD

		public 东丕丞丆三丙丞丌丂(int 丄丗丑丈业丈一且丆 = 0, bool 丆世丁七丒业丄三上 = false, float 丆丅丁丁丁丆三丑丈 = 0, float 丂丈丈专丂万丗丁丙 = 0, bool 丈三丐丗下丛丞上丈 = false) { }

	}

	private const float 丟一丌丐丘东丙且丟; //Field offset: 0x0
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
	private bool 东丑丌丐丒业三丟丒; //Field offset: 0x180
	public Dictionary<GameObject, 东丕丞丆三丙丞丌丂> messagesBase; //Field offset: 0x188
	[SerializeField]
	private GameObject healthBarHolder; //Field offset: 0x190
	[SerializeField]
	private GameObject armorBarHolder; //Field offset: 0x198
	private float 丅丑丘东且不与丈丐; //Field offset: 0x1A0
	private float 丑丝丈且丝三业丙丒; //Field offset: 0x1A4
	[SerializeField]
	private GameObject healthBarHDamage; //Field offset: 0x1A8
	[SerializeField]
	private GameObject healthBarHHeal; //Field offset: 0x1B0
	private float 七七丕丁一丄丑丁七; //Field offset: 0x1B8
	private float 三丐丅丁丗上与丈丈; //Field offset: 0x1BC
	[SerializeField]
	private GameObject armorBarHDamage; //Field offset: 0x1C0
	[SerializeField]
	private GameObject armorBarHHeal; //Field offset: 0x1C8
	public float barsChangeTime; //Field offset: 0x1D0

	public InGameGUIPart_Extraction() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void SetBossHpFill(float 东三世世东不丄丝丄) { }

	public void ShowMessageBossHp(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageBossSpawn() { }

	public void ShowMessageBriefing(bool 上丈丂丒丒丆丑丝东 = true, float 丝丟丟下七丟三且丞 = 3) { }

	public void ShowMessageEvacuationStart(bool 专丙丏丒不三三三与 = true) { }

	public void ShowMessageLose() { }

	public void ShowMessageOnEvacuationZone(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageOnMatchStart() { }

	public void ShowMessageOnScoreIncrease() { }

	public void ShowMessageWanted() { }

	public void ShowMessageWin(string 丐丛丙丏七东丆丟丂) { }

	public void ShowTotalScoreHolder(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowWorldMap(bool 专丙丏丒不三三三与) { }

	private void Start() { }

	private void Update() { }

	private void 三丈丝丏世丒丙业专() { }

	private void 不上七世七丝丝丗丈() { }

	private void 不丙丘万丗与万丕业() { }

	private void 丙丁世丁且丄丛丕万() { }

	private void 丝丌丁丄丝丘丄丒与() { }

	private void 丟且且东丌丑丄丅丟(GameObject 丏丘东丗万东丕丗丑, bool 专丙丏丒不三三三与, float 上丞上三万且丆且丏 = 3, float 丗丘丅七丕丘丂丟丐 = 0) { }

	internal void 丟丘丕丌丅丟上丅丒() { }

}
