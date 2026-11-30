namespace UnityStandardAssets.SceneUtils;

public class ParticleSceneControls : MonoBehaviour
{
	internal class DemoParticleSystem
	{
		public 丅丑丕丛丘业丏不丕 align; //Field offset: 0x10
		public int camOffset; //Field offset: 0x14
		public string instructionText; //Field offset: 0x18
		public int maxCount; //Field offset: 0x20
		public float minDist; //Field offset: 0x24
		public 一丄一丕丏丙且七丝 mode; //Field offset: 0x28
		public Transform transform; //Field offset: 0x30

		public DemoParticleSystem() { }

	}

	internal class DemoParticleSystemList
	{
		public DemoParticleSystem[] items; //Field offset: 0x10

		public DemoParticleSystemList() { }

	}

	internal enum 一丄一丕丏丙且七丝 : int
	{
		Activate = 0,
		Instantiate = 1,
		Trail = 2,
	}

	internal enum 丅丑丕丛丘业丏不丕 : int
	{
		Normal = 0,
		Up = 1,
	}

	private static int 东下丁丒一丗丌丈丟; //Field offset: 0x0
	private static DemoParticleSystem 东丁不丈三丛丙丆丁; //Field offset: 0x8
	public DemoParticleSystemList demoParticles; //Field offset: 0x20
	public float spawnOffset; //Field offset: 0x28
	public float multiply; //Field offset: 0x2C
	public bool clearOnChange; //Field offset: 0x30
	public Text titleText; //Field offset: 0x38
	public Transform sceneCamera; //Field offset: 0x40
	public Text instructionText; //Field offset: 0x48
	public Button previousButton; //Field offset: 0x50
	public Button nextButton; //Field offset: 0x58
	public GraphicRaycaster graphicRaycaster; //Field offset: 0x60
	public EventSystem eventSystem; //Field offset: 0x68
	private ParticleSystemMultiplier 丂丄丆丌与七与上世; //Field offset: 0x70
	private List<Transform> 丒丄三丏丑丗丒上三; //Field offset: 0x78
	private Transform 丈丆七丆丁不不丁丏; //Field offset: 0x80
	private Vector3 丛丈一丒丄丁丕一丒; //Field offset: 0x88
	private Vector3 丞丕丂丗世丛世丄丒; //Field offset: 0x94

	public ParticleSceneControls() { }

	private void Awake() { }

	public void Next() { }

	private void OnDisable() { }

	private void Update() { }

	private void 丅丛丐丕丕丄业丝丞() { }

	private void 不专东丒丕丈一与丅(int 丟丑东不丟万丒三下) { }

	private bool 丗丆丑下丈业丑丙不() { }

	private void 丞与与丞上丁东丟丂() { }

}
