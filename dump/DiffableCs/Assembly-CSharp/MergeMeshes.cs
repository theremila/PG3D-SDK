//Type is in global namespace

[AddComponentMenu("Tasharen/Merge Meshes")]
public class MergeMeshes : MonoBehaviour
{
	internal enum 丟专与世丄丁业丗三 : int
	{
		DisableRenderers = 0,
		DestroyRenderers = 1,
		DisableGameObjects = 2,
		DestroyGameObjects = 3,
	}

	public Material material; //Field offset: 0x20
	public 丟专与世丄丁业丗三 afterMerging; //Field offset: 0x28
	private string 万丆丌且丐丞丙东丁; //Field offset: 0x30
	private Transform 七三业专丙丄丝上丈; //Field offset: 0x38
	private Mesh 不丄丙丅丘专不且丝; //Field offset: 0x40
	private MeshFilter 丐丞且丟丙丑世丙与; //Field offset: 0x48
	private MeshRenderer 不丈丅东与与业专世; //Field offset: 0x50
	private List<GameObject> 丗丙不丒丏丐丅三丏; //Field offset: 0x58
	private List<Renderer> 世一丒丁丁丐业丕丌; //Field offset: 0x60
	private bool 丞丟不世丝丆丘万丘; //Field offset: 0x68

	public MergeMeshes() { }

	public void Clear() { }

	public void Merge(bool 丟三丘且丅专东丒丙) { }

	public void Release() { }

	private void Start() { }

	private void Update() { }

}
