//Type is in global namespace

public class InGameGUIPart_Imposter : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 丒与丏丛丆下万丐丟
	{
		public NetworkStartTable myPlayer; //Field offset: 0x10
		public NetworkStartTable killer; //Field offset: 0x18

		public 丒与丏丛丆下万丐丟() { }

		internal bool 丏丁丏东丏丙丑丛不(ValueTuple<String, Color32> x) { }

		internal bool 业丕丌万东丝一丌东(ValueTuple<String, Color32> x) { }

	}

	[CompilerGenerated]
	private sealed class 丙丑丙丘丁七丑上丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameGUIPart_Imposter <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丙丑丙丘丁七丑上丛(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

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
	public static InGameGUIPart_Imposter instance; //Field offset: 0x0
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x28
	public AudioSource myAudio; //Field offset: 0x30
	public AudioClip notificationKillSfx; //Field offset: 0x38
	public MiniMapController miniMap; //Field offset: 0x40
	[Header("Прогресс бар одного задания")]
	public GameObject pointCaptureBar; //Field offset: 0x48
	public UISprite captureBarSprite; //Field offset: 0x50
	public UILabel pointCaptureName; //Field offset: 0x58
	[Header("Общий прогресс бар всех заданий")]
	public GameObject mainTaskBar; //Field offset: 0x60
	public UISprite mainTaskBarSprite; //Field offset: 0x68
	[Header("Прогресс бар оставшегося времени матча для монстра и команды")]
	public GameObject monsterTimeLeftBar; //Field offset: 0x70
	public UISprite monsterTimeLeftBarSprite; //Field offset: 0x78
	public UILabel monsterTimeLeftBarLabel; //Field offset: 0x80
	public GameObject crewTimeLeftBar; //Field offset: 0x88
	public UISprite crewTimeLeftBarSprite; //Field offset: 0x90
	public UILabel crewTimeLeftBarLabel; //Field offset: 0x98
	[Header("Сообщение об убийстве члена команды монстром")]
	public GameObject crewDeadMessageObject; //Field offset: 0xA0
	public UILabel crewDeadNicknameLabel; //Field offset: 0xA8
	public UITexture crewDeadAvatarTexture; //Field offset: 0xB0
	[Header("Сообщение для новоявленного призрака")]
	public GameObject keepTasking; //Field offset: 0xB8
	[Header("Виньетка спрятавшегося в шкаф")]
	public GameObject vignetteHidden; //Field offset: 0xC0
	[Header("Сообщение для людей о том, что надо разбегаться, с таймером")]
	public GameObject crewTimerMessageObject; //Field offset: 0xC8
	public UILabel crewTimerMessageLabel; //Field offset: 0xD0
	[Header("Сообщение о мутации для людей")]
	public GameObject monsterMutationForCrew; //Field offset: 0xD8
	public UITexture monsterMutationForCrewIcon; //Field offset: 0xE0
	public UILabel monsterMutationForCrewLabel; //Field offset: 0xE8
	[Header("Сообщение о мутации для монстров")]
	public GameObject monsterMutationForMonster; //Field offset: 0xF0
	public UILabel monsterMutationForMonsterLabel; //Field offset: 0xF8
	public UITexture monsterMutationForMonsterIcon; //Field offset: 0x100
	[Header("Стартовая инструкция для монстра")]
	public GameObject monsterStartInstruction; //Field offset: 0x108
	[Header("Стартовая инструкция для людей")]
	public GameObject crewStartInstruction; //Field offset: 0x110
	[Header("Виньетка")]
	public GameObject vignette; //Field offset: 0x118
	[Header("Стартовое сообщение: вы монстр")]
	public GameObject youAreMonster; //Field offset: 0x120
	[Header("Стартовое сообщение: вы член команды")]
	public GameObject youAreCrewMember; //Field offset: 0x128
	[Header("Стартовый брифинг для монстра")]
	public GameObject briefingMonster; //Field offset: 0x130
	[Header("Стартовый брифинг для члена команды")]
	public GameObject briefingCrew; //Field offset: 0x138
	[Header("Индикаторы членов команды вверху экрана")]
	public GameObject remainingCrew; //Field offset: 0x140
	[Header("Монстр тебя поймал")]
	public GameObject monsterHaveCaughtYou; //Field offset: 0x148
	[Header("Монстр на свободе")]
	public GameObject monsterOnTheLoose; //Field offset: 0x150
	[Header("Список заданий")]
	public ImposterModeTasksUI tasksUI; //Field offset: 0x158
	public UILabel myPlayerTaskCount; //Field offset: 0x160
	public UILabel crewmenTasksCount; //Field offset: 0x168
	[Header("Кнопки саботажей")]
	public GameObject sabotageButtons; //Field offset: 0x170
	public SabotageButtonUI reactorSabotageButton; //Field offset: 0x178
	public SabotageButtonUI oxygenSabotageButton; //Field offset: 0x180
	public List<SabotageDoorButtonUI> doorsSabotageButtons; //Field offset: 0x188
	[Header("Визуальный эффект саботажа")]
	public PlayGadgetSFX sabotageSFX; //Field offset: 0x190
	[Header("Показать роль игрока")]
	public PlayGadgetSFX youAreImposter; //Field offset: 0x198
	public PlayGadgetSFX youAreCrewman; //Field offset: 0x1A0
	public PlayGadgetSFX deadSFX; //Field offset: 0x1A8
	[Header("Визуальный эффект, задание выполнено")]
	public PlayGadgetSFX taskComplete; //Field offset: 0x1B0
	[Header("Остальное")]
	public UITextureMasked deadMyPlayerAvatar; //Field offset: 0x1B8
	[Header("Остальное")]
	public UITextureMasked deadKillerAvatar; //Field offset: 0x1C0
	public UISprite deadMyPlayerBG; //Field offset: 0x1C8
	public UISprite deadKillerBG; //Field offset: 0x1D0
	public GameObject imposterMiniMapTip; //Field offset: 0x1D8
	[SerializeField]
	internal HFMRemaningCrewIndicator remaningCrewIndicator; //Field offset: 0x1E0
	private Dictionary<丌三且丗三万丁上丌, TaskUIImposterModeAbstract> 丄专世丒丆上业三丌; //Field offset: 0x1E8
	private TaskUIImposterModeAbstract 与丛丈一丞丛业且丁; //Field offset: 0x1F0
	private int 丙一丞丛不七一丒丛; //Field offset: 0x1F8
	private Coroutine 一七丞专不三且业专; //Field offset: 0x200
	public Dictionary<GameObject, 东丕丞丆三丙丞丌丂> messagesBase; //Field offset: 0x208
	public Texture superHearingIcon; //Field offset: 0x210
	public Texture superVisionIcon; //Field offset: 0x218
	public Texture superSpeedIcon; //Field offset: 0x220
	private bool 丄世世丏且丅丌丑丌; //Field offset: 0x228

	internal static bool 丙上丅专丒丄丅丘下
	{
		internal get { } //Length: 301
	}

	public InGameGUIPart_Imposter() { }

	private void Awake() { }

	public bool CheckTapOnSabotageButton(Vector3 丁丂丆丗且丂丘东丁) { }

	public void CloseTaskUI() { }

	public void HideAllMessages() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMutationTypeIcon(丒丒丐丆且丈丈丆七 世且万不丌东下丄不, UITexture 丅丝世万三丆下丗下) { }

	public void ShowMessageBriefingCrew() { }

	public void ShowMessageBriefingMonster() { }

	public void ShowMessageCrewInstruction(bool 上丈丂丒丒丆丑丝东) { }

	public void ShowMessageCrewRunTimer(bool 上丈丂丒丒丆丑丝东) { }

	public void ShowMessageKeepTasking() { }

	public void ShowMessageMonsterHaveCaughtYou() { }

	public void ShowMessageMonsterInstruction() { }

	public void ShowMessageMonsterMutationForCrew(string 丈不业与东丟丟且一, 丒丒丐丆且丈丈丆七 世且万不丌东下丄不) { }

	public void ShowMessageMonsterMutationForMonster(string 丈不业与东丟丟且一, 丒丒丐丆且丈丈丆七 世且万不丌东下丄不) { }

	public void ShowMessageMonsterOnLoose() { }

	public void ShowMessageVignette() { }

	public void ShowMessageYouAreCrewMember() { }

	public void ShowMessageYouAreMonster() { }

	public void ShowWorldMap(bool 专丙丏丒不三三三与) { }

	private void Start() { }

	private void Update() { }

	internal void 丁东丕上专专丕丌万() { }

	internal void 七世丌丛世三丙下七(Player_move_c 丗丂业丅东与丒丈丟) { }

	[IteratorStateMachine(typeof(丙丑丙丘丁七丑上丛))]
	private IEnumerator 丄专上丟东丁丟专丐() { }

	internal static bool 三丙上下丆丘丑丝东() { }

	internal void 上业世丂丟丂丘丝上(PlayerTaskImposterMode 丒丘丙丘丏丒丕丒丐) { }

	private void 不上七世七丝丝丗丈() { }

	private void 丒丄世丏丐专丙丞丏() { }

	private void 丝丌丁丄丝丘丄丒与() { }

	private void 丟且且东丌丑丄丅丟(GameObject 丏丘东丗万东丕丗丑, bool 专丙丏丒不三三三与, float 上丞上三万且丆且丏 = 3, float 丗丘丅七丕丘丂丟丐 = 0) { }

}
