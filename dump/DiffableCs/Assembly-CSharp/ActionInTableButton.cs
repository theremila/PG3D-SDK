//Type is in global namespace

public sealed class ActionInTableButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject, Boolean> <>9__49_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丅丛且丟丛丒与上丘(GameObject frame, bool active) { }

	}

	[SerializeField]
	private GameObject plusButton; //Field offset: 0x20
	[SerializeField]
	private UIButton buttonScript; //Field offset: 0x28
	public LikeButtonHandler likeButton; //Field offset: 0x30
	public UILabel rankLabel; //Field offset: 0x38
	public GameObject check; //Field offset: 0x40
	public UILabel namesPlayers; //Field offset: 0x48
	public Vector3 defaultNameLabelPos; //Field offset: 0x50
	private int 世丕业东不丝专丒丄; //Field offset: 0x5C
	public UILabel scorePlayers; //Field offset: 0x60
	public UILabel countKillsPlayers; //Field offset: 0x68
	public UILabel countDeathPlayers; //Field offset: 0x70
	public UILabel placeLabel; //Field offset: 0x78
	private Vector3 丛专东世丞丝且且丒; //Field offset: 0x80
	private Vector3 且丄丄业丑丄一丄丑; //Field offset: 0x8C
	private Vector3 丛丙世丁丙三丗丒丄; //Field offset: 0x98
	public UILabel distanceScore; //Field offset: 0xA8
	public UILabel timeScore; //Field offset: 0xB0
	public UITexture clanTexture; //Field offset: 0xB8
	public string pixelbookID; //Field offset: 0xC0
	public string nickPlayer; //Field offset: 0xC8
	internal bool 丁万下不丑丑不丈丒; //Field offset: 0xD0
	[SerializeField]
	internal NetworkStartTableNGUIController networkStartTableNGUIController; //Field offset: 0xD8
	public bool isMine; //Field offset: 0xE0
	public GameObject isMineSprite; //Field offset: 0xE8
	public GameObject isTeammateSprite; //Field offset: 0xF0
	public GameObject playerDisconnected; //Field offset: 0xF8
	public GameObject oddPanel; //Field offset: 0x100
	[Header("Subscription indication")]
	public GameObject subscriptionBackground; //Field offset: 0x108
	public GameObject subscriptionLeftSide; //Field offset: 0x110
	public GameObject subscriptionRightSide; //Field offset: 0x118
	[Header("Tournament frame: 1st, 2nd, 3rd place")]
	public GameObject[] tournamentFrames; //Field offset: 0x120
	[SerializeField]
	private UITexture _avatarTexture; //Field offset: 0x128
	private readonly 丒丏三丑丒丐三万丛 丘丒丞一丅丆丕上世; //Field offset: 0x130
	[Space(10)]
	public MeshRenderer playerPreviewRenderer; //Field offset: 0x138
	public UITexture revengeCheckmark; //Field offset: 0x140
	public Material playerPreviewMaterial; //Field offset: 0x148
	public PixelLegendsTableAvatar playerPreviewState; //Field offset: 0x150
	public bool initialized; //Field offset: 0x158
	[SerializeField]
	private UIButton reportButton; //Field offset: 0x160
	private bool 丈上三不丄东丗丆与; //Field offset: 0x168
	private bool 下世丕上万丂世丘上; //Field offset: 0x169

	public ActionInTableButton() { }

	internal void OnClick() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void SetPlace(int 三三三丛丒丂丙丟丒) { }

	public void ShowPlaceAndPlus(bool 丞丟丟上七丗不下丐) { }

	private void Start() { }

	private void Update() { }

	public void UpdateAddState() { }

	public void UpdateState(bool 东丂下丁丕丆丄一丒, bool 不万丄东丘一专丐世 = false, bool 丌丄丕东万丅丗下世 = false, int 丝丑丞下丅世丞丛不 = 0, string 丌丗丝丝丒丁一丁丁 = "", string 丆丂丂七与丂专丈专 = "", string 三丛与丆丞一三东丐 = "", string 丄丒三丅一丏一丂丁 = "", int 丞不丟丛丁世业丒与 = 1, Texture 且丁丈丆丛丞世不丟 = null, string 业丟万一不丝世世丏 = "", bool 丁丐与东不丞丈丂东 = false, Texture 一丕万东丑东丁东世 = null, bool 丈且丌丆丙丛丗丆丘 = false, bool 丙专丆丑业东万七丛 = false, bool 业丁上丙丞专丞丄万 = false, 下东下东丌丆世一丄 丗下丌不下丌丞东丝 = 0, bool 丅丕丏丐丛不七下专 = false, bool 三丅业丈七丈丙下丂 = false, int 丞丞丏丟丈与丈世上 = 0) { }

	private void 一三丒上丌上丟三世(string 丞丘下三丗且七丄丏) { }

	private void 丅丐丟丙丄丒七业丅() { }

	private void 丈丂丗丙丆丘万下三() { }

	private void 丐丌丝下丕不丄一丙(Texture 一丕万东丑东丁东世) { }

	private bool 丒上且业万丒东丌丟() { }

	private void 丗下丐下丗与东丏七(bool 三丅业丈七丈丙下丂, int 丝丑丞下丅世丞丛不) { }

}
