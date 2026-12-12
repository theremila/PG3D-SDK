//Type is in global namespace

public class PlayerMechBody : MonoBehaviour
{
	public AudioClip activationSound; //Field offset: 0x20
	public AudioClip stepSound; //Field offset: 0x28
	public AudioClip shootSound; //Field offset: 0x30
	public Transform tpsCamPivot; //Field offset: 0x38
	public Transform tpsCamVisualPivot; //Field offset: 0x40
	public Vector3 cameraPosition; //Field offset: 0x48
	public Vector3 gunCameraPosition; //Field offset: 0x54
	public float gunCameraFieldOfView; //Field offset: 0x60
	[Header("Настройки коллайдера")]
	[SerializeField]
	internal float bodyColliderHeight; //Field offset: 0x64
	[SerializeField]
	internal Vector3 bodyColliderCenter; //Field offset: 0x68
	[SerializeField]
	internal float bodyColliderRadius; //Field offset: 0x74
	[SerializeField]
	internal float characterControllerRadius; //Field offset: 0x78
	public Transform headColliderPivot; //Field offset: 0x80
	[Header("Конец настроек коллайдера")]
	public AudioSource explosionSound; //Field offset: 0x88
	public GameObject activationEffect; //Field offset: 0x90
	public GameObject explosionEffect; //Field offset: 0x98
	[SerializeField]
	internal float nickLabelYPoision; //Field offset: 0xA0
	public GameObject jetpackObject; //Field offset: 0xA8
	public GameObject body; //Field offset: 0xB0
	public GameObject gun; //Field offset: 0xB8
	public GameObject point; //Field offset: 0xC0
	public Renderer bodyRenderer; //Field offset: 0xC8
	public Renderer handsRenderer; //Field offset: 0xD0
	public Renderer gunRenderer; //Field offset: 0xD8
	public Animation bodyAnimation; //Field offset: 0xE0
	public Animation gunAnimation; //Field offset: 0xE8
	public WeaponSounds weapon; //Field offset: 0xF0
	internal 三东不丁丟丛专一丝 丗丒丄一万丐与丁丗; //Field offset: 0xF8
	public string killChatIcon; //Field offset: 0x100
	public 丄丒丙不丞丁丆丅丗 scoreEventOnKill; //Field offset: 0x108
	internal float 丑丐丏七丗丗丝丈一; //Field offset: 0x10C
	internal float 丒与丕丟丙丞丞丟丟; //Field offset: 0x110
	internal float 与下东丝万七丕上丘; //Field offset: 0x114
	public String[] healthSpriteName; //Field offset: 0x118
	internal bool 东东丅丗丝丆丗三丆; //Field offset: 0x120
	private float 丅丕丆丗丛丒丙丒上; //Field offset: 0x124
	private float 丅丌世丂专丞丏丞丙; //Field offset: 0x128
	private Texture 丕上丝万不东丂丟三; //Field offset: 0x130
	private Texture 万丄丐丏丈丆与专丅; //Field offset: 0x138
	internal Material 丗丟与丝丟丞丛丒上; //Field offset: 0x140
	internal Material 丛专丘丝业丒与丁丐; //Field offset: 0x148
	internal Material 三丕下丅专丒丅一丈; //Field offset: 0x150
	internal Shader 丘一丆三丛东且专丙; //Field offset: 0x158
	private int 丐丌上丒丏七下丙丒; //Field offset: 0x160
	private int 上丅丁下丄丄不东丗; //Field offset: 0x164
	private int 业丛三与丕丁丁三丗; //Field offset: 0x168
	[SerializeField]
	private BotHpIndicator _mechHpIndicator; //Field offset: 0x170
	public GadgetArmsRotator armsRotator; //Field offset: 0x178
	[Header("Модификаторы для монстра")]
	[SerializeField]
	internal float jumpModifier; //Field offset: 0x180
	[SerializeField]
	internal float slowdownWhenShootModifier; //Field offset: 0x184
	[SerializeField]
	internal float slowdownTimeWhenShoot; //Field offset: 0x188
	private bool 且业世丑丂丄且东丕; //Field offset: 0x18C
	private Player_move_c 丆丁丅丕业丄丝丆丛; //Field offset: 0x190

	internal Player_move_c 一丐丈世丐世丙丙一
	{
		internal get { } //Length: 8
		internal set { } //Length: 268
	}

	public PlayerMechBody() { }

	private void Awake() { }

	private void Update() { }

	internal void 丁一万丑丑丛丅一丁(Shader 万专丝丌丙东丅专丌, Color 与丅丝丒一三丕世丙) { }

	internal void 丄丂与七上业丁业与(Player_move_c 丞丟丙丅下万丒丙七) { }

	internal Player_move_c 丆丟丄丟丂丄万不专() { }

	internal void 万专丙业丁丆七丕丌() { }

	internal void 上业丈东七丆丕丙不() { }

	private void 与三业与七业与丑丅() { }

	private void 丗上丝丁七东丈丗丕(Renderer 业丞丂东专三七丘丒, bool 丛万丂丅七万丞丄上) { }

	internal void 且一丆丌世不丝丌东() { }

	internal void 丕专丅丈下丏丌丞丛() { }

	internal void 世丁丏世不不与丙下(Vector3 丄丂丂丅丅丁上世业) { }

	internal void 丘三丂丟丟业丄不丒() { }

	internal void 业丆丗丐丕丏七丞丏(bool 世丗丏丂七丂一丟世, bool 丄丆一丗且丕丟丟下 = false) { }

	private void 丛丝丁丄丁丗东丂丙() { }

}
