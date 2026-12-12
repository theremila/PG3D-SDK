//Type is in global namespace

public class MinigunController : MonoBehaviour
{
	private enum 丄丁丗丂与丟丄七丕 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	[Header("Gun settings")]
	[SerializeField]
	private Transform gunBone; //Field offset: 0x20
	[SerializeField]
	private Transform gunBoneDouble; //Field offset: 0x28
	[SerializeField]
	private bool invertRotation; //Field offset: 0x30
	[SerializeField]
	private bool invertRotationDouble; //Field offset: 0x31
	[SerializeField]
	private 丄丁丗丂与丟丄七丕 gunRotationAxis; //Field offset: 0x34
	[SerializeField]
	private bool rotateRight; //Field offset: 0x38
	[Header("Rotation settings")]
	[SerializeField]
	private float gunMaxRotationSpeed; //Field offset: 0x3C
	[SerializeField]
	private float gunSpinUpTime; //Field offset: 0x40
	[SerializeField]
	private float gunSpinDownTime; //Field offset: 0x44
	[SerializeField]
	private float beltRotationSpeed; //Field offset: 0x48
	[SerializeField]
	private Material beltMaterial; //Field offset: 0x50
	[Header("Sounds")]
	[SerializeField]
	private AudioClip startSpinUpAudioClip; //Field offset: 0x58
	[SerializeField]
	private AudioClip stopSpinUpAudioClip; //Field offset: 0x60
	[SerializeField]
	private AudioClip loopRotationAudioClip; //Field offset: 0x68
	[SerializeField]
	private float loopRotationSoundMinPitch; //Field offset: 0x70
	[SerializeField]
	private float loopRotationSoundMaxPitch; //Field offset: 0x74
	[SerializeField]
	private float loopRotationSoundFadeThresold; //Field offset: 0x78
	[Header("Instant Minigun")]
	[SerializeField]
	internal bool instantMinigun; //Field offset: 0x7C
	[SerializeField]
	private Single[] size; //Field offset: 0x80
	[SerializeField]
	private Transform[] gunBoneOthers; //Field offset: 0x88
	[SerializeField]
	private Boolean[] invertRotationOthers; //Field offset: 0x90
	private AudioSource 丑丈丛不不丒下不丞; //Field offset: 0x98
	private AudioSource 丘丝丅万丐与七丟丝; //Field offset: 0xA0
	private float 丕丄丑丝丒丌不东万; //Field offset: 0xA8
	private float 七丄丘且不丑丄丌一; //Field offset: 0xAC
	private int 丘一业丒丗丅下丙东; //Field offset: 0xB0
	private bool 万丄丆丟下丒丌三丝; //Field offset: 0xB4
	private WeaponSounds 丙丗丛丟丁万丕东世; //Field offset: 0xB8
	private float 丞七丌一与业丞且丌; //Field offset: 0xC0
	private float 丆业不一丗丏一不专; //Field offset: 0xC4
	internal float 丆不一下丈丞丅七丈; //Field offset: 0xC8
	private float 丗丒丒丘丛不丒业丄; //Field offset: 0xCC
	private bool 丈东丈下丐丕丘世上; //Field offset: 0xD0
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0xD1
	public int currentInstantShoot; //Field offset: 0xD4
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0xD8
	private bool 丁丏丂丘丁丝丁丗丕; //Field offset: 0xD9

	internal float 下丟下万丝下丘丈丏
	{
		internal get { } //Length: 309
	}

	internal bool 丒丑不丆丌丕丁丆丝
	{
		internal get { } //Length: 32
	}

	public MinigunController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 七丛东七丗丁世丐丌() { }

	internal bool 丅丆业专上丆丏丛丈() { }

	internal void 丅专与一丐七丏丒上() { }

	internal void 上丟丅丂上且丗丐丄() { }

	internal void 与丟丘且丐丙丆丏丗() { }

	internal void 丕丒丝丞与东下丏丕() { }

	internal void 丘丕与东丂丑丑丕万() { }

	internal float 业丈专专丁丑丈丒丙() { }

	private void 丝丄七一三三丑与七() { }

	private void 丝丄七一三三丑与七(Transform 且丏且七丑专三东丏, bool 七丘丑上一且丌世丘 = false) { }

}
