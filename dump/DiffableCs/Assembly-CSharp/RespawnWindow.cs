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

		internal void 丐丕丟七三一七一丒(GameObject frame, bool active) { }

	}

	[CompilerGenerated]
	private sealed class 丌丏七丆丅丒万业丙
	{
		public RespawnWindow <>4__this; //Field offset: 0x10
		public 丘丒七万丁丅下且丆 savePrice; //Field offset: 0x18

		public 丌丏七丆丅丒万业丙() { }

		internal void 一万专丂丄丌丙丟丁() { }

	}

	[CompilerGenerated]
	private sealed class 与与丗丟专与丒丌丗
	{
		public float yourDps; //Field offset: 0x10
		public RespawnWindow <>4__this; //Field offset: 0x18
		public string yourWeaponTag; //Field offset: 0x20
		public 丄丌丄丁一东丅七东 killerInfo; //Field offset: 0x28
		public float killerDps; //Field offset: 0x30
		public float maxDps; //Field offset: 0x34
		public bool showMy; //Field offset: 0x38
		public 且七丗丑丒万业丒业 weapon; //Field offset: 0x40
		public 万丙丑业七丆丛丐东 yourUp; //Field offset: 0x48

		public 与与丗丟专与丒丌丗() { }

		internal void 七丟丌丘丅丌丈丝与() { }

	}

	private static RespawnWindow 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
	private const int 丛丗万上丄与丅丘上; //Field offset: 0x0
	private const int 丞丂一丙万丗丕丟三; //Field offset: 0x0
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
	private readonly 丛不丛下丟丗丂丂世 丌丌丒且不丘丄下丏; //Field offset: 0x150
	private 丄丌丄丁一东丅七东 丁万业丈专丐一丅与; //Field offset: 0x158
	public WeaponInfoInRespawnWindow killerWeapon; //Field offset: 0x160
	public WeaponInfoInRespawnWindow yourWeapon; //Field offset: 0x168
	public UIButton respawnButton; //Field offset: 0x170
	public UIButton respawnButtonNow; //Field offset: 0x178
	public UIButton changeClassButton; //Field offset: 0x180
	public GameObject goLobbyBtn; //Field offset: 0x188
	public AudioClip respawnBuySound; //Field offset: 0x190
	public UILabel respawnPriceLabel; //Field offset: 0x198
	private int 且丕七一丒且丛丒万; //Field offset: 0x1A0
	private int 丒与丒一丙专七丟丛; //Field offset: 0x1A4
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
	private PixelPassTasksInGameUI 丕且丕丐丙丒下丘丒; //Field offset: 0x200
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
	private ChallangeConnectSceneAbstract 丆且一东一世下一不; //Field offset: 0x238
	private bool 丘且且七丏丌与丑不; //Field offset: 0x240
	private 丟七世丄一世一丘上 丅丝丅丄丙丛不丘丛; //Field offset: 0x248
	private bool 丒专丏专与丏丄丑丈; //Field offset: 0x250
	private Action 丟一万下丘丙三丆七; //Field offset: 0x258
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
	private bool 丂三丄丈丟丐丘丟丝; //Field offset: 0x2A8
	private bool 丕丕世专上丌丒丞不; //Field offset: 0x2A9
	[SerializeField]
	private GameObject killerNameMainObject; //Field offset: 0x2B0
	private Player_move_c 丈丏丄丂丐丙丏不业; //Field offset: 0x2B8
	private Transform 丛万丂上七丗丗丄丌; //Field offset: 0x2C0
	private List<Player_move_c> 丌丐丐七丁不丕万丗; //Field offset: 0x2C8

	public bool 丅丒丐丆丝丅丘东上
	{
		 get { } //Length: 135
	}

	internal bool 万丑不丗与丅万丗与
	{
		internal get { } //Length: 8
	}

	internal static RespawnWindow 丑一三丏不丞上丅万
	{
		internal get { } //Length: 54
	}

	internal bool 丗上三丟丟丗世下丝
	{
		internal get { } //Length: 151
	}

	public bool 丕丕丒丙丒专一丟万
	{
		 get { } //Length: 35
	}

	internal static string 丞下丙万丂丆丅丁丐
	{
		internal get { } //Length: 44
	}

	internal Player_move_c 丟丗丙丏世七丞专业
	{
		internal get { } //Length: 8
	}

	public RespawnWindow() { }

	private void Awake() { }

	public void CloseRespawnWindow() { }

	public void CloseYouSureWindow() { }

	public bool get_isCanClose() { }

	public bool get_isShown() { }

	public void HandleBackPlayerButton() { }

	public void HandleNextPlayerButton() { }

	public void Hide(bool 丅万一上专七与与丗 = false) { }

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

	public void SetCanRespawnTime(float 丒与世丆且丄世丐丆) { }

	public void SetCurrentTime(float 丒与世丆且丄世丐丆) { }

	public void SetRespawnButtonActive(bool 丅丐丛丛丞丟万丆丕, bool 丘丞丈丐专且丟丗丙 = false) { }

	public void ShowWearPanel() { }

	private void Start() { }

	public void U_HandleUpgradePressed() { }

	public void U_LoadoutsClicked() { }

	private void Update() { }

	internal void 丂三丁丗丘丛与下丁(丄丌丄丁一东丅七东 丅丂上丝丐丌丑丂丆) { }

	private void 丂东丁专丗丟丕业丗(丄丌丄丁一东丅七东 丈上丅丘丘丂与丌丐) { }

	private void 七一丆不丅丁万丒东() { }

	internal Player_move_c 七世丆万丒世七丟丐() { }

	private void 七丟专丏丑业丐丂丈(Texture 世业丞丌丝丈丆丂丕) { }

	private void 丄下丒丗丏丄世世世() { }

	[CompilerGenerated]
	private void 丄丛丑丑丙业丑丝东() { }

	private void 丄丟与丒丛且丞不且() { }

	private void 丅丏丗三丕丘丆丁七() { }

	private void 三丞丁丞三七业丁丝(bool 丅丕丙丅丛世丞且一 = false) { }

	private void 下丈万丅世且丕丂七() { }

	private void 下业丞丄业丆丟丗丐(bool 三下丞业丗世丁丘业 = true) { }

	internal void 丌丏丂丑丏丗丛丌丙() { }

	internal static RespawnWindow 丌丗丆丌不丑丝世下() { }

	private void 丌丞与一业丗下丒七() { }

	private static void 不丏且不丞上东丏不(bool 丐丈丟且丒丒七丑丄) { }

	internal void 与不不丄专专丗丗丕(bool 专丙丏丒不三三三与) { }

	internal void 丏丙丛东丛丏丈丙丆() { }

	private void 丐丄三丛丙万东丞一() { }

	private void 丒丏不丝丄下上丏丆(bool 丅万一上专七与与丗) { }

	[CompilerGenerated]
	private void 专丕与丛丂且丌丂丏() { }

	internal void 专丙丂丛一丝三世上() { }

	internal void 丗丆东七不丛七丆一(bool 一丕丝且丌业丕不业) { }

	internal bool 丕丂丕丕丒一丂丁丈() { }

	private static Texture 业丄丈三丂业与丌丈(丄丌丄丁一东丅七东 丈上丅丘丘丂与丌丐) { }

	private void 业丄三与丒丙丛丈不() { }

	private void 业世丂上丟七下丗丄() { }

	internal void 业世七丟丁丗且丐丅(丄丌丄丁一东丅七东 丈上丅丘丘丂与丌丐) { }

	private void 丛丅丑丆三丈丁丁丈(bool 三丂丆丐丌丛东丆与) { }

	internal static string 丛丘丙东且三丑丅丟() { }

	private void 东且丏丛丞丁丕丏业(丄丌丄丁一东丅七东 丈上丅丘丘丂与丌丐, bool 三下丞业丗世丁丘业 = true) { }

	private void 东丕丗丌七七丆与丁(int 下丁专七丏东不世世) { }

	internal bool 丝与与东丌丑丅丝丘() { }

	internal void 丝丝丂丌丒三上丝专() { }

	private void 丞丗下世专三丞不丌() { }

	private void 丟丏丞丈东丗丕专丝() { }

	private void 丟世丂丒不丘上丟万(bool 三丂丆丐丌丛东丆与, bool 丗不丑一东丙且丅丟) { }

}
