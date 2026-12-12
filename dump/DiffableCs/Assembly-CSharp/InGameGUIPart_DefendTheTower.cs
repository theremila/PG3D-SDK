//Type is in global namespace

internal sealed class InGameGUIPart_DefendTheTower : InGameGUIPartContainer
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
	private static readonly Dictionary<String, Dictionary`2<String, String>> 不丆业丄丗东丙且丒; //Field offset: 0x0
	public UILabel livesAmount; //Field offset: 0x28
	public UILabel wavesLabel; //Field offset: 0x30
	public UILabel myScoreLabel; //Field offset: 0x38
	public GameObject holderIntroObjective; //Field offset: 0x40
	public GameObject holderDefendObjectiveTimer; //Field offset: 0x48
	public UILabel[] defendObjectiveTimerLabel; //Field offset: 0x50
	public GameObject holderInfoBriefing; //Field offset: 0x58
	public GameObject holderInfoBriefingWave1; //Field offset: 0x60
	public GameObject holderInfoBriefingWave5; //Field offset: 0x68
	public GameObject holderInfoBriefingWave10; //Field offset: 0x70
	public GameObject holderDefendObjective; //Field offset: 0x78
	public GameObject holderEnemyCounter; //Field offset: 0x80
	public GameObject holderWaveProgression; //Field offset: 0x88
	public DefendTheTowerWaveLayout waveLayout; //Field offset: 0x90
	public UILabel[] holderWaveProgressionWaveLabel; //Field offset: 0x98
	public GameObject holderEnemiesAttacking; //Field offset: 0xA0
	public GameObject holderEnemiesDefeated; //Field offset: 0xA8
	public GameObject holderBossDetected; //Field offset: 0xB0
	public GameObject holderBossDefeated; //Field offset: 0xB8
	public UILabel[] bossDefeatedLivesRestorationLabel; //Field offset: 0xC0
	public GameObject holderWaitingForTeammates; //Field offset: 0xC8
	public GameObject holderTrainArrived; //Field offset: 0xD0
	public GameObject holderRespawn; //Field offset: 0xD8
	public GameObject holderFinVictory; //Field offset: 0xE0
	public GameObject holderFinDefeat; //Field offset: 0xE8
	public UILabel[] finDefeatReasonLabel; //Field offset: 0xF0
	public GameObject holderTrainHp; //Field offset: 0xF8
	public UISprite trainHpBar; //Field offset: 0x100
	public Dictionary<GameObject, 东丕丞丆三丙丞丌丂> messagesBase; //Field offset: 0x108

	private GameObject 丄丁丗丄一上丞丞上
	{
		private get { } //Length: 113
	}

	private static InGameGUIPart_DefendTheTower() { }

	public InGameGUIPart_DefendTheTower() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void SetTrainHpBarValue(float 丈丘且丟世丙丄万丘) { }

	public void ShowEnemyCounter(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageBossDefeated(bool 上丈丂丒丒丆丑丝东 = true, int 丞东不丟丁一万丗万 = 0) { }

	public void ShowMessageBossDetected(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageBriefing(bool 上丈丂丒丒丆丑丝东 = true, float 丏一丒上丛丝丏三丌 = 3) { }

	public void ShowMessageBriefingWave10(bool 上丈丂丒丒丆丑丝东 = true, float 丏一丒上丛丝丏三丌 = 3) { }

	public void ShowMessageBriefingWave5(bool 上丈丂丒丒丆丑丝东 = true, float 丏一丒上丛丝丏三丌 = 3) { }

	public void ShowMessageDefeat(bool 上丈丂丒丒丆丑丝东 = true, string 丛丕下不丏专丘丅丟 = "") { }

	public void ShowMessageDefendObjective(bool 上丈丂丒丒丆丑丝东 = true, float 丏一丒上丛丝丏三丌 = 3) { }

	public void ShowMessageDefendObjectiveTimer(bool 上丈丂丒丒丆丑丝东 = true, float 丏一丒上丛丝丏三丌 = 3) { }

	public void ShowMessageEnemiesAttacking(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageEnemiesDefeated(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageIntroObjective(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageRespawn(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageTrainArrived(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowMessageVictory(bool 上丈丂丒丒丆丑丝东 = true) { }

	public void ShowWaveProgression(bool 上丈丂丒丒丆丑丝东 = true) { }

	private void Start() { }

	private void Update() { }

	private void 丂与七丈丁专丕不丄(GameObject 丁下丄丄世七丁丅丐, 东丕丞丆三丙丞丌丂 丘上世丟万且丙丝万) { }

	private void 丄丕丗丗丁丄丘丒丅() { }

	private GameObject 万丗世丞丐丈万上东() { }

	private void 不上七世七丝丝丗丈() { }

	internal static string 与三丐东七且东一丅(string 丒下丏丅丝世丗丟丂) { }

	private void 丝丌丁丄丝丘丄丒与() { }

	private void 丟且且东丌丑丄丅丟(GameObject 丏丘东丗万东丕丗丑, bool 专丙丏丒不三三三与, float 上丞上三万且丆且丏 = 3) { }

}
