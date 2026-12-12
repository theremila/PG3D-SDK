//Type is in global namespace

public class DynamicBoneColliderBase : MonoBehaviour
{
	internal enum 上七七丑丂丌下丛丌 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal enum 丕专丟丒丁与丐一一 : int
	{
		Outside = 0,
		Inside = 1,
	}

	[Tooltip("The axis of the capsule's height.")]
	public 上七七丑丂丌下丛丌 m_Direction; //Field offset: 0x20
	[Tooltip("The center of the sphere or capsule, in the object's local space.")]
	public Vector3 m_Center; //Field offset: 0x24
	[Tooltip("Constrain bones to outside bound or inside bound.")]
	public 丕专丟丒丁与丐一一 m_Bound; //Field offset: 0x30
	[CompilerGenerated]
	private int <丟丟丐丘丏丛丙下丈>k__BackingField; //Field offset: 0x34

	public int 丂与丁丆上与丐且丈
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DynamicBoneColliderBase() { }

	public override bool Collide(ref Vector3 不丄丑丕丌丞丙丞丒, float 东上丟三专东丂丆丈) { }

	[CompilerGenerated]
	public int get_PrepareFrame() { }

	public override void Prepare() { }

	[CompilerGenerated]
	public void set_PrepareFrame(int 丞丟丙丅下万丒丙七) { }

	public override void Start() { }

}
