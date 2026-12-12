namespace UnityStandardAssets.SceneUtils;

public class ParticleSceneControls : MonoBehaviour
{
	internal class DemoParticleSystem
	{
		public 丘丒丘丕不丞与丁丁 align; //Field offset: 0x10
		public int camOffset; //Field offset: 0x14
		public string instructionText; //Field offset: 0x18
		public int maxCount; //Field offset: 0x20
		public float minDist; //Field offset: 0x24
		public 丞丕丄丟丈丞丁丕丑 mode; //Field offset: 0x28
		public Transform transform; //Field offset: 0x30

		public DemoParticleSystem() { }

	}

	internal class DemoParticleSystemList
	{
		public DemoParticleSystem[] items; //Field offset: 0x10

		public DemoParticleSystemList() { }

	}

	internal enum 丘丒丘丕不丞与丁丁 : int
	{
		Normal = 0,
		Up = 1,
	}

	internal enum 丞丕丄丟丈丞丁丕丑 : int
	{
		Activate = 0,
		Instantiate = 1,
		Trail = 2,
	}

	private static int 丆且丙不下下丙万丏; //Field offset: 0x0
	private static DemoParticleSystem 丘丁丙丄丕丝丟上丈; //Field offset: 0x8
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
	private ParticleSystemMultiplier 丁丟丁丕业丗三丗丐; //Field offset: 0x70
	private List<Transform> 丁丗丘七上丙丁丈丘; //Field offset: 0x78
	private Transform 丐万丌三丕上丑丝丘; //Field offset: 0x80
	private Vector3 东丁丄且世下丄丁丁; //Field offset: 0x88
	private Vector3 丞丙丁丏丗世丛且丑; //Field offset: 0x94

	public ParticleSceneControls() { }

	private void Awake() { }

	public void Next() { }

	private void OnDisable() { }

	private void Update() { }

	private bool 丐东丅丌丒丟丂丂专() { }

	private void 丐丞业七世丞丞上丁() { }

	private void 丕东丙丅三丘上东丛() { }

	private void 世丞丈丁丛七丘上丅(int 丐丅丙丗与业丌上丅) { }

}
