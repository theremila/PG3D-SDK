//Type is in global namespace

public class DeadRagdollController : MonoBehaviour
{
	internal enum 丗丏丆东丛丘丅丌专 : int
	{
		none = 0,
		burn = 1,
		laser = 2,
		normal = 3,
		melt = 4,
		stone = 5,
		blackGunk = 6,
		cartoon = 7,
		meltRed = 8,
		hypno = 9,
		pixelStorm = 10,
	}

	private static string 上丏万丑三上东丕丆; //Field offset: 0x0
	private static string 业丁七丒丂东丛丘丅; //Field offset: 0x8
	private static string 丆丑丑丏丐业且丙丑; //Field offset: 0x10
	private static string 丛上丈且丐丑世上丈; //Field offset: 0x18
	[SerializeField]
	private float impulseMultiplier; //Field offset: 0x20
	[SerializeField]
	private float stoneImpulseMultiplier; //Field offset: 0x24
	[SerializeField]
	private float WaitTimeBeforeDissolve; //Field offset: 0x28
	[SerializeField]
	private float WaitTimeBeforeStone; //Field offset: 0x2C
	[SerializeField]
	private float DissolveTime; //Field offset: 0x30
	[SerializeField]
	private SkinnedMeshRenderer SkinnedRenderer; //Field offset: 0x38
	[SerializeField]
	private Rigidbody RootRigidbody; //Field offset: 0x40
	[SerializeField]
	private Rigidbody[] Rigidbodies; //Field offset: 0x48
	[SerializeField]
	private Rigidbody[] RigidbodiesForStone; //Field offset: 0x50
	[SerializeField]
	private Texture ExplosionDeadTexture; //Field offset: 0x58
	[SerializeField]
	private Texture StoneDeadTexture; //Field offset: 0x60
	[SerializeField]
	private Texture BlackGunkDeadTexture; //Field offset: 0x68
	[SerializeField]
	private Texture DissolveTex; //Field offset: 0x70
	[SerializeField]
	private Texture MeltTex; //Field offset: 0x78
	[SerializeField]
	private ParticleSystem Particles; //Field offset: 0x80
	[SerializeField]
	private ParticleSystem meltRedParticles; //Field offset: 0x88
	[SerializeField]
	private ParticleSystem meltSoulsParticles; //Field offset: 0x90
	private bool 不丐业专丆东丄业丁; //Field offset: 0x98
	private Dictionary<Rigidbody, Transform> 七丈丁丄与丆丅丌三; //Field offset: 0xA0
	[SerializeField]
	private Vector3[] _bonePositions; //Field offset: 0xA8
	[SerializeField]
	private Quaternion[] _boneRotation; //Field offset: 0xB0
	private Material 下丏下丙丏与丙丅丌; //Field offset: 0xB8
	private float 丈丌上丛七万丞丆与; //Field offset: 0xC0
	private float 丘丗丕丟一丁上丞一; //Field offset: 0xC4
	private float 丁万丂三万丝丞丂一; //Field offset: 0xC8
	private int 丛东万丂丟上与丏与; //Field offset: 0xCC
	private bool 丂上丈专丑不与丑丒; //Field offset: 0xD0
	private bool 下与丞丛万东东下丏; //Field offset: 0xD1
	private bool 丝丈万丙丞丒丁丙与; //Field offset: 0xD2
	private Transform 且丂七丕丁丅丞三丛; //Field offset: 0xD8
	private float 业上东丞不一业丐丕; //Field offset: 0xE0
	public bool br; //Field offset: 0xE4

	public Transform 一下丅万丈丁丙丑丒
	{
		 get { } //Length: 8
	}

	private Dictionary<Rigidbody, Transform> 下业一丂万丕丛万专
	{
		private get { } //Length: 229
	}

	private static DeadRagdollController() { }

	public DeadRagdollController() { }

	public Transform get_RootRigidBodyTransform() { }

	public void LoadBoneParams() { }

	public void StartAnim(Color 丄丕丁丄丌一下下丏, Texture 丛丈丗上丆丄丛下丄, RoyaleAvatar 丑丂丄三丙三世丞丗, 丗丏丆东丛丘丅丌专 丟丁丒三丐丁不下丘, Vector3 世丑专丏下丟丌丌与, Vector3 丕丂丕专丟与世丄丗, float 丙下万丝下丟上不一 = 400) { }

	public void UpdateRagdoll() { }

	private void 三丂且丛丌七丘下丄(Color 丄丕丁丄丌一下下丏) { }

	private void 丐一且专与丝丙丁上(float 丞东下业且世丆一丒 = 1) { }

	private void 丑丁丏丆且丗丏不专(bool 丛上世丏丗丆丙丟丄) { }

	private void 丗且丟丑丈丁丐业丕() { }

	private Dictionary<Rigidbody, Transform> 丘丑丒丘专下且与丑() { }

	private void 丙丆与丈且丕丗专丗() { }

	private void 东一上丄不丛丕丒业(Color 丄丕丁丄丌一下下丏, Texture 一丈业七丛丌丁丂丅) { }

	private void 东不丞东丂不丄不丕() { }

	private void 东专丑万七三与丟一(bool 丛上世丏丗丆丙丟丄) { }

}
