//Type is in global namespace

[DefaultExecutionOrder(-200)]
public class NavMeshSourceTag : MonoBehaviour
{
	public static List<MeshFilter> m_Meshes; //Field offset: 0x0
	public static List<Terrain> m_Terrains; //Field offset: 0x8

	private static NavMeshSourceTag() { }

	public NavMeshSourceTag() { }

	public static void Collect(ref List<NavMeshBuildSource>& sources) { }

	private void OnDisable() { }

	private void OnEnable() { }

}
