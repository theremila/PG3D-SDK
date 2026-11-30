namespace Edelweiss.DecalSystem;

public class SkinnedDecalsMesh : GenericDecalsMesh<SkinnedDecals, SkinnedDecalProjectorBase, SkinnedDecalsMesh>
{
	private List<Vector3> m_OriginalVertices; //Field offset: 0x58
	private List<BoneWeight> m_BoneWeights; //Field offset: 0x60
	private List<Transform> l_Bones; //Field offset: 0x68
	private List<Matrix4x4> m_BindPoses; //Field offset: 0x70

	public List<Matrix4x4> BindPoses
	{
		 get { } //Length: 5
	}

	public List<Transform> Bones
	{
		 get { } //Length: 5
	}

	public List<BoneWeight> BoneWeights
	{
		 get { } //Length: 5
	}

	public List<Vector3> OriginalVertices
	{
		 get { } //Length: 5
	}

	public List<Matrix4x4> get_BindPoses() { }

	public List<Transform> get_Bones() { }

	public List<BoneWeight> get_BoneWeights() { }

	public List<Vector3> get_OriginalVertices() { }

}
