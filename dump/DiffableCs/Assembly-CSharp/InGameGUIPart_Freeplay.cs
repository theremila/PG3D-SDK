//Type is in global namespace

public class InGameGUIPart_Freeplay : InGameGUIPartContainer
{
	private const string 业丌丞东丞世上丝丈; //Field offset: 0x0
	private const string 业丟一三丞不丆丝丝; //Field offset: 0x0
	private const string 专业三丏丂丟丟丄丘; //Field offset: 0x0
	private const string 万丝且丛丛专七东丞; //Field offset: 0x0
	private const string 上丙丑世且丌下东不; //Field offset: 0x0
	private const string 丏丑一丂世丑丗世万; //Field offset: 0x0
	private const string 丌下世丙七丗丑丛丞; //Field offset: 0x0
	private const string 丟且与三下丏丝丝丌; //Field offset: 0x0
	private const string 与一丝专丏上丁丛丌; //Field offset: 0x0
	private const string 业业丏上丝丁丗丌丕; //Field offset: 0x0
	private const string 丆丘丟与丑一丆不丏; //Field offset: 0x0
	private const string 丐丙丞丂与三丁丗丁; //Field offset: 0x0
	private const string 丁与且丝且与业与丐; //Field offset: 0x0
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
	private bool 不专丗上七丅专七上; //Field offset: 0x188
	private bool 与七丛七丈丅丐且丄; //Field offset: 0x189
	private bool 丆丏与与丈东丅丂丕; //Field offset: 0x18A
	private Boolean[] 丘且丝丙丌七且丂丞; //Field offset: 0x190
	private int 专丞上丈业丈世丄丏; //Field offset: 0x198
	private int 丒七丐丟业专丗与丐; //Field offset: 0x19C
	private int 丝丆丌七丁七世丈丆; //Field offset: 0x1A0

	public InGameGUIPart_Freeplay() { }

	private void Awake() { }

	public bool CheckTapOnTaskPanelOrWidgets(Vector3 丁丂丆丗且丂丘东丁) { }

	private void LateUpdate() { }

	public void ShowAllSecretsMessage(bool 丝不丑三丑丟七且世) { }

	public void ShowCurrentSecretsMessage() { }

	public void ShowMapLegend(bool 专丙丏丒不三三三与) { }

	public void ShowReward(int 下丁专七丏东不世世, int 丂丑上下丏丂业丒丝, int 丈丆丞与丅业业下与, int 业丄丁三上丙业丄丕, bool 业三丄一业东丘丆丏, bool 世专丁世丝不丆丄丗, bool 丟丈东丘世丗丆丅丕) { }

	private void Start() { }

	private void Update() { }

	internal void 丂万且下丈万丅专丕(string 丘业丑丕丕丅丙与不) { }

	private void 七丅丂丟上丁丟丌业(string 丐丏且七丒三丑东上, string 丄丏丕东丙下业下丆, string 七丒世丏丌丘丅丘丟) { }

	private void 丄七丑丒七世东丁丞(int 下丁专七丏东不世世) { }

	internal void 三丄丅丞丞丐丗且专() { }

	private void 下丞丝且丞丏专丆与() { }

	private void 丐专与丙丑不与丕丕() { }

	private void 专丙万丌丂丑丕丒丝(bool 丙丅不丐丒一丏且丝, bool 丘丌三丟丛三业丟世) { }

	internal void 世丁专且专七上丆丁() { }

	internal void 东万三三丁丐世下丈() { }

}
