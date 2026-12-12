//Type is in global namespace

public class DeadRagdollController : MonoBehaviour
{
	internal enum 东专丌丒丅上不上与 : int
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

	private static string 丂丕丐丟专丛丕与丏; //Field offset: 0x0
	private static string 丂业丞丅丞且丈丁上; //Field offset: 0x8
	private static string 丞上丐丈丁专丄丒万; //Field offset: 0x10
	private static string 丗丈下丆东且与丂专; //Field offset: 0x18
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
	private bool 业丏世丟丝丏丐东上; //Field offset: 0x98
	private Dictionary<Rigidbody, Transform> 与一三丞东丌且上丅; //Field offset: 0xA0
	[SerializeField]
	private Vector3[] _bonePositions; //Field offset: 0xA8
	[SerializeField]
	private Quaternion[] _boneRotation; //Field offset: 0xB0
	private Material 东三世丛丘一丂丗丆; //Field offset: 0xB8
	private float 上丑丆世丗丛丛世丅; //Field offset: 0xC0
	private float 丈丄丏丌丗世世丆业; //Field offset: 0xC4
	private float 丈东丞且丄丟不丑业; //Field offset: 0xC8
	private int 丁丌业丝丒丅丈丆丝; //Field offset: 0xCC
	private bool 业丗三不丒且丆丛东; //Field offset: 0xD0
	private bool 丄丙丌丞专丛丐不下; //Field offset: 0xD1
	private bool 一丝丘业上丌丌丗业; //Field offset: 0xD2
	private Transform 丑下丏丆丟丄不世丕; //Field offset: 0xD8
	private float 丒丘丈东丕丏丑丛丛; //Field offset: 0xE0
	public bool br; //Field offset: 0xE4

	private Dictionary<Rigidbody, Transform> 万丂与万丝专丘丁下
	{
		private get { } //Length: 229
	}

	public Transform 不丏东丏万丘丅世上
	{
		 get { } //Length: 8
	}

	private static DeadRagdollController() { }

	public DeadRagdollController() { }

	public Transform get_RootRigidBodyTransform() { }

	public void LoadBoneParams() { }

	public void StartAnim(Color 不丒丙丗丆丄且丗丕, Texture 专上丒万丕丙丁七丅, RoyaleAvatar 丝三上世丑专丏丏丆, 东专丌丒丅上不上与 丙丟丈丐丒三丒丒且, Vector3 丌丘丅丝七世丏丟丈, Vector3 丘丑七东东世一丞丛, float 丆丝一丛丏三三东丄 = 400) { }

	public void UpdateRagdoll() { }

	private void 七一丒且丂丏丗业与() { }

	private Dictionary<Rigidbody, Transform> 丌丕丕世丏丏万专丗() { }

	private void 丒丁七丈一丞丙丌东() { }

	private void 且丘下丗丗下且下丑(Color 不丒丙丗丆丄且丗丕) { }

	private void 丕三丟一丕专丑世东(bool 丑与丐且丞丞丕丏上) { }

	private void 业丟三丕丅业丅丐丑(Color 不丒丙丗丆丄且丗丕, Texture 业不丕丛丞丘下丐丘) { }

	private void 丝丞丄下丝且丞丙丒() { }

	private void 丞下丌丞丝丅丗与东(bool 丑与丐且丞丞丕丏上) { }

	private void 丟且丈丒东世丗丁下(float 不丘丈不丅三丆专丏 = 1) { }

}
