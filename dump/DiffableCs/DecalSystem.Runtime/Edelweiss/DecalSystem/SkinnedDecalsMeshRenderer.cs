namespace Edelweiss.DecalSystem;

[RequireComponent(typeof(SkinnedMeshRenderer))]
public class SkinnedDecalsMeshRenderer : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private SkinnedMeshRenderer m_SkinnedMeshRenderer; //Field offset: 0x20

	public SkinnedMeshRenderer SkinnedMeshRenderer
	{
		 get { } //Length: 141
	}

	public SkinnedDecalsMeshRenderer() { }

	public SkinnedMeshRenderer get_SkinnedMeshRenderer() { }

}
