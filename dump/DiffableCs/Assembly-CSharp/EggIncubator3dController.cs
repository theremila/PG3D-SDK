//Type is in global namespace

public class EggIncubator3dController : MonoBehaviour
{
	[SerializeField]
	private Renderer _eggRenderer; //Field offset: 0x20
	[SerializeField]
	public Animator animator; //Field offset: 0x28
	[SerializeField]
	private GameObject eggModel; //Field offset: 0x30
	[SerializeField]
	private GameObject header; //Field offset: 0x38
	[SerializeField]
	private MeshRenderer incubatorMesh; //Field offset: 0x40
	[SerializeField]
	private MeshRenderer raysMesh; //Field offset: 0x48
	[SerializeField]
	private GameObject readyParticles; //Field offset: 0x50
	[SerializeField]
	private GameObject shadow; //Field offset: 0x58
	[SerializeField]
	private GameObject startParticles; //Field offset: 0x60
	[SerializeField]
	private TextMeshBounds textLabel; //Field offset: 0x68
	[SerializeField]
	private TextMeshBounds timer; //Field offset: 0x70

	public EggIncubator3dController() { }

	public void HideIncubator() { }

}
