//Type is in global namespace

[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
	private class 丂丟上丂下且不世丂
	{
		public Transform 不世丅丞三一上丕丛; //Field offset: 0x10
		public Vector3 丞丅丙下世丐世七丟; //Field offset: 0x18
		public Matrix4x4 丛三丑上世丕丗世丅; //Field offset: 0x24
		public float 上丑七专丂丆丘丛丘; //Field offset: 0x64
		public List<丏丁丁丑丛丟丝万专> 丏丒三万丄丗一专丘; //Field offset: 0x68
		public Vector3 丞七七丐东丛丗丒丟; //Field offset: 0x70

		public 丂丟上丂下且不世丂() { }

	}

	[CompilerGenerated]
	private sealed class 下丁丏丐丝丟丌丄一
	{
		public Transform root; //Field offset: 0x10

		public 下丁丏丐丝丟丌丄一() { }

		internal bool 丒丛丌丈丐不丘丙专(丂丟上丂下且不世丂 x) { }

	}

	private class 丏丁丁丑丛丟丝万专
	{
		public Transform 丙三不丁丆七丝丏与; //Field offset: 0x10
		public int 且丘丑万且丐丌丘丅; //Field offset: 0x18
		public int 七上业专丏丏专一丅; //Field offset: 0x1C
		public float 丕丑一丈丝丞且丛丕; //Field offset: 0x20
		public float 丒丂丘丑且丅东一一; //Field offset: 0x24
		public float 上丝丙专丙丐上世丞; //Field offset: 0x28
		public float 丝丏上不丅丟丞丟且; //Field offset: 0x2C
		public float 丞丑三专丆丌丝丈丑; //Field offset: 0x30
		public float 丟丒业丗丞丅业三丗; //Field offset: 0x34
		public float 丄东丗丄东上且与丆; //Field offset: 0x38
		public bool 七丒丏丛丁丏上七丄; //Field offset: 0x3C
		public bool 专丘世丏世下东一与; //Field offset: 0x3D
		public Vector3 世丗与丞万丗世一丆; //Field offset: 0x40
		public Vector3 不丞下丄丟东万丏丏; //Field offset: 0x4C
		public Vector3 下不且东三三万业丛; //Field offset: 0x58
		public Vector3 上丝丑业不万丞丏丗; //Field offset: 0x64
		public Quaternion 丛丝丛丆不丈丑丘丙; //Field offset: 0x70
		public Vector3 三且不丆丙不三世丘; //Field offset: 0x80
		public Vector3 业专丄丅丂七一丅丒; //Field offset: 0x8C
		public Matrix4x4 丗丞丁丌丗万丟丛丗; //Field offset: 0x98

		public 丏丁丁丑丛丟丝万专() { }

	}

	internal enum 丑丙且丏丐丘丟三七 : int
	{
		Normal = 0,
		AnimatePhysics = 1,
		UnscaledTime = 2,
		Default = 3,
	}

	internal enum 丘七三丕丏丝丂下世 : int
	{
		None = 0,
		X = 1,
		Y = 2,
		Z = 3,
	}

	private static List<DynamicBone> 专丛丐丙丌万丆丙丏; //Field offset: 0x0
	private static List<DynamicBone> 丐丁丌下丏专丞专丞; //Field offset: 0x8
	private static AutoResetEvent 丛丁丕丗三丟丌七丁; //Field offset: 0x10
	private static int 且不上一下世丗丄丗; //Field offset: 0x18
	private static Semaphore 上丞东丏且世与上东; //Field offset: 0x20
	private static int 丞丘丑下丛丙七丑丆; //Field offset: 0x28
	private static int 且上三丙丈丑丟丐七; //Field offset: 0x2C
	private static int 丁丗丗东丆丛丕丘丂; //Field offset: 0x30
	[Tooltip("The roots of the transform hierarchy to apply physics.")]
	public Transform m_Root; //Field offset: 0x20
	public List<Transform> m_Roots; //Field offset: 0x28
	[Tooltip("Internal physics simulation rate.")]
	public float m_UpdateRate; //Field offset: 0x30
	public 丑丙且丏丐丘丟三七 m_UpdateMode; //Field offset: 0x34
	[Range(0, 1)]
	[Tooltip("How much the bones slowed down.")]
	public float m_Damping; //Field offset: 0x38
	public AnimationCurve m_DampingDistrib; //Field offset: 0x40
	[Range(0, 1)]
	[Tooltip("How much the force applied to return each bone to original orientation.")]
	public float m_Elasticity; //Field offset: 0x48
	public AnimationCurve m_ElasticityDistrib; //Field offset: 0x50
	[Range(0, 1)]
	[Tooltip("How much bone's original orientation are preserved.")]
	public float m_Stiffness; //Field offset: 0x58
	public AnimationCurve m_StiffnessDistrib; //Field offset: 0x60
	[Range(0, 1)]
	[Tooltip("How much character's position change is ignored in physics simulation.")]
	public float m_Inert; //Field offset: 0x68
	public AnimationCurve m_InertDistrib; //Field offset: 0x70
	[Tooltip("How much the bones slowed down when collide.")]
	public float m_Friction; //Field offset: 0x78
	public AnimationCurve m_FrictionDistrib; //Field offset: 0x80
	[Tooltip("Each bone can be a sphere to collide with colliders. Radius describe sphere's size.")]
	public float m_Radius; //Field offset: 0x88
	public AnimationCurve m_RadiusDistrib; //Field offset: 0x90
	[Tooltip("If End Length is not zero, an extra bone is generated at the end of transform hierarchy.")]
	public float m_EndLength; //Field offset: 0x98
	[Tooltip("If End Offset is not zero, an extra bone is generated at the end of transform hierarchy.")]
	public Vector3 m_EndOffset; //Field offset: 0x9C
	[Tooltip("The force apply to bones. Partial force apply to character's initial pose is cancelled out.")]
	public Vector3 m_Gravity; //Field offset: 0xA8
	[Tooltip("The force apply to bones.")]
	public Vector3 m_Force; //Field offset: 0xB4
	[Range(0, 1)]
	[Tooltip("Control how physics blends with existing animation.")]
	public float m_BlendWeight; //Field offset: 0xC0
	[Tooltip("Collider objects interact with the bones.")]
	public List<DynamicBoneColliderBase> m_Colliders; //Field offset: 0xC8
	[Tooltip("Bones exclude from physics simulation.")]
	public List<Transform> m_Exclusions; //Field offset: 0xD0
	[Tooltip("Constrain bones to move on specified plane.")]
	public 丘七三丕丏丝丂下世 m_FreezeAxis; //Field offset: 0xD8
	[Tooltip("Disable physics simulation automatically if character is far from camera or player.")]
	public bool m_DistantDisable; //Field offset: 0xDC
	public Transform m_ReferenceObject; //Field offset: 0xE0
	public float m_DistanceToObject; //Field offset: 0xE8
	[HideInInspector]
	public bool m_Multithread; //Field offset: 0xEC
	private Vector3 万丆丌丈丗丈丂世丄; //Field offset: 0xF0
	private Vector3 丛三不东一丘丐丑丛; //Field offset: 0xFC
	private float 丞丐丑丒专丌世丈丝; //Field offset: 0x108
	private float 丒七东丟丅东丟丆丟; //Field offset: 0x10C
	private float 丛上三世丟万世东三; //Field offset: 0x110
	private bool 上世丂三丌丗业丞且; //Field offset: 0x114
	private int 七丒且三丆且业丝丝; //Field offset: 0x118
	private List<丂丟上丂下且不世丂> 丞丆七丙一上丌万一; //Field offset: 0x120
	private float 丐丛不丌丈一丟丛丁; //Field offset: 0x128
	private List<DynamicBoneColliderBase> 丝丐七专世丐丒业七; //Field offset: 0x130
	private bool 三丞丂丕丑专下与万; //Field offset: 0x138

	private static DynamicBone() { }

	public DynamicBone() { }

	private void FixedUpdate() { }

	public float GetWeight() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void SetupParticles() { }

	public void SetWeight(float 三丝丏万丒丆丙丟丙) { }

	private void Start() { }

	private void Update() { }

	public void UpdateParameters() { }

	private static void 一丕不丄丂丏丟丝不() { }

	private void 一东世丁下丝丆东丌(丂丟上丂下且不世丂 七丈丛丄专与丙三丐) { }

	private void 一东世丁下丝丆东丌() { }

	private void 丁一万丑丗专三不与(丂丟上丂下且不世丂 七丈丛丄专与丙三丐) { }

	private void 丂丛丅丂东世世丗一(Transform 世丆七丆丐丝丗七丁) { }

	private void 七专丅世丐丘与丛丝() { }

	private static DynamicBone 七业丟丕丁业与丄丑() { }

	private bool 丆丑万丛一东丄东丏() { }

	private void 丆业世丕与业业丆上() { }

	private static void 万不东丝业丟三上且() { }

	private static Vector3 万丕与业丐下丒丘且(Vector3 一丞下三丏丅下丑丘, Vector3 丁丟业上一丂丕专丅) { }

	private void 下万与世一丂下世丁(float 不丒丕丈丝丆专丈不) { }

	private void 下万与世一丂下世丁(丂丟上丂下且不世丂 七丈丛丄专与丙三丐, float 不丒丕丈丝丆专丈不) { }

	private void 丌丂万丐上专丈万丘() { }

	private void 不丂业下专丌一丕且() { }

	private void 丏丕丛丌丝丗丅丕专(丂丟上丂下且不世丂 七丈丛丄专与丙三丐, Transform 丆丅专一丑世丕丞丟, int 上丟丛丆丞丘与丏丏, float 业万专业万丕丏丆一) { }

	private bool 丐丈丞丟东丘一丟丘() { }

	private void 丑丌丌丌与丘丟丐丐(丂丟上丂下且不世丂 七丈丛丄专与丙三丐) { }

	private void 世丅丌丘丄丒丞世丗() { }

	private void 世丅丌丘丄丒丞世丗(丂丟上丂下且不世丂 七丈丛丄专与丙三丐) { }

	private static void 丘万丅丏丈东世一丈(DynamicBone 一丂丒丆丝丁丛丝丘) { }

	private static void 丘丛丗一丌丑下丟丌(DynamicBone 一丂丒丆丝丁丛丝丘) { }

	private void 业丆业业一三七丟与() { }

	private void 业丆业业一三七丟与(丂丟上丂下且不世丂 七丈丛丄专与丙三丐, Vector3 与东东丏丈丙丌世丁, Vector3 丈丁与丞与且丝一专, Vector3 世一丈业下下丈世丂, bool 丟丝丈丐一丟丂上不, bool 专丙世万一丟上丙丑, bool 丄丈万三万一丁且一) { }

	private void 业丕业与七丛丗丘丑() { }

	private static void 业丟与不上一丗七不() { }

	private void 丛且七东丅专丁丛丅(丂丟上丂下且不世丂 七丈丛丄专与丙三丐, float 不丒丕丈丝丆专丈不, int 丁丟专丝丄丂丏下不) { }

	private void 丛且七东丅专丁丛丅(float 不丒丕丈丝丆专丈不, int 丁丟专丝丄丂丏下不) { }

	private void 丟丏丞丈万丘丂丏且(丂丟上丂下且不世丂 七丈丛丄专与丙三丐) { }

	private void 丟丏丞丈万丘丂丏且() { }

}
