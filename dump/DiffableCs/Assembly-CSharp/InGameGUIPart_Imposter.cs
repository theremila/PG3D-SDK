//Type is in global namespace

public class InGameGUIPart_Imposter : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 一丈丕一专与丑世丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一丈丕一专与丑世丗(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丆丅丅专丟七丙万丞
	{
		public NetworkStartTable myPlayer; //Field offset: 0x10
		public NetworkStartTable killer; //Field offset: 0x18

		public 丆丅丅专丟七丙万丞() { }

		internal bool 一丆丟业万丒专丝丑(ValueTuple<String, Color32> x) { }

		internal bool 丆万丑上丐丝东不上(ValueTuple<String, Color32> x) { }

	}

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
	public static InGameGUIPart_Imposter instance; //Field offset: 0x0
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x28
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
	private Dictionary<专东丈丞丒东丂丗丟, TaskUIImposterModeAbstract> 丄丘世七不丈丐三丞; //Field offset: 0x1E8
	private TaskUIImposterModeAbstract 丕丛丒丄业丙上不丁; //Field offset: 0x1F0
	private int 丁与丒业万专万丏丑; //Field offset: 0x1F8
	private Coroutine 专丘且世七丒丟不丛; //Field offset: 0x200
	public Dictionary<GameObject, 丑上丝丙丙且丈丐丗> messagesBase; //Field offset: 0x208
	public Texture superHearingIcon; //Field offset: 0x210
	public Texture superVisionIcon; //Field offset: 0x218
	public Texture superSpeedIcon; //Field offset: 0x220
	private bool 与业丐丁丏东与丈丝; //Field offset: 0x228

	internal static bool 丞丐世上万丌一丏丝
	{
		internal get { } //Length: 301
	}

	public InGameGUIPart_Imposter() { }

	private void Awake() { }

	public bool CheckTapOnSabotageButton(Vector3 丛丌丕不丟丛丙万七) { }

	public void CloseTaskUI() { }

	public void HideAllMessages() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMutationTypeIcon(与丑三万丟七三三丌 且丅丌与且七丒丂丙, UITexture 三且且丛万丙丐丒东) { }

	public void ShowMessageBriefingCrew() { }

	public void ShowMessageBriefingMonster() { }

	public void ShowMessageCrewInstruction(bool 专丂丘与下丕专一东) { }

	public void ShowMessageCrewRunTimer(bool 专丂丘与下丕专一东) { }

	public void ShowMessageKeepTasking() { }

	public void ShowMessageMonsterHaveCaughtYou() { }

	public void ShowMessageMonsterInstruction() { }

	public void ShowMessageMonsterMutationForCrew(string 七上丐丒万丗丐不丗, 与丑三万丟七三三丌 且丅丌与且七丒丂丙) { }

	public void ShowMessageMonsterMutationForMonster(string 七上丐丒万丗丐不丗, 与丑三万丟七三三丌 且丅丌与且七丒丂丙) { }

	public void ShowMessageMonsterOnLoose() { }

	public void ShowMessageVignette() { }

	public void ShowMessageYouAreCrewMember() { }

	public void ShowMessageYouAreMonster() { }

	public void ShowWorldMap(bool 且三丆丈丙丏东丏业) { }

	private void Start() { }

	private void Update() { }

	private void 丂丝上丅丗丌东丂丆() { }

	[IteratorStateMachine(typeof(一丈丕一专与丑世丗))]
	private IEnumerator 七万丒不丙且与丙世() { }

	private void 丆丈丙七丙丑丕上下() { }

	internal static bool 上丈丁世七丟丏与七() { }

	private void 与万丄丞下万丁丅东(GameObject 丕丆万业丗丛七专且, bool 且三丆丈丙丏东丏业, float 丗不七丘且丘世东丂 = 3, float 丈丒丆世丂丞丛丕业 = 0) { }

	internal void 丒丈丞丞不丕丟一丂(PlayerTaskImposterMode 一专丂丏丝丞与不丐) { }

	private void 丗丐丅丑上专丂丝丙() { }

	internal void 丗丑且丙不丄三业丑(Player_move_c 丗丌丂丈七丒丙业丌) { }

	internal void 丕丅丕丛丙丕上万且() { }

}
