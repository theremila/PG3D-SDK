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
	private float 丗丙丈丄丏专下丟丈; //Field offset: 0x44
	private float 丘且丗丐三丘丘三一; //Field offset: 0x48
	private Vector3 丆丑专丝万丐业万丛; //Field offset: 0x4C
	private Vector3 丈丝丛丏上丙丝三丕; //Field offset: 0x58
	private float 不丈丂且不丅专丑不; //Field offset: 0x64
	private int 上一且丂不丏三万丏; //Field offset: 0x68

	public DynamicBoneCollider() { }

	public virtual bool Collide(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且) { }

	private void OnDrawGizmosSelected() { }

	private void OnValidate() { }

	public virtual void Prepare() { }

	private static bool 一丛丅东丕丗丐专丞(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且, Vector3 丄丂东丅丏丟下丟三, Vector3 丂丄丂丗专不东且丕, float 东七七丌丟世万专七, float 不丑丌丑丞丑丝世丒, float 丛丏一丟与丌丘一丅) { }

	private static bool 丅七丝一丟丅丐丒专(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且, Vector3 丄丂东丅丏丟下丟三, Vector3 丂丄丂丗专不东且丕, float 丘丄丐丕万丛上丕丛, float 丛丏一丟与丌丘一丅) { }

	private static void 丆业七丑且丘业丑丘(Vector3 一东丐万丕丂丄上万, Vector3 丝丆丝丗三业东世上, float 丗丏且丈一世世丈丒, float 上丈丌专万世专丘丘) { }

	private static bool 丐丕丞丅丒丆东丞且(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且, Vector3 丄丂东丅丏丟下丟三, Vector3 丂丄丂丗专不东且丕, float 东七七丌丟世万专七, float 不丑丌丑丞丑丝世丒, float 丛丏一丟与丌丘一丅) { }

	private static bool 丗丂三丞世丘业丄丞(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且, Vector3 七丏丏丙丐丒丙丗上, float 丐下丕丆丆且下丕丂) { }

	private static bool 丘丏且东且万丁与丒(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且, Vector3 七丏丏丙丐丒丙丗上, float 丐下丕丆丆且下丕丂) { }

	private static bool 丙丈三丁世丛东丈世(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且, Vector3 丄丂东丅丏丟下丟三, Vector3 丂丄丂丗专不东且丕, float 丘丄丐丕万丛上丕丛, float 丛丏一丟与丌丘一丅) { }

}
