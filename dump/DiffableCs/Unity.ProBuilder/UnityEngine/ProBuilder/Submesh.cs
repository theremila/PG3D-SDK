namespace UnityEngine.ProBuilder;

public sealed class Submesh
{
	[SerializeField]
	internal Int32[] m_Indexes; //Field offset: 0x10
	[SerializeField]
	internal MeshTopology m_Topology; //Field offset: 0x18
	[SerializeField]
	internal int m_SubmeshIndex; //Field offset: 0x1C

	public int submeshIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Submesh(int submeshIndex, MeshTopology topology, IEnumerable<Int32> indexes) { }

	public int get_submeshIndex() { }

	public static Submesh[] GetSubmeshes(IEnumerable<Face> faces, int submeshCount, MeshTopology preferredTopology = 0) { }

	internal static void MapFaceMaterialsToSubmeshIndex(ProBuilderMesh mesh) { }

	public void set_submeshIndex(int value) { }

	public virtual string ToString() { }

}
