//Type is in global namespace

[AddComponentMenu("Tasharen/Merge Meshes")]
public class MergeMeshes : MonoBehaviour
{
	internal enum 七且丅七丆专丅丝不 : int
	{
		DisableRenderers = 0,
		DestroyRenderers = 1,
		DisableGameObjects = 2,
		DestroyGameObjects = 3,
	}

	public Material material; //Field offset: 0x20
	public 七且丅七丆专丅丝不 afterMerging; //Field offset: 0x28
	private string 七丅丘丙丄万丄丅丂; //Field offset: 0x30
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0x38
	private Mesh 丂下丏丛且与上业丁; //Field offset: 0x40
	private MeshFilter 丌丆七丈丈世业丑七; //Field offset: 0x48
	private MeshRenderer 上下七三世丞丌丒且; //Field offset: 0x50
	private List<GameObject> 丈丈三东东世丄不丁; //Field offset: 0x58
	private List<Renderer> 丒丕不丆丒丅与丟上; //Field offset: 0x60
	private bool 与丗且丐丘丄七万世; //Field offset: 0x68

	public MergeMeshes() { }

	public void Clear() { }

	public void Merge(bool 不丒世三丟三丞专丐) { }

	public void Release() { }

	private void Start() { }

	private void Update() { }

}
