//Type is in global namespace

public sealed class RespawnWindow : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject, Boolean> <>9__120_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丝下且丐世丈与一丘(GameObject frame, bool active) { }

	}

	[CompilerGenerated]
	private sealed class 一丈丈丛七丅业丘业
	{
		public float yourDps; //Field offset: 0x10
		public RespawnWindow <>4__this; //Field offset: 0x18
		public string yourWeaponTag; //Field offset: 0x20
		public 万专不丅七丂丁下丈 killerInfo; //Field offset: 0x28
		public float killerDps; //Field offset: 0x30
		public float maxDps; //Field offset: 0x34
		public bool showMy; //Field offset: 0x38
		public 丑万丌丟七丙丈丕万 weapon; //Field offset: 0x40
		public 丙世丑东且三上世且 yourUp; //Field offset: 0x48

		public 一丈丈丛七丅业丘业() { }

		internal void 丆三丄与三不一丙与() { }

	}

	[CompilerGenerated]
	private sealed class 丕丝丞丕下世丈不丕
	{
		public RespawnWindow <>4__this; //Field offset: 0x10
		public 七丈丂专丐丒丄专东 savePrice; //Field offset: 0x18

		public 丕丝丞丕下世丈不丕() { }

		internal void 丄丗丐丑丁丁丑上丝() { }

	}

	private static RespawnWindow 丑丝丈下下下丁丗丒; //Field offset: 0x0
	private const int 与丄七丛不丆丘丒与; //Field offset: 0x0
	private const int 丅三与丈丕丗丈丟三; //Field offset: 0x0
	public RespawnWindow_Healthbar healthbar; //Field offset: 0x20
	public RespawnWindowEquipmentItem armorItem; //Field offset: 0x28
	public RespawnWindowEquipmentItem bootsItem; //Field offset: 0x30
	public RespawnWindowEquipmentItem capeItem; //Field offset: 0x38
	public RespawnWindowEquipmentItem hatItem; //Field offset: 0x40
	public RespawnWindowEquipmentItem maskItem; //Field offset: 0x48
	public RespawnWindowEquipmentItem petItem; //Field offset: 0x50
	public RespawnWindowEquipmentItem gadgetToolsItem; //Field offset: 0x58
	public RespawnWindowEquipmentItem gadgetTrowingItem; //Field offset: 0x60
	public GameObject nextPlayerButton; //Field offset: 0x68
	public GameObject prevPlayerButton; //Field offset: 0x70
	public GameObject wearPanel; //Field offset: 0x78
	public GameObject showWearBtn; //Field offset: 0x80
	public GameObject hideWearBtn; //Field offset: 0x88
	public GameObject wearBtn; //Field offset: 0x90
	public UILabel autoRespawnTimerLabel; //Field offset: 0x98
	public UILabel canRespawnTimerLabel; //Field offset: 0xA0
	public UILabel canRespawnTimerSniperLabel; //Field offset: 0xA8
	public UILabel yourKillScoreLabel; //Field offset: 0xB0
	public UILabel enemyKillScoreLabel; //Field offset: 0xB8
	public UILabel autoRespawnTitleLabel; //Field offset: 0xC0
	public UILabel canRespawnTitleLabel; //Field offset: 0xC8
	public UILabel canRespawnTitleSniperLabel; //Field offset: 0xD0
	public GameObject cameraDrag; //Field offset: 0xD8
	public GameObject characterDrag; //Field offset: 0xE0
	public CharacterView characterView; //Field offset: 0xE8
	public Camera characterViewCamera; //Field offset: 0xF0
	public GameObject characterViewHolder; //Field offset: 0xF8
	public UITexture characterViewTexture; //Field offset: 0x100
	public GameObject killCountContainer; //Field offset: 0x108
	public GameObject goButtleContainer; //Field offset: 0x110
	public GameObject headLabel; //Field offset: 0x118
	public GameObject itemsContainer; //Field offset: 0x120
	public UITexture killerClanLogo; //Field offset: 0x128
	public UILabel killerClanNameLabel; //Field offset: 0x130
	public UILabel killerLevelNicknameLabel; //Field offset: 0x138
	[SerializeField]
	private UITexture _killerAvatar; //Field offset: 0x140
	public GameObject[] killerTournamentFrames; //Field offset: 0x148
	private readonly 丒丏三丑丒丐三万丛 丘丞丆丑万丙丐丕丟; //Field offset: 0x150
	private 万专不丅七丂丁下丈 三且丐丙丑丌万丈专; //Field offset: 0x158
	public WeaponInfoInRespawnWindow killerWeapon; //Field offset: 0x160
	public WeaponInfoInRespawnWindow yourWeapon; //Field offset: 0x168
	public UIButton respawnButton; //Field offset: 0x170
	public UIButton respawnButtonNow; //Field offset: 0x178
	public UIButton changeClassButton; //Field offset: 0x180
	public GameObject goLobbyBtn; //Field offset: 0x188
	public AudioClip respawnBuySound; //Field offset: 0x190
	public UILabel respawnPriceLabel; //Field offset: 0x198
	private int 丘丑丐丗专万丒丙丒; //Field offset: 0x1A0
	private int 七丌一丐丆七专丒与; //Field offset: 0x1A4
	public UILabel extractionPortaliumLabel; //Field offset: 0x1A8
	public GameObject winningBlue; //Field offset: 0x1B0
	public GameObject winningRed; //Field offset: 0x1B8
	public ButtonHandler goToLobby; //Field offset: 0x1C0
	[SerializeField]
	private WeaponToggleModulesUI armorKillerModulesUI; //Field offset: 0x1C8
	[SerializeField]
	private WeaponToggleModulesUI armorKillerModulesUIInHealthBar; //Field offset: 0x1D0
	[SerializeField]
	private WeaponToggleModulesUI weaponKillerToggleModulesUi; //Field offset: 0x1D8
	[SerializeField]
	private WeaponToggleModulesUI weaponYourToggleModulesUi; //Field offset: 0x1E0
	[SerializeField]
	private Transform _battlePassHolderRight; //Field offset: 0x1E8
	[SerializeField]
	private Transform _battlePassHolderCenter; //Field offset: 0x1F0
	[SerializeField]
	private Transform _pixelPassHolderCenter; //Field offset: 0x1F8
	private PixelPassTasksInGameUI 丁七不七丑丗且丐丟; //Field offset: 0x200
	[SerializeField]
	private Transform _clanwarTasksHolderCenter; //Field offset: 0x208
	[SerializeField]
	private Transform _cwHolderRight; //Field offset: 0x210
	[SerializeField]
	private GameObject _loadoutsButtonContainer; //Field offset: 0x218
	[SerializeField]
	private UILabel _loadoutsButtonNumber; //Field offset: 0x220
	[SerializeField]
	private GameObject _loadoutsUi; //Field offset: 0x228
	[SerializeField]
	private GameObject respawnPointsPanelFreeplay; //Field offset: 0x230
	private ChallangeConnectSceneAbstract 丕丙上丐丗丛且丌专; //Field offset: 0x238
	private bool 丝丂一丅一丑丅丛丂; //Field offset: 0x240
	private 丆东丛万七一丗与七 世丙业丞丈丝丘东丂; //Field offset: 0x248
	private bool 丐世丁不下丐世三丛; //Field offset: 0x250
	private Action 七丒丒丌丒丅丌丅丑; //Field offset: 0x258
	[SerializeField]
	private VeteranBadgeView veteranBadge; //Field offset: 0x260
	[SerializeField]
	private GameObject holderRestrictRespawnTimer; //Field offset: 0x268
	[SerializeField]
	private GameObject youSureWindow; //Field offset: 0x270
	[SerializeField]
	private UILabel timeToRestrictRespawnLabel; //Field offset: 0x278
	[SerializeField]
	private WidgetLayout timeToRestrictRespawnWidgetLayout; //Field offset: 0x280
	[SerializeField]
	private GameObject respawnCostFreeIcon; //Field offset: 0x288
	[SerializeField]
	private GameObject respawnCostGemIcon; //Field offset: 0x290
	[SerializeField]
	private UILabel[] respawnCostGemPriceLabel; //Field offset: 0x298
	[SerializeField]
	private ButtonHandler buttonReport; //Field offset: 0x2A0
	private bool 丅丝丗且丛世丐丂丝; //Field offset: 0x2A8
	private bool 上七丈丅丄业一丘丏; //Field offset: 0x2A9
	[SerializeField]
	private GameObject killerNameMainObject; //Field offset: 0x2B0
	private Player_move_c 丘专丕上七丘丄一一; //Field offset: 0x2B8
	private Transform 丁不丑丆丞丛丐不丝; //Field offset: 0x2C0
	private List<Player_move_c> 与丘丅丝不三丞丕丁; //Field offset: 0x2C8

	internal bool 七丁丛与三丐丄业丌
	{
		internal get { } //Length: 8
	}

	internal bool 上不丆一丂与丂丞丌
	{
		internal get { } //Length: 151
	}

	internal Player_move_c 与七下上丒丂丗专丂
	{
		internal get { } //Length: 8
	}

	internal static RespawnWindow 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 54
	}

	public bool 业丄一与丆专上专丄
	{
		 get { } //Length: 135
	}

	public bool 丛与丄丙世丁业丂与
	{
		 get { } //Length: 35
	}

	internal static string 东丏丑丆丁下丏丄丙
	{
		internal get { } //Length: 44
	}

	public RespawnWindow() { }

	private void Awake() { }

	public void CloseRespawnWindow() { }

	public void CloseYouSureWindow() { }

	public bool get_isCanClose() { }

	public bool get_isShown() { }

	public void HandleBackPlayerButton() { }

	public void HandleNextPlayerButton() { }

	public void Hide(bool 丝丛丗丁丒且丏丝七 = false) { }

	public void HideWearPanel() { }

	public void OnBtnChoiceCharacterClick() { }

	public void OnBtnGoBattleClick() { }

	public void OnBtnGoToLobbyClick() { }

	public void OnBtnGoToReportClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OpenYouSureWindow() { }

	private void Reset() { }

	public void SetCanRespawnTime(float 一与不丝丙丏丐丈丂) { }

	public void SetCurrentTime(float 一与不丝丙丏丐丈丂) { }

	public void SetRespawnButtonActive(bool 东丂下丁丕丆丄一丒, bool 丑且丞丛丞丝七业世 = false) { }

	public void ShowWearPanel() { }

	private void Start() { }

	public void U_HandleUpgradePressed() { }

	public void U_LoadoutsClicked() { }

	private void Update() { }

	internal bool 一丌七丆下丄丏与丐() { }

	private void 丁一下丆丒丁三丛丑(int 三三三丛丒丂丙丟丒) { }

	private void 丂东东东东丘丅上丘() { }

	private void 丂丞一丙丑丈丏不三() { }

	private void 七丒丑丒丆丟丆且丞(bool 丙丄丈万丅世且上万 = false) { }

	private static void 丄世丑东丛丗下丌且(bool 丌下丏一丅东丛丛丛) { }

	internal void 丅丐业一丝一丂丈专() { }

	private void 丈丅丛专丗丄丘丞业(bool 丑丏丝业丈丂一丙上, bool 丒丒丛丆世丕丗上丌) { }

	internal void 丈丛丘三东丆丝丒丄() { }

	internal void 上业万丘丆业丑丝丝(万专不丅七丂丁下丈 丐一业丑丌三丁上且) { }

	private void 下丌丒业丙丒专上丁() { }

	private void 与业丞丏丌业丗丙丙(bool 丝丛丗丁丒且丏丝七) { }

	internal void 与丟丆上丂且丙万东(bool 下丛万丄丈一丗丘丕) { }

	internal void 丏丌丘丈丘专丌业丌() { }

	private void 丏丑丟东丄三万专三() { }

	internal static string 丐不丅丙丁丏世东丙() { }

	internal static RespawnWindow 丑下与丕一丈丅丁丛() { }

	private void 丑丕丗丁业不业丘下(bool 丞丙上丞专上专丅丒 = true) { }

	internal bool 丒万且上下世不万世() { }

	private void 丒丒专丘丈下丞上世(bool 丑丏丝业丈丂一丙上) { }

	private void 丒丕丁业丗丙丈丛七(万专不丅七丂丁下丈 丝一世世丐上丘丌丛, bool 丞丙上丞专上专丅丒 = true) { }

	internal void 丒业不丝一业丗与世(万专不丅七丂丁下丈 丝一世世丐上丘丌丛) { }

	internal void 专丙三丄丗东上业丂(bool 且三丆丈丙丏东丏业) { }

	private static Texture 丗下专丗丝专上丕丄(万专不丅七丂丁下丈 丝一世世丐上丘丌丛) { }

	private void 且东下与丝丘丐丁三(Texture 丏专三丂上丞丕丒丕) { }

	private void 丕丒丝丐丛世三丛业() { }

	private void 丕世上丗丘丂丒世七() { }

	private void 世上丝丛丂下丆丗三() { }

	private void 世下专丄万丒丟业七() { }

	private void 世业丞丙丕业丗专丞() { }

	internal void 丘一东三下世丈丅万() { }

	internal Player_move_c 丙不丕丐丘业三丛与() { }

	private void 丛丏东丈丏一丟上一(万专不丅七丂丁下丈 丝一世世丐上丘丌丛) { }

	[CompilerGenerated]
	private void 东下上丐与丗且丟专() { }

	private void 丝丛万丌业三丞且世() { }

	private void 丟丅丙丄东丌不七不() { }

	[CompilerGenerated]
	private void 丟业丘且丄丝丁丒与() { }

}
