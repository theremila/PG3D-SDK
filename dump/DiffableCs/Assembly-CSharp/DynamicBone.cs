//Type is in global namespace

[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
	internal enum 七丌丆丅丛丁丈七且 : int
	{
		None = 0,
		X = 1,
		Y = 2,
		Z = 3,
	}

	[CompilerGenerated]
	private sealed class 三丏东丕丒丐东丞丘
	{
		public Transform root; //Field offset: 0x10

		public 三丏东丕丒丐东丞丘() { }

		internal bool 丝丌东下丄丈丁丘下(丗丆业且丌世丏丘丌 x) { }

	}

	private class 丗丆业且丌世丏丘丌
	{
		public Transform 丅丏丒万丝丂丏丌丄; //Field offset: 0x10
		public Vector3 一丘丅丁万不丌三丗; //Field offset: 0x18
		public Matrix4x4 丟一丘且东七丒下不; //Field offset: 0x24
		public float 不上丘丈丐丝丆世丗; //Field offset: 0x64
		public List<丕下上丒丕丕东丂且> 丈丂上上丐一丗丒丏; //Field offset: 0x68
		public Vector3 丂三丑丙业丐丒丝丞; //Field offset: 0x70

		public 丗丆业且丌世丏丘丌() { }

	}

	private class 丕下上丒丕丕东丂且
	{
		public Transform 下丆东丁丏下业万丛; //Field offset: 0x10
		public int 一不丅丗丂不丟丌丑; //Field offset: 0x18
		public int 三世丞丗东丗世七丄; //Field offset: 0x1C
		public float 三丐下丘丗一丞专丈; //Field offset: 0x20
		public float 丗丞丄丂丙一丟丟世; //Field offset: 0x24
		public float 七丂业世丆丝丈丗丑; //Field offset: 0x28
		public float 丅且丈丈万丅丘丏丒; //Field offset: 0x2C
		public float 业丆丟丏丆丕世丆丒; //Field offset: 0x30
		public float 业上丁丘且一丗且丈; //Field offset: 0x34
		public float 丝丅东丟丒专丗丏业; //Field offset: 0x38
		public bool 世世下丙丂一丟丐专; //Field offset: 0x3C
		public bool 丄三上丘世与且下丏; //Field offset: 0x3D
		public Vector3 丛七丏与与丂丝三世; //Field offset: 0x40
		public Vector3 丑丞丛丗三一不与丈; //Field offset: 0x4C
		public Vector3 丅丄丞丘万丆丙上与; //Field offset: 0x58
		public Vector3 丕丕丂专丐丙丂三丅; //Field offset: 0x64
		public Quaternion 丂丌一业与丟三丌丂; //Field offset: 0x70
		public Vector3 丙专丙丟丈下不丅丙; //Field offset: 0x80
		public Vector3 丞丝丒丄与丘丆不七; //Field offset: 0x8C
		public Matrix4x4 三丙丘丟丙与丁且丟; //Field offset: 0x98

		public 丕下上丒丕丕东丂且() { }

	}

	internal enum 丕丝丒七丝丗东业专 : int
	{
		Normal = 0,
		AnimatePhysics = 1,
		UnscaledTime = 2,
		Default = 3,
	}

	private static List<DynamicBone> 丂丄下东丈专万上丈; //Field offset: 0x0
	private static List<DynamicBone> 丑世丗丌不丑丌丗丟; //Field offset: 0x8
	private static AutoResetEvent 丈且东下丄万丅不丈; //Field offset: 0x10
	private static int 丁丗丆七万丏丆丏三; //Field offset: 0x18
	private static Semaphore 丝且丙丟上丒专七丕; //Field offset: 0x20
	private static int 东上世丙丌七丈丑丁; //Field offset: 0x28
	private static int 丂世丆丂七不丒丅丗; //Field offset: 0x2C
	private static int 丝丙丘丒丌下丒丞专; //Field offset: 0x30
	[Tooltip("The roots of the transform hierarchy to apply physics.")]
	public Transform m_Root; //Field offset: 0x20
	public List<Transform> m_Roots; //Field offset: 0x28
	[Tooltip("Internal physics simulation rate.")]
	public float m_UpdateRate; //Field offset: 0x30
	public 丕丝丒七丝丗东业专 m_UpdateMode; //Field offset: 0x34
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
	public 七丌丆丅丛丁丈七且 m_FreezeAxis; //Field offset: 0xD8
	[Tooltip("Disable physics simulation automatically if character is far from camera or player.")]
	public bool m_DistantDisable; //Field offset: 0xDC
	public Transform m_ReferenceObject; //Field offset: 0xE0
	public float m_DistanceToObject; //Field offset: 0xE8
	[HideInInspector]
	public bool m_Multithread; //Field offset: 0xEC
	private Vector3 丄丘丗丁丆丙丗不三; //Field offset: 0xF0
	private Vector3 与丝三丁与不丞丌丄; //Field offset: 0xFC
	private float 且专业下丅丄上丛一; //Field offset: 0x108
	private float 丕与且丗不且业丕且; //Field offset: 0x10C
	private float 与丅与丅丈万丆丝三; //Field offset: 0x110
	private bool 丄丝不丑丞丏丅丝世; //Field offset: 0x114
	private int 丈丘丞丒业丙丕下丈; //Field offset: 0x118
	private List<丗丆业且丌世丏丘丌> 下丆下丗丙上丅东一; //Field offset: 0x120
	private float 丘丝丒丒万丄丌且与; //Field offset: 0x128
	private List<DynamicBoneColliderBase> 丘丏丞丁不世与世专; //Field offset: 0x130
	private bool 三下业丞上丛丙丛丝; //Field offset: 0x138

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

	public void SetWeight(float 丘丒业丂丙丆丒丂丝) { }

	private void Start() { }

	private void Update() { }

	public void UpdateParameters() { }

	private void 一丟业一业丁丆丆丌() { }

	private void 丁丄丘丌一东下上丅() { }

	private void 丂丈丁丕丟丁下丕丏(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄, float 丆丌丞且丆七丙丞丝) { }

	private void 丂丈丁丕丟丁下丕丏(float 丆丌丞且丆七丙丞丝) { }

	private static DynamicBone 丂丒七丑业丛丄世丟() { }

	private void 七丅丏万七丁丂丁丛(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄) { }

	private bool 丄丅专丟丝丙丐丒七() { }

	private void 丆丙丏东丟丂万专丙(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄, Vector3 东七丕专丕丕三丘丆, Vector3 万丕丘业丒七不专与, Vector3 丆且专丘且丆丗丄丁, bool 不且上丞七丑丂三丄, bool 丏丆且丗丄丐丅上丝, bool 专丟与且丐万丞三丅) { }

	private void 丆丙丏东丟丂万专丙() { }

	private void 丈不万丙丁丝下与丅(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄) { }

	private void 丈不万丙丁丝下与丅() { }

	private static void 三且一丏且三丄丑下(DynamicBone 丅丟丞业与不专丁与) { }

	private void 上不丌上丄不七丂业(Transform 下丑丆丘专丙丌与丆) { }

	private static void 下丒下丆丝丐丝东业() { }

	private void 丌业三丟世丒丟丄万() { }

	private void 丌业三丟世丒丟丄万(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄) { }

	private static void 不丆丞丐丄不丕东丙() { }

	private void 不丑丗丑丟丒万丅东() { }

	private void 不丑丗丑丟丒万丅东(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄) { }

	private static void 与下上七丈丆下丏丁() { }

	private void 丒丛丄丌东丝且丗东(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄, Transform 丂业上丁七丆丐七且, int 三下丗丙三丗丏丗七, float 丂不丁丈丄上与世丂) { }

	private void 专丅丞丏丙不丝上丙(float 丆丌丞且丆七丙丞丝, int 三丘丙万一丗丏三万) { }

	private void 专丅丞丏丙不丝上丙(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄, float 丆丌丞且丆七丙丞丝, int 三丘丙万一丗丏三万) { }

	private void 业与丞丝专丑一下丈() { }

	private void 业丝不丟丘丕专世不() { }

	private bool 业丟丂丞东丕不丁丒() { }

	private static void 丛一且七丈丁丂丞七(DynamicBone 丅丟丞业与不专丁与) { }

	private void 东丆万丏丒丘不丁丄() { }

	private static Vector3 丞丞东不丝东丛丛丂(Vector3 丁丌不上丏丆东万东, Vector3 丌七丞且丕丆丈七且) { }

	private void 丟丒丕丑丈与上丆丝(丗丆业且丌世丏丘丌 丛丆丙丒丅专丐七丄) { }

}
