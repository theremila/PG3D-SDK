//Type is in global namespace

public class MinigunController : MonoBehaviour
{
	private enum 丆七丞专丒下丟丅丛 : int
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
	private 丆七丞专丒下丟丅丛 gunRotationAxis; //Field offset: 0x34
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
	private AudioSource 丅东丒上丈丝丁万丈; //Field offset: 0x98
	private AudioSource 三丆不丌丈丂丁且三; //Field offset: 0xA0
	private float 丆东世丌一丒丛丟丄; //Field offset: 0xA8
	private float 丒丗上七丏丅丄丌丛; //Field offset: 0xAC
	private int 丕丆不丕业不丙丒丒; //Field offset: 0xB0
	private bool 丐世丟丛丁丒三丑东; //Field offset: 0xB4
	private WeaponSounds 丞丙丕丁丄丄丛丅丐; //Field offset: 0xB8
	private float 与丑与丕丟丅专三万; //Field offset: 0xC0
	private float 丁七七一丌万东丈东; //Field offset: 0xC4
	internal float 上丗丁不丂丘世下丛; //Field offset: 0xC8
	private float 丒七七丏与丅下一丐; //Field offset: 0xCC
	private bool 丞丌世丌业不丞专丂; //Field offset: 0xD0
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0xD1
	public int currentInstantShoot; //Field offset: 0xD4
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0xD8
	private bool 丟不丗丏丟丅丄万世; //Field offset: 0xD9

	internal bool 丒丆东丏下丝丙丝丐
	{
		internal get { } //Length: 32
	}

	internal float 丛一与丌丞丂业丌万
	{
		internal get { } //Length: 309
	}

	public MinigunController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 一世专丏丕万丕专丝() { }

	internal void 丁世丟丟丁丙七东世() { }

	internal void 丄丛东丏丏三丁一与() { }

	internal void 丅一与丑丆七上世丕() { }

	internal bool 丅丟丝丐七七丐丌七() { }

	internal void 丈三丏丆丄丂七万丝() { }

	private void 且丆丕上丕七丈业丆() { }

	private void 且丆丕上丕七丈业丆(Transform 专一丝下丂一东丐丁, bool 一丒不且不丟七丐丗 = false) { }

	internal void 世业七下且丂东丐丛() { }

	internal float 丘丆丞与丅丌丙丄丒() { }

}
