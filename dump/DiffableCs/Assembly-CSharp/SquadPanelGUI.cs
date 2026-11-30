//Type is in global namespace

public class SquadPanelGUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__103_0; //Field offset: 0x8
		public static Func<String, Boolean> <>9__105_0; //Field offset: 0x10
		public static Comparison<Transform> <>9__188_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丁丁丅一丟下丗丆丏(Transform x, Transform y) { }

		internal void 丏丅丂下不丁七且丄() { }

		internal bool 丏丙丕丈丐丑七丆丞(string x) { }

	}

	[CompilerGenerated]
	private sealed class 一丈丈丛七丅业丘业
	{
		public string mapName; //Field offset: 0x10

		public 一丈丈丛七丅业丘业() { }

		internal bool 丁丈丕丙丛丆上不不(不丕丏丞世七东丁丘 x) { }

	}

	[CompilerGenerated]
	private sealed class 丄下丏与下丒丛丛七
	{
		public SquadPanelGUI <>4__this; //Field offset: 0x10
		public int i; //Field offset: 0x18
		public Func<不丕丏丞世七东丁丘, Boolean> <>9__0; //Field offset: 0x20

		public 丄下丏与下丒丛丛七() { }

		internal bool 丗且丝丄丂丂丐丑丆(不丕丏丞世七东丁丘 x) { }

	}

	[CompilerGenerated]
	private sealed class 专七丂丁丕三与丏丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SquadPanelGUI <>4__this; //Field offset: 0x20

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
		public 专七丂丁丕三与丏丏(int <>1__state) { }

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

	internal static SquadPanelGUI 下万丝丛业丁一丕丁; //Field offset: 0x0
	public UIButton chatSendButton; //Field offset: 0x20
	public UITable chatTable; //Field offset: 0x28
	public UIScrollView chatScrollView; //Field offset: 0x30
	public PrivateMessageItem chatMessagePrefab; //Field offset: 0x38
	public GameObject stickersShopBanner; //Field offset: 0x40
	public MyUIInput chatInput; //Field offset: 0x48
	public ChatAnimator chatAnimator; //Field offset: 0x50
	public AudioClip playerJoinedSound; //Field offset: 0x58
	public AudioClip playerQuitSound; //Field offset: 0x60
	public ButtonHandler backBtn; //Field offset: 0x68
	public ButtonHandler invitePlayersBtn; //Field offset: 0x70
	public ButtonHandler goBtn; //Field offset: 0x78
	public ButtonHandler readyBtn; //Field offset: 0x80
	public ButtonHandler messageButtonOk; //Field offset: 0x88
	public ButtonHandler messageButtonCancel; //Field offset: 0x90
	public ButtonHandler buyTicketsBtn; //Field offset: 0x98
	public ButtonHandler blockButtonOk; //Field offset: 0xA0
	public ButtonHandler downloadBtn; //Field offset: 0xA8
	public GameObject selectStandart; //Field offset: 0xB0
	public GameObject selectMiniGames; //Field offset: 0xB8
	public GameObject viewMode; //Field offset: 0xC0
	public GameObject selectGameMode; //Field offset: 0xC8
	public GameObject selectFull; //Field offset: 0xD0
	public GameObject viewFull; //Field offset: 0xD8
	public GameObject selectClanWarTaskUnavailableView; //Field offset: 0xE0
	public GameObject selectClanWarTaskView; //Field offset: 0xE8
	public GameObject silverMineSiegeClanWarTaskView; //Field offset: 0xF0
	public GameObject silverMineRaidClanWarTaskView; //Field offset: 0xF8
	public GameObject selectClanWarEventSiegeView; //Field offset: 0x100
	public GameObject selectClanWarEventRaidView; //Field offset: 0x108
	public ModulesTableUI dungeonModulesPanel; //Field offset: 0x110
	public GameObject cwMineModules; //Field offset: 0x118
	public GameObject selectClanWarTestEventSiegeView; //Field offset: 0x120
	public GameObject selectClanWarTestEventRaidView; //Field offset: 0x128
	public UILabel[] headerLabels; //Field offset: 0x130
	public GameObject miniGamePrice; //Field offset: 0x138
	public GameObject doubleRewardObject; //Field offset: 0x140
	public UILabel miniGamePriceLabel; //Field offset: 0x148
	public UILabel viewGamemodeName; //Field offset: 0x150
	public UILabel viewGamemodeRules; //Field offset: 0x158
	public UILabel viewFullGamemodeName; //Field offset: 0x160
	public UILabel viewFullGamemodeRules; //Field offset: 0x168
	public UILabel viewMapName; //Field offset: 0x170
	public UILabel labelTimer; //Field offset: 0x178
	public UILabel selectGamemodeName; //Field offset: 0x180
	public UILabel selectMiniGamemodeName; //Field offset: 0x188
	public UILabel selectMiniGamemodeRules; //Field offset: 0x190
	public UITexture viewMapTexture; //Field offset: 0x198
	public AssetBundlesStateMonitorView viewMapBundlesStateMonitorView; //Field offset: 0x1A0
	[SerializeField]
	private ItemListSlides itemListSlides; //Field offset: 0x1A8
	public GameObject viewDescriptionContainer; //Field offset: 0x1B0
	public GameObject viewDungeonsContainer; //Field offset: 0x1B8
	public UILabel viewDungeonsModeName; //Field offset: 0x1C0
	public UILabel viewDungeonsDescription; //Field offset: 0x1C8
	public GameObject dungeonsEasyDif; //Field offset: 0x1D0
	public GameObject dungeonMediumDif; //Field offset: 0x1D8
	public GameObject dungeonsHardDif; //Field offset: 0x1E0
	public DungeonWindowUI dungeonsUI; //Field offset: 0x1E8
	public MapEventWindowUI viewMapEvent; //Field offset: 0x1F0
	public GameObject selectGameModeBlocker; //Field offset: 0x1F8
	public GameObject messagePanel; //Field offset: 0x200
	public GameObject clanWarBlockingPanel; //Field offset: 0x208
	public UILabel messageText; //Field offset: 0x210
	public UILabel labelNotEngougthTickets; //Field offset: 0x218
	public UILabel labelNotEngougthTicketsHost; //Field offset: 0x220
	public UILabel blockPanelText; //Field offset: 0x228
	public List<MapPreviewGUI> mapPreviewItems; //Field offset: 0x230
	public GameObject mapPreviewItem; //Field offset: 0x238
	public UIScrollView mapsScroll; //Field offset: 0x240
	public UIScrollView modesScroll; //Field offset: 0x248
	public GameObject mapsGrid; //Field offset: 0x250
	public GameObject modesWrap; //Field offset: 0x258
	public GameObject miniModesWrap; //Field offset: 0x260
	public UITable buttonsTable; //Field offset: 0x268
	public bool isActive; //Field offset: 0x270
	private bool 七丂丗上东丘不丗丘; //Field offset: 0x271
	private bool 七丑且丌丐丙丝三与; //Field offset: 0x272
	private bool 丂丕丕丒一不丂上专; //Field offset: 0x273
	private bool 世与丞丟丐三丝丘东; //Field offset: 0x274
	private bool 丘万丒专七丄丆丗且; //Field offset: 0x275
	private bool 不丝丘丕专世东丄下; //Field offset: 0x276
	public SquadPlayerPreview[] playerPreviews; //Field offset: 0x278
	private IDisposable 与丞丗丙世丌且上丗; //Field offset: 0x280
	private IDisposable 丞丅东丁丐东丗下丟; //Field offset: 0x288
	private IDisposable 丄下七丕丆七一丂丑; //Field offset: 0x290
	private Texture 丟一且丛丁丘世丛丈; //Field offset: 0x298
	private AllScenesForMode 丘丁丛丕丏丝上万丆; //Field offset: 0x2A0
	[Header("Siege")]
	public SquadPlayerPreview siegeLeaderPreview; //Field offset: 0x2A8
	public SquadPlayerPreview playerPreviewItem; //Field offset: 0x2B0
	private List<SquadPlayerPreview> 一且三世丆七万丌业; //Field offset: 0x2B8
	public UIScrollView siegePreviewsScroll; //Field offset: 0x2C0
	public UIGrid siegePreviewsGrid; //Field offset: 0x2C8
	public GameObject startGameBlock; //Field offset: 0x2D0
	public UILabel startGameBlockLabel; //Field offset: 0x2D8
	public SquadDungeonPopup dungeonPopup; //Field offset: 0x2E0
	[SerializeField]
	private GameObject _buttonsContainer; //Field offset: 0x2E8
	[SerializeField]
	private GameObject _downloadContainer; //Field offset: 0x2F0
	private GameObject 且丒丄丈丌与且丁不; //Field offset: 0x2F8
	private Vector3 丝七丑丗三专丘七丂; //Field offset: 0x300
	private int 丑东专丙专与丂专丞; //Field offset: 0x30C
	private 专丟丝且丅东丈一丂 丑三丅丆丂万专与下; //Field offset: 0x310
	private List<丂丐丒专丗不丛不不> 一丟丅丘丌不业丛丒; //Field offset: 0x318
	private List<SceneInfo> 丕不业东东业丟丝丟; //Field offset: 0x320
	private Comparison<Transform> 与丌丛丙丅业丄丂丒; //Field offset: 0x328
	private float 丛丞下丗丑万丝丐一; //Field offset: 0x330
	[HideInInspector]
	public bool updatePlayersGrid; //Field offset: 0x334

	public SquadPanelGUI() { }

	public void ActivatePanel(bool 七丂丗上东丘不丗丘, bool 七丑且丌丐丙丝三与, 一丌丑丌丁丂一丘丝 丅专丛世丅丛丛丁三) { }

	public void AddChatMessage(string 丌丗丝丝丒丁一丁丁, string 三上上丒东丘丝一丅, string 丆丙丂业与丆丞丏丑, bool 丒丕丏丐丅丐丁丆东) { }

	private void Awake() { }

	public void CenterOnMode(GameObject 丁丈丙且七七丘丕东) { }

	public void ClearChat() { }

	public void DeactivatePanel() { }

	public void HandleArmoryClicked() { }

	public void HandleChatInputChange() { }

	public void HandleDownloadBtn() { }

	public void HandleResumeFromArmory() { }

	public void HandleSendMesssage() { }

	public void HandleSmileButton() { }

	public void HandleStickersShopButton() { }

	public void HideMessagePanel() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetSelectedMapList() { }

	public void SendSmile(string 丈与万上七丂世丞丕) { }

	public void SetAvaliableSlots(int 东丟丂丒且三三丛丅) { }

	public void SetDungeonAvaliableByModules(bool 丁丈上丘丆专且东东) { }

	public void SetDungeonAvaliableByProgress(bool 丁丈上丘丆专且东东, int 丈丟丌丞丕丛东丛丄) { }

	public void SetEmptyGameMode() { }

	public void SetFullStatus(bool 丛丅下丈业丂与万丙) { }

	public void SetMiniGamesPriceActive(bool 七丂丗上东丘不丗丘, int 万七业丌丕丝丗丝世, bool 丟丂丑丈丌与丛丌专) { }

	public void SetViewMiniGameGUI(bool 七丂丗上东丘不丗丘) { }

	public void ShowMessagePanel(string 三上上丒东丘丝一丅, bool 丘一丏与万专丛丑丘, bool 丅专世丏丗丗丐世丐) { }

	private void Start() { }

	private void Update() { }

	public void UpdateSquadInfo(丂世东且上丝丆一不 上丘一丘丌丈丁丞丟, List<丂世东且上丝丆一不> 不丆七丛丌丅丕且一) { }

	public void UpdateSquadTicketsInfo(List<丂世东且上丝丆一不> 不丆七丛丌丅丕且一, int 专丘丄丕且丑万丗且) { }

	public void UpdateStartTimer(bool 且三丆丈丙丏东丏业, float 丞丟丟上七丗不下丐 = 0) { }

	private void 一上丙丝专丞丞丗万(专丟丝且丅东丈一丂 且丛丅且丞七丌万丝) { }

	private void 丁丈丕丗丕丆丛世丑() { }

	private void 丁丈丕丗丕丆丛世丑(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丁上丏丆丄丕丝七丞(MapPreviewGUI 业丗丈上丒丛三丈丗) { }

	private void 丁丙一丄丙一丟万三() { }

	private void 七丂上丈七丗丞万丅(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 七下丘丐丁丙丈丂东(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 七丒丅三世丄世下丏() { }

	[IteratorStateMachine(typeof(专七丂丁丕三与丏丏))]
	private IEnumerator 丄丆丗不丑丗丐丁丟() { }

	internal void 丄丛丙丄丂丈专丞专(MapPreviewGUI 东丂三丑不东一丛丙) { }

	private void 丅万一丄上丄丛丝丗(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丅不丙丐业丈世丈丒() { }

	private void 丆丈下丌丞丄丕丟丌() { }

	private void 丈七丘世丏丁下三丘(MapPreviewGUI 业丗丈上丒丛三丈丗, SceneInfo 丝丂丌丆丟七七丈三, List<Int32> 不世业丂丞丘丙上丆, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null, 上业七东一丘丞丄丄 世下丌丅七与一丝不 = 0) { }

	private void 丈丅七七七丒一丏丗(IEnumerable<Int32> 与丘丅三丒一丟丆丞) { }

	internal void 丈丛丑丅丟丄丒丟丛(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	private void 三丌丝与且丞与世丟(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 三丌丝与且丞与世丟() { }

	private static List<Int32> 上丁与丅七丘东下丆(string 东一丄丕丞丘七丝与, 业与东丞七丛万且丝 与下丝专丒上丅业丙) { }

	private void 丌丗丞世丕丌丒一丑() { }

	private void 不丆与丏三丄丄丘丐() { }

	private void 不丆与丏三丄丄丘丐(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private List<Transform> 不丒丐万丌丞且七业(Transform 丑世万丝与上七丗丗) { }

	private void 不且业丟丄与上丒与() { }

	private void 与一丈丙业丈丂丑丕() { }

	private void 与丈专丂与世东丝与(GameObject 不丌与下万丈丏丂丐) { }

	private void 与丏万丒丐丌且丁上() { }

	private void 丏七丈与丟万上丅三(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丏丐丈丂七丄丕丙丁(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal void 丐丏丄一丌与上丒三(丂丝世业丟丘下上丙 东丂三丑不东一丛丙, 业与东丞七丛万且丝 万下丒丏丌世且不丛) { }

	internal void 丑一丐专且丂下东东(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal void 丑丄丝三丙丐世丄丞() { }

	private void 丑丗下丒丅丒丂不万(string 东一丄丕丞丘七丝与) { }

	internal void 专东丝丞七七丝万丂(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal void 且万三丗丗与万丒东() { }

	private void 丕丐丞丗东丝上万丞() { }

	private Transform 丕丟一丆东下丞丂七(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal void 丘丑丝业丒业且丞东(丞专不不丆丏一三东 丁与七下七上丘上与) { }

	internal void 业丘丐且下不下丈丏(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal void 丛下东丈世上丛丄丆(string 三上上丒东丘丝一丅) { }

	private void 东丅与业七世世丅丟() { }

	private void 东与丌丘丗丙丁丙丈() { }

	internal void 东且一丑一丛丗丅七(丂丝世业丟丘下上丙 东丂三丑不东一丛丙) { }

	private bool 东业丅丛丅不丒丞丏(专丟丝且丅东丈一丂 丑三丅丆丂万专与下) { }

	internal void 丝万丟七七丅丕业东(上专丟下世丞丞七三 一专丂丏丝丞与不丐) { }

	internal void 丝与上世不丟丙与丄() { }

	private bool 丝业下丟东丙且与专(专丟丝且丅东丈一丂 且丛丅且丞七丌万丝) { }

	private void 丞七东世业丄丒丅丙() { }

	internal void 丞丙丈下丈丒丗丁丅(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	[CompilerGenerated]
	private void 丟丝东丏丙丛丝丈下(Texture 丅丝一下且丄业丒丒) { }

}
