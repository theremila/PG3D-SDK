//Type is in global namespace

[AddComponentMenu("Dynamic Bone/Dynamic Bone Collider")]
public class DynamicBoneCollider : DynamicBoneColliderBase
{
	[Tooltip("The radius of the sphere or capsule.")]
	public float m_Radius; //Field offset: 0x38
	[Tooltip("The height of the capsule.")]
	public float m_Height; //Field offset: 0x3C
	[Tooltip("The other radius of the capsule.")]
	public float m_Radius2; //Field offset: 0x40
	private float 丂丒丒万丕丕业专丟; //Field offset: 0x44
	private float 且丄丅丌东丞丕丞万; //Field offset: 0x48
	private Vector3 下丂丒一丙业丅丆丂; //Field offset: 0x4C
	private Vector3 且丕丞业世丅专专丞; //Field offset: 0x58
	private float 丂上专一丟丛丁一丝; //Field offset: 0x64
	private int 上且丞丙丏丑丌丕三; //Field offset: 0x68

	public DynamicBoneCollider() { }

	public virtual bool Collide(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈) { }

	private void OnDrawGizmosSelected() { }

	private void OnValidate() { }

	public virtual void Prepare() { }

	private static void 丁丙丑丗丗丅丂丂丕(Vector3 东东丏下上万丞丛丐, Vector3 一丈丐丂丞丛丞三丞, float 一下丁丆万不丞且丗, float 万丐与丗不丟丑万丑) { }

	private static bool 丂丟丄丌丈与丆东下(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈, Vector3 下丈丟三七业丄七下, Vector3 不丈下丝上丒丅丙与, float 丐万东丝丏不丆丏丁, float 丌丆上丐丆丟东丙丛, float 丗丗上丐三丁丌丕丕) { }

	private static bool 丅丛且丛东丂东丒丐(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈, Vector3 丆丐业且丗丐东丐丑, float 丆上世丏丈丛丂丅丅) { }

	private static bool 不丕且丅下三上丆丆(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈, Vector3 下丈丟三七业丄七下, Vector3 不丈下丝上丒丅丙与, float 专东与丕丞丕世东世, float 丗丗上丐三丁丌丕丕) { }

	private static bool 丒丞丙上丒三且丛且(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈, Vector3 丆丐业且丗丐东丐丑, float 丆上世丏丈丛丂丅丅) { }

	private static bool 世业丒丛丑丌丌丈丑(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈, Vector3 下丈丟三七业丄七下, Vector3 不丈下丝上丒丅丙与, float 丐万东丝丏不丆丏丁, float 丌丆上丐丆丟东丙丛, float 丗丗上丐三丁丌丕丕) { }

	private static bool 东专与丁丏世丆专三(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈, Vector3 下丈丟三七业丄七下, Vector3 不丈下丝上丒丅丙与, float 专东与丕丞丕世东世, float 丗丗上丐三丁丌丕丕) { }

}
