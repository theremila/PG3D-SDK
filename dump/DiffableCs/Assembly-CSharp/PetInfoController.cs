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

		internal void 一丄丐且与丝七丒丙(GameLoopSpriteOnButton x) { }

		internal void 一东丂丟丞业与丆丁() { }

	}

	[CompilerGenerated]
	private sealed class 丒与丏丛丆下万丐丟
	{
		public Color frameSpritesColor; //Field offset: 0x10

		public 丒与丏丛丆下万丐丟() { }

		internal void 业上丞上专丁丑专丄(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 丒丗三万与丘丑专丌
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public 丘丒七万丁丅下且丆 price; //Field offset: 0x18

		public 丒丗三万与丘丑专丌() { }

		internal void 丈丌业丌丁丕且丑丝() { }

	}

	[CompilerGenerated]
	private sealed class 丗东三三丁丙丒专丏
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public Action<Boolean> onBuyCraftDetailsWindowVisibilityStateChanged; //Field offset: 0x18

		public 丗东三三丁丙丒专丏() { }

		internal void 丕丛七丕一丞丝专丞(bool state) { }

	}

	[CompilerGenerated]
	private static PetInfoController <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x0
	private const string 丝七七且且七丄上丆; //Field offset: 0x0
	private const string 丌丕丒三万丅业丝专; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丝三丂丐丝丝丅丝丙; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 不万业丂万与上丑丂; //Field offset: 0x10
	[CompilerGenerated]
	private Action 丕与下丏丛丛丆一丁; //Field offset: 0x20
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
	private GameObject 丞丗三且七丟丕丒丝; //Field offset: 0x1A0
	private bool 丘一业丛丟丛东万三; //Field offset: 0x1A8
	private PetInfo 业丑下丘不丑丆七丞; //Field offset: 0x1B0
	private GameObject 丈丕三一丑世丙丝业; //Field offset: 0x1B8
	private AudioClip 不七与丑丈丁丈丈不; //Field offset: 0x1C0
	private bool 三东丙七丘丅丐丝业; //Field offset: 0x1C8
	private string 万与丌不上上丗丟业; //Field offset: 0x1D0
	private bool 丁丝且丝丈丄世丕丄; //Field offset: 0x1D8
	private IDisposable 丗业且东东丆丒七丅; //Field offset: 0x1E0
	private string 丟丏且丝世不一上不; //Field offset: 0x1E8
	private AudioSource 丘东万丙上业东丘丗; //Field offset: 0x1F0

	internal static event Action 不万业丂万与上丑丂
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal event Action 丕与下丏丛丛丆一丁
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action 丝三丂丐丝丝丅丝丙
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	private string 下丐七丕丄不丒与业
	{
		private get { } //Length: 72
	}

	public private static PetInfoController 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public GameObject 世一丆丛丘七丏丐丙
	{
		 get { } //Length: 8
	}

	public bool 丟丐丝丒专一与万下
	{
		 get { } //Length: 8
		 set { } //Length: 7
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

	public void set_WasCreated(bool 丞丟丙丅下万丒丙七) { }

	public void Show(string 丒专一丗万丈丗不东, 丞丕丄丟丈丞丁丕丑 丅丘丟丆丑丈丝丟丞 = 0, bool 不丏不丝丁世三与七 = true, int 东世三万丁丆不丐丞 = -1, bool 丈丁下丘丂东丆三业 = true) { }

	public void U_BuyCards() { }

	public void U_HandleGoToBattlePass() { }

	public void U_HandleGoToChestsEvent() { }

	public void U_HandleGoToGatcha() { }

	public void UI_Move() { }

	public void UpdateState() { }

	private void 一丅丞三丄丁万丁丗() { }

	private string 丁丙丞丝世七丂丁丒() { }

	[CompilerGenerated]
	private void 丅丑且丝一丆专一丐(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private int 丈七丒丒专丌丒上丛() { }

	private void 丈丞丆世丅丄专丝丑() { }

	[CompilerGenerated]
	private void 三丝丝丛丕且丂万丁(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丌丂丙且丄与万东丈() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(PetInfoController 丞丟丙丅下万丒丙七) { }

	private void 丌业与东与下业丒丑(string 丅东东万丄三丝丌丞, Action 一丝丙一丅三不丒丞 = null) { }

	private void 与丁丅业丆丗三一丑() { }

	[CompilerGenerated]
	internal void 与丌下丌丟丂七丑一(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丐丕丝丗上七三丏丅(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丑七丕丗丟三不丝专(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丒上丑三丏丒丈业丞() { }

	private void 丒专丂丐丘业丞丏丄() { }

	[CompilerGenerated]
	internal static void 专丝丟丌一丟一丞丑(Action 丞丟丙丅下万丒丙七) { }

	private void 丗丅一丕且丐丘世丕(bool 丈丁下丘丂东丆三业 = true) { }

	[CompilerGenerated]
	private void 丗丅丅丕上丈丗丟世(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	internal void 且丙三世丅七丙丙丁(Action 丞丟丙丅下万丒丙七) { }

	private void 丕万世丒丙万丙与丙() { }

	private void 丘一丏丛一丂丌丏上(bool 丈丁下丘丂东丆三业 = true) { }

	[CompilerGenerated]
	internal static void 丘下丌丕丅丅丘丁丅(Action 丞丟丙丅下万丒丙七) { }

	private void 丘丕丗丄丂丞丌丙三() { }

	private GameObject 丙七丁丑三专丟且丈() { }

	private void 丙世丆丗丐业世专下() { }

	[CompilerGenerated]
	private void 丙世丝丆丟丞丟丈丐(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 东一业下丕丟与丙丁(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 东不丐专丒万专丄丗() { }

}
