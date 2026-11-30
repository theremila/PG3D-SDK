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
	internal 丁不上丒丝丏东丈丅 丙丞与丐丟丐三不三; //Field offset: 0xF8
	public string killChatIcon; //Field offset: 0x100
	public 万专世七丙丅与丙丂 scoreEventOnKill; //Field offset: 0x108
	internal float 丛不丙世专世丄丒三; //Field offset: 0x10C
	internal float 且丗七丏七丞丅丌万; //Field offset: 0x110
	internal float 且丘且丘且丟丘丐丕; //Field offset: 0x114
	public String[] healthSpriteName; //Field offset: 0x118
	internal bool 丟丑丘且丒丟七丕且; //Field offset: 0x120
	private float 专丞丂下一丕丞丂丗; //Field offset: 0x124
	private float 一且东三七丂丞上且; //Field offset: 0x128
	private Texture 三丈丁丑丗丂丆丁丙; //Field offset: 0x130
	private Texture 丟丕丝丝丆丕丌与丅; //Field offset: 0x138
	internal Material 丘世丝七丆丞丞丗不; //Field offset: 0x140
	internal Material 丟丅丛丌不丙七丈与; //Field offset: 0x148
	internal Material 一丙七丗丐丄丌丏一; //Field offset: 0x150
	internal Shader 丐七专丙与丗东万丙; //Field offset: 0x158
	private int 丛丘七与东丐丂丂不; //Field offset: 0x160
	private int 丝丟业且三业丂丝丝; //Field offset: 0x164
	private int 丘丁丑丂丄丑万丈一; //Field offset: 0x168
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
	private bool 丂丘丌丛丌丅与丛丕; //Field offset: 0x18C
	private Player_move_c 万丑与上七丌丟丗丄; //Field offset: 0x190

	internal Player_move_c 丝丆丈丌丟丄丑下丌
	{
		internal get { } //Length: 8
		internal set { } //Length: 268
	}

	public PlayerMechBody() { }

	private void Awake() { }

	private void Update() { }

	private void 七丞丛业且一丄丗丗() { }

	internal void 丄东一丒不七丂丟丈() { }

	internal void 上世专世丗七世万丄(Shader 丛三丂一丄丕丙三丙, Color 与不丌七业丞下与丁) { }

	internal void 与七丟三七世世丟一() { }

	internal void 丏丙丆丘丞业一三丁() { }

	internal void 专丂七丈丞一丟丌万(Player_move_c 丞丟丟上七丗不下丐) { }

	internal void 丗上世丌三不丘丗丒(bool 丅丞下三丝丕万丙三, bool 丒丑专丂业丏下丏丂 = false) { }

	internal void 丕丏丑丈且丏丐且业() { }

	internal Player_move_c 世丂丛三不丞下七丁() { }

	private void 丙三业专不丘丅丁丕(Renderer 东丅上东丂业丝三丅, bool 上丟丅丅且丛丏东且) { }

	internal void 业七丐丑丘业丆丑丌() { }

	internal void 业丑三丄丐业丁丐一(Vector3 丐七丂且七丘丗丂七) { }

	private void 丝丏世丕丘丁且世丆() { }

}
