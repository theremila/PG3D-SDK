//Type is in global namespace

public class InGameGUIPart_Freeplay : InGameGUIPartContainer
{
	private const string 上丄丞丑丟上业丝丏; //Field offset: 0x0
	private const string 丆一专七东丙下丆丘; //Field offset: 0x0
	private const string 下丂专与丙且丆与丌; //Field offset: 0x0
	private const string 三与七与丙万七上世; //Field offset: 0x0
	private const string 丅丌世世东丄丛七丝; //Field offset: 0x0
	private const string 世丞丁丈专丕一丛丁; //Field offset: 0x0
	private const string 丗七丄丘丂丒丝专三; //Field offset: 0x0
	private const string 专丛三丟丗丑一专上; //Field offset: 0x0
	private const string 丟三丑一与不丌丛世; //Field offset: 0x0
	private const string 丏丏丆丈丕丒丘东专; //Field offset: 0x0
	private const string 一世丆三丁七丆专一; //Field offset: 0x0
	private const string 世下丆上丒丞丛万丁; //Field offset: 0x0
	private const string 丕不万七丑三丕且下; //Field offset: 0x0
	public MiniMapController miniMap; //Field offset: 0x28
	[SerializeField]
	internal SquadNotifications SquadNotifications; //Field offset: 0x30
	public UILabel secretsCountLabel; //Field offset: 0x38
	public UILabel playerCountLabel; //Field offset: 0x40
	[Header("Награды")]
	public PlayGadgetSFX rewardsContainerSFX; //Field offset: 0x48
	public GameObject rewards; //Field offset: 0x50
	public WidgetLayout rewardsLayout; //Field offset: 0x58
	public UILabel placeReward; //Field offset: 0x60
	public UILabel goldReward; //Field offset: 0x68
	public UILabel expReward; //Field offset: 0x70
	public GameObject expRewardObject; //Field offset: 0x78
	public GameObject nonPrivateContainerObject; //Field offset: 0x80
	public UILabel keysReward; //Field offset: 0x88
	public UILabel messageReward; //Field offset: 0x90
	public UILabel doubledRewardMessage; //Field offset: 0x98
	public UILabel bestPlayerNameLabel; //Field offset: 0xA0
	public UILabel headerLabel; //Field offset: 0xA8
	public UITexture leftStarTexture; //Field offset: 0xB0
	public UITexture rightStarTexture; //Field offset: 0xB8
	public UISprite placeBaseColor; //Field offset: 0xC0
	public UISprite placeGradiColor; //Field offset: 0xC8
	[Header("Map legend")]
	[SerializeField]
	private GameObject mapLegend; //Field offset: 0xD0
	public UIGrid mapLegendLeftGrid; //Field offset: 0xD8
	public GameObject mapLegendSecrets; //Field offset: 0xE0
	[SerializeField]
	private UIGrid mapLegendRightGrid; //Field offset: 0xE8
	[SerializeField]
	private GameObject mapLegendMe; //Field offset: 0xF0
	[SerializeField]
	private GameObject mapLegendSquadMate; //Field offset: 0xF8
	[SerializeField]
	private GameObject mapLegendMyCar; //Field offset: 0x100
	[SerializeField]
	private GameObject mapLegendSquadCar; //Field offset: 0x108
	[SerializeField]
	private GameObject mapLegendPlayer; //Field offset: 0x110
	public AudioClip bestPlayerSound; //Field offset: 0x118
	public AudioClip rewardSound; //Field offset: 0x120
	public AudioClip noRewardSound; //Field offset: 0x128
	public FreePlayTasksViewWindow tasksViewWindow; //Field offset: 0x130
	public SquadUi squadUi; //Field offset: 0x138
	public GameObject taskAlertUpdate; //Field offset: 0x140
	[SerializeField]
	private GameObject vehicleTipHolder; //Field offset: 0x148
	[SerializeField]
	private UILabel vehicleTipHolderLabel; //Field offset: 0x150
	[SerializeField]
	private GameObject allSecretsHolder; //Field offset: 0x158
	[SerializeField]
	private GameObject allSecretsHolderGems; //Field offset: 0x160
	[SerializeField]
	private GameObject foundSecretHolder; //Field offset: 0x168
	[SerializeField]
	private GameObject disappearHolder; //Field offset: 0x170
	public ShoppingBanner shoppingBanner; //Field offset: 0x178
	public TransportReplaceConfirmPanel transportReplaceConfirmPanel; //Field offset: 0x180
	private bool 七丌丛丁丕七业丄专; //Field offset: 0x188
	private bool 丛丒丌丂丘丒丁丈丕; //Field offset: 0x189
	private bool 东丗丄丆丒丒丆专上; //Field offset: 0x18A
	private Boolean[] 丈丙一丞万且世一丞; //Field offset: 0x190
	private int 且丄且丙不专丗丁丒; //Field offset: 0x198
	private int 专上丟一丗丆丟丕丐; //Field offset: 0x19C
	private int 与丆下丄丒丝丙丐丟; //Field offset: 0x1A0

	public InGameGUIPart_Freeplay() { }

	private void Awake() { }

	public bool CheckTapOnTaskPanelOrWidgets(Vector3 丛丌丕不丟丛丙万七) { }

	private void LateUpdate() { }

	public void ShowAllSecretsMessage(bool 丁一且丅东上丏丅丄) { }

	public void ShowCurrentSecretsMessage() { }

	public void ShowMapLegend(bool 且三丆丈丙丏东丏业) { }

	public void ShowReward(int 三三三丛丒丂丙丟丒, int 丙专丝丕丟上一丟丌, int 丒不丅业丐丂不丘万, int 丏一丙丟丐丛不丌丝, bool 丘丞世丗且丘业七业, bool 与丂丁七世丟与丘丁, bool 丏丛下丂七丂丑世丄) { }

	private void Start() { }

	private void Update() { }

	internal void 丂丈七丆专丛丕丟丌() { }

	private void 七业丟丄丘一东下丅(int 三三三丛丒丂丙丟丒) { }

	internal void 三丛下上丝与丆丂下() { }

	private void 不丒丆丅丁三一丐丕() { }

	internal void 丏丄丒世下丗丂且丅() { }

	internal void 丘一丏丝万丕丞丛丄(string 三上上丒东丘丝一丅) { }

	private void 丘丕丟丗丏丏下丈丈(bool 丘下丗丞丛丝丛丁丁, bool 丞丐丆丕与丏丕东三) { }

	private void 丙丘丑丞上专丈丅东() { }

	private void 丝下丅丞丅七丝世专(string 丛丘七丏丐丘丞丘丗, string 丂丆业丟三丏且七三, string 丗丕丈丂与三万下丕) { }

}
