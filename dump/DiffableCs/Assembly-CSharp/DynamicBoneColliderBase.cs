//Type is in global namespace

public class DynamicBoneColliderBase : MonoBehaviour
{
	internal enum 上丏丑丘丝丗东不上 : int
	{
		Outside = 0,
		Inside = 1,
	}

	internal enum 且上丕东丟万东丁业 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	[Tooltip("The axis of the capsule's height.")]
	public 且上丕东丟万东丁业 m_Direction; //Field offset: 0x20
	[Tooltip("The center of the sphere or capsule, in the object's local space.")]
	public Vector3 m_Center; //Field offset: 0x24
	[Tooltip("Constrain bones to outside bound or inside bound.")]
	public 上丏丑丘丝丗东不上 m_Bound; //Field offset: 0x30
	[CompilerGenerated]
	private int <丟丄不丒丁七丑业不>k__BackingField; //Field offset: 0x34

	public int 丗专一万丅一丑丑丅
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DynamicBoneColliderBase() { }

	public override bool Collide(ref Vector3 专业丙丌丆丛丆下万, float 丟东丄丐丑七与专且) { }

	[CompilerGenerated]
	public int get_PrepareFrame() { }

	public override void Prepare() { }

	[CompilerGenerated]
	public void set_PrepareFrame(int 丞丟丟上七丗不下丐) { }

	public override void Start() { }

}
