namespace Edelweiss.DecalSystem;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class DecalsMeshRenderer : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private MeshFilter m_MeshFilter; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private MeshRenderer m_MeshRenderer; //Field offset: 0x28

	public MeshFilter MeshFilter
	{
		 get { } //Length: 141
	}

	public MeshRenderer MeshRenderer
	{
		 get { } //Length: 141
	}

	public DecalsMeshRenderer() { }

	public MeshFilter get_MeshFilter() { }

	public MeshRenderer get_MeshRenderer() { }

}
