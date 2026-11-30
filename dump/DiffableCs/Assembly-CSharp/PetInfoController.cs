//Type is in global namespace

public class PetInfoController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__104_1; //Field offset: 0x8
		public static Action<GameLoopSpriteOnButton> <>9__113_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丏丐丆丌丘丞丆丂丒() { }

		internal void 丛与下丟专丛丅下东(GameLoopSpriteOnButton x) { }

	}

	[CompilerGenerated]
	private sealed class 丆丅丅专丟七丙万丞
	{
		public Color frameSpritesColor; //Field offset: 0x10

		public 丆丅丅专丟七丙万丞() { }

		internal void 一业丘丗丕丝不丌丞(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 下且丏丘一与丂不丕
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public Action<Boolean> onBuyCraftDetailsWindowVisibilityStateChanged; //Field offset: 0x18

		public 下且丏丘一与丂不丕() { }

		internal void 丐丄专丛上丐丟丅丑(bool state) { }

	}

	[CompilerGenerated]
	private sealed class 丟丒与下丛丑丅丌下
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public 七丈丂专丐丒丄专东 price; //Field offset: 0x18

		public 丟丒与下丛丑丅丌下() { }

		internal void 丟丄丛丗丗丅丆不一() { }

	}

	[CompilerGenerated]
	private static PetInfoController <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x0
	private const string 不业丕世丑三东丞丟; //Field offset: 0x0
	private const string 丟七丅丅丆七一丑世; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丝丗丂一一丌不丐下; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丙丈丐丘丒丒万丟丘; //Field offset: 0x10
	[CompilerGenerated]
	private Action 专丙丌业万丑丐丑七; //Field offset: 0x20
	[SerializeField]
	private GameObject _infoPanel; //Field offset: 0x28
	[SerializeField]
	private GameObject _touchBlockerPanel; //Field offset: 0x30
	[Header("Buttons")]
	public ButtonHandler renameButton; //Field offset: 0x38
	public ButtonHandler equipButton; //Field offset: 0x40
	public ButtonHandler unequipButton; //Field offset: 0x48
	public ButtonHandler upgradeButton; //Field offset: 0x50
	public ButtonHandler reEqipButton; //Field offset: 0x58
	public GameObject lockedUpgradeButton; //Field offset: 0x60
	public GameObject needLevel; //Field offset: 0x68
	public UILabel needLevelLabel; //Field offset: 0x70
	[Header("Informational objects")]
	[SerializeField]
	private GameObject upgradeArrows; //Field offset: 0x78
	[Header("For price")]
	[SerializeField]
	private PriceContainer priceContainer; //Field offset: 0x80
	[Header("For pet model")]
	public CharacterViewRotator petRotator; //Field offset: 0x88
	public AnimationCoroutineRunner petProfileAnimationRunner; //Field offset: 0x90
	[SerializeField]
	private Transform _modelPoint; //Field offset: 0x98
	[SerializeField]
	private GameObject upgradeParticles; //Field offset: 0xA0
	public Camera petCamera; //Field offset: 0xA8
	[Header("Pet param labels")]
	[SerializeField]
	private UILabel attackValueLabel; //Field offset: 0xB0
	[SerializeField]
	private UILabel healthValueLabel; //Field offset: 0xB8
	[SerializeField]
	private UILabel speedValueLabel; //Field offset: 0xC0
	[SerializeField]
	private UILabel respawnValueLabel; //Field offset: 0xC8
	[SerializeField]
	private List<UILabel> levelValueLabel; //Field offset: 0xD0
	[SerializeField]
	private UILabel currentUpgradeLabel; //Field offset: 0xD8
	[SerializeField]
	private UILabel rarityLabel; //Field offset: 0xE0
	[SerializeField]
	private UILabel nameLabel; //Field offset: 0xE8
	[SerializeField]
	private UILabel upgradeCountLabel; //Field offset: 0xF0
	[SerializeField]
	private UILabel notEnoughCards; //Field offset: 0xF8
	[Header("Special params")]
	[SerializeField]
	private UITable specialParamsTable; //Field offset: 0x100
	[SerializeField]
	private List<UILabel> specialParams; //Field offset: 0x108
	[SerializeField]
	private List<UISprite> specialParamsSprites; //Field offset: 0x110
	[SerializeField]
	private GameObject upgradeProgressBar; //Field offset: 0x118
	[SerializeField]
	private UILabel upgradePointsLabel; //Field offset: 0x120
	[SerializeField]
	[Space(10)]
	private List<UISprite> frames; //Field offset: 0x128
	[Header("Buy cards section")]
	[SerializeField]
	private GameObject _buyCardsBody; //Field offset: 0x130
	[SerializeField]
	private UILabel _cardsLabel; //Field offset: 0x138
	[SerializeField]
	private UISprite _gearSprite; //Field offset: 0x140
	[SerializeField]
	private GameObject _renameButtonHolder; //Field offset: 0x148
	[Header("Navigation Buttons")]
	[SerializeField]
	private GameObject goToGatchaButton; //Field offset: 0x150
	[SerializeField]
	private GameObject goToChestsEventButton; //Field offset: 0x158
	[SerializeField]
	private UIButton freeBattlePassButton; //Field offset: 0x160
	[SerializeField]
	private UIButton paidBattlePassButton; //Field offset: 0x168
	[SerializeField]
	private GameObject goToArmory; //Field offset: 0x170
	[Header("Modes params")]
	[SerializeField]
	private GameObject _simpleBGContainer; //Field offset: 0x178
	[SerializeField]
	private float _simpleInfoPanelY; //Field offset: 0x180
	[SerializeField]
	private float _simplePetModelY; //Field offset: 0x184
	[SerializeField]
	private GameObject _battlePassBGContainer; //Field offset: 0x188
	[SerializeField]
	private float _battlePassInfoPanelY; //Field offset: 0x190
	[SerializeField]
	private float _battlePassPetModelY; //Field offset: 0x194
	[Header("Efficiency bar")]
	[SerializeField]
	private EfficiencyBar _efficiencyBar; //Field offset: 0x198
	private GameObject 丘一丙丙丐下不丘丌; //Field offset: 0x1A0
	private bool 上丈且丅丕七丐三一; //Field offset: 0x1A8
	private PetInfo 丟丘丗丛丈东丐上且; //Field offset: 0x1B0
	private GameObject 丝丛业丄不丝下丌世; //Field offset: 0x1B8
	private AudioClip 上下丌三丞丒业丗丏; //Field offset: 0x1C0
	private bool 与丗丕三上丕与丂上; //Field offset: 0x1C8
	private string 一三丐且万业世东丘; //Field offset: 0x1D0
	private bool 丑丗丌丌且丄丙丛丗; //Field offset: 0x1D8
	private IDisposable 上与不一三丐上丆丟; //Field offset: 0x1E0
	private string 丂一下丝丅与三丆不; //Field offset: 0x1E8
	private AudioSource 丛丅丙丕丄三丗万丈; //Field offset: 0x1F0

	internal event Action 专丙丌业万丑丐丑七
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action 丙丈丐丘丒丒万丟丘
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static event Action 丝丗丂一一丌不丐下
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	private string 丌丌且丌且丅丘下丛
	{
		private get { } //Length: 72
	}

	public bool 不丙万丗丂三万东丄
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public private static PetInfoController 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public GameObject 丞丄丈东万丆丌丟业
	{
		 get { } //Length: 8
	}

	public PetInfoController() { }

	private void Awake() { }

	public void Close() { }

	public void DeleteModel() { }

	public void DestroyWindow() { }

	public void EnablePetCamera() { }

	public GameObject get_buyCardsBody() { }

	[CompilerGenerated]
	public static PetInfoController get_Instance() { }

	public bool get_WasCreated() { }

	public void Handle_Pet_UpgradeClicked() { }

	public void HandleEquipClicked() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void PlayTapAnimation() { }

	public void set_WasCreated(bool 丞丟丟上七丗不下丐) { }

	public void Show(string 丘且万东丕丏丑三丁, 一丄一丕丏丙且七丝 丟丑丕丌三丈丑三上 = 0, bool 专三丑丄一丁丐下丂 = true, int 万丆不丘丄丒三不丆 = -1, bool 丅丅丂专丂丕丂专东 = true) { }

	public void U_BuyCards() { }

	public void U_HandleGoToBattlePass() { }

	public void U_HandleGoToChestsEvent() { }

	public void U_HandleGoToGatcha() { }

	public void UI_Move() { }

	public void UpdateState() { }

	private void 丁下丈丕丐一下丁七() { }

	private void 丂下丘丏丛丕七上丙() { }

	private void 丂与世丘丈丒三丐丂() { }

	[CompilerGenerated]
	private void 七丆丞三丛与丕上丒() { }

	[CompilerGenerated]
	internal static void 丄丙丝上丛专丐丒一(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丄业丒丑丏三丛三丑(Action 丞丟丟上七丗不下丐) { }

	private string 丅业丙丐下丝丟且丘() { }

	private void 丆七一丏丒且下丁丁() { }

	private void 丆万丈丅且丑下世且() { }

	[CompilerGenerated]
	internal void 丈丌不丟丘世丌东丝(Action 丞丟丟上七丗不下丐) { }

	private void 丈丌丝东专丐丅丗上() { }

	private void 丈丙丆丕丌丈东丕丗(bool 丅丅丂专丂丕丂专东 = true) { }

	private int 下丗丑丄丈一下丁丄() { }

	[CompilerGenerated]
	internal static void 丌业丁三丕丆上下丘(Action 丞丟丟上七丗不下丐) { }

	private void 丐一一丞丅一东丑下(bool 丅丅丂专丂丕丂专东 = true) { }

	[CompilerGenerated]
	private void 丐丁业丛业丘丈七丕(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 丐丒丆丘世三丘下丆(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 丑丄且丒丙丞丐丂东(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 丒丙丈丘丞与丑与东(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(PetInfoController 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 且丅丆丑丙丕不不丁(Action 丞丟丟上七丗不下丐) { }

	private void 且丒上三且且丁丛丄() { }

	private void 且且一丕丞丄不丛丒() { }

	private GameObject 业丅且万丝丌业丁七() { }

	[CompilerGenerated]
	private void 业丛业丞丌与丘丂丒(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	internal static void 丞丌上七三下丝丄一(Action 丞丟丟上七丗不下丐) { }

	private void 丟丌丟丂丟丁丆与丕() { }

	private void 丟丏丅且丒上丑不丒(string 丅丛丈丐丛丌丄丌丘, Action 丙下丝丒丌下丛七丌 = null) { }

}
