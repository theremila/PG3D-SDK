//Type is in global namespace

public class MeshTool : MonoBehaviour
{
	internal enum ExtrudeMethod : int
	{
		Vertical = 0,
		MeshNormal = 1,
	}

	public List<MeshFilter> m_Filters; //Field offset: 0x20
	public float m_Radius; //Field offset: 0x28
	public float m_Power; //Field offset: 0x2C
	public ExtrudeMethod m_Method; //Field offset: 0x30
	private RaycastHit m_HitInfo; //Field offset: 0x34

	public MeshTool() { }

	private static float Gaussian(Vector3 pos, Vector3 mean, float dev) { }

	private void ModifyMesh(Vector3 displacement, Vector3 center) { }

	private void Start() { }

	private void Update() { }

}
