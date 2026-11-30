namespace PlayerBot;

internal class NavMeshAgentController : MonoBehaviour
{
	public enum 丈丂不丟丏丁万丕丈 : int
	{
		SetDestination = 0,
		SetPath = 1,
		SetDestinationSafe = 2,
		ResetPath = 3,
		Warp = 4,
		Disable = 5,
		Enable = 6,
		SetStopped = 7,
		CompleteOffMeshLink = 8,
		CalculatePath = 9,
		SetVelocity = 10,
	}

	private static readonly String[] 丂丑丙丘丈丟丐丐丝; //Field offset: 0x0
	private const float 丝与丐丆丕业与且丕; //Field offset: 0x0
	private const float 丌丘三专丟丈业丌与; //Field offset: 0x0
	private static float 三丄丞丒丘丏丑万世; //Field offset: 0x8
	private static float 丛上业且专丒丝丗专; //Field offset: 0xC
	private static readonly Boolean[] 三专业七上丈一丁不; //Field offset: 0x10
	[CompilerGenerated]
	private static int <丛丁丏丗丑丑丛丞业>k__BackingField; //Field offset: 0x18
	private static readonly HashSet<Int32> 丆丕上东丒一七三丂; //Field offset: 0x20
	private static float 东丄丌丅东业丘丅一; //Field offset: 0x28
	private static bool 丐一丛丝上丝丐上一; //Field offset: 0x2C
	[SerializeField]
	internal NavMeshAgent agent; //Field offset: 0x20
	private Vector3 一世丝与业专七丛丈; //Field offset: 0x28
	private Vector3 丄丙丐丁丏一丘丈丗; //Field offset: 0x34
	private NavMeshPath 丄上业丆丑七且丞不; //Field offset: 0x40

	internal bool 上丟且三丂丑丑丘丄
	{
		internal get { } //Length: 77
	}

	internal static int 且丙七丄三丐丆丙三
	{
		[CompilerGenerated]
		internal get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 83
	}

	internal static bool 丙业一世七丗专丅七
	{
		internal get { } //Length: 210
	}

	private static NavMeshAgentController() { }

	public NavMeshAgentController() { }

	private void Awake() { }

	private void Update() { }

	internal static void 丁丄丕一业不丕丂世(NavMeshAgent 丛一丑三一下丌世与) { }

	[CompilerGenerated]
	internal static int 丁丘丗丈丕丑东丅丝() { }

	internal override bool 丂万不丌下世丝三丁(Vector3 一丞下三丏丅下丑丘) { }

	internal bool 丂万不丌下世丝三丁(NavMeshPath 万上与丗丏丒且丁丐) { }

	internal override Vector3 丂丛丑丛丁丗与丅丐() { }

	internal static bool 七上下一东上七丝丏(NavMeshAgent 丛一丑三一下丌世与, Vector3 丝不丗丙丏丌万丌丂) { }

	internal void 七业丗上三丟丛丑丂(Vector3 丝不丗丙丏丌万丌丂) { }

	internal override bool 丄一世七业丘丙七七() { }

	internal override void 丄丟丝丅丏丆丛丝丐() { }

	internal override float 丅丌丁世丄丞一三与() { }

	internal static bool 丆丅丅丑丞与丐丂丐(NavMeshAgent 丛一丑三一下丌世与) { }

	internal static bool 丆专丗丐丐一丈东丕(NavMeshAgent 丛一丑三一下丌世与, Vector3 一丞下三丏丅下丑丘) { }

	internal override float 丆丞丆且丅丛一丁与() { }

	internal static void 万丌业专业丝丗不丟(丈丂不丟丏丁万丕丈 丂丘东上丝丐丄丑丐) { }

	internal static bool 万与与上下丑世且丘(NavMeshAgent 丛一丑三一下丌世与) { }

	internal void 丈丂丗丙丆丘万下三(GameObject 东丞丞丛世丞不丑丌) { }

	internal static bool 三丌丌丒丂丛丁且丝(NavMeshAgent 丛一丑三一下丌世与) { }

	internal override void 上一丝上下一丏业下(float 丄丆丏丒上且丈一不) { }

	[CompilerGenerated]
	private static void 上丛与不万世上一丛(int 丞丟丟上七丗不下丐) { }

	internal override bool 丌丝丟丙丛丒与下一() { }

	internal override void 不丈丅丄丂丞七三丆() { }

	internal static bool 不丙丝不丘且且丆丆() { }

	internal static void 丐丛丑丈东丐世丙丂(丈丂不丟丏丁万丕丈 丂丘东上丝丐丄丑丐) { }

	internal static void 丒丁丌且丂丆丅丒丙(NavMeshAgent 丛一丑三一下丌世与) { }

	internal override float 丒丘世丝世不丞上万() { }

	internal override Vector3[] 丒丙丐丛不下丐丅且() { }

	internal bool 丒业丐三丐丕业丑三(Vector3 下丑丞丛丛丏世丐丆, NavMeshPath 万上与丗丏丒且丁丐) { }

	internal static bool 丒丝专与上世丈下丙(NavMeshAgent 丛一丑三一下丌世与, bool 东丌上丑东世一一专) { }

	internal override bool 专一丗丛业丗业丞丅() { }

	internal override void 世丅丑丛丌一与丗丆(float 丄丆丏丒上且丈一不) { }

	internal static void 世与万丞丈丆丂世不() { }

	internal override bool 世丑丕上丌一丁丌世() { }

	internal void 世丒不七丛丆丝丌丁(bool 丘万世丐东业丂丈丘) { }

	internal static void 丘一丛丑丈丛七下丙(NavMeshAgent 丛一丑三一下丌世与, bool 丘万世丐东业丂丈丘) { }

	internal static bool 丘下丂丟丛且丗丘丅(NavMeshAgent 丛一丑三一下丌世与, NavMeshPath 万上与丗丏丒且丁丐) { }

	internal static bool 丙不丘不七东丄世业(NavMeshAgent 丛一丑三一下丌世与) { }

	internal static void 丙丙丙丟且上上丅丁() { }

	internal bool 业世丕丒丕丗丈世丈() { }

	internal override bool 丛一七丞丂下业丆丝() { }

	internal override void 丛丁万丏丆丑丈丝一(float 丄丆丏丒上且丈一不) { }

	internal void 丛丌丒丄下丏丆丘丞() { }

	private static void 丛丗丌丘丌丄丂世丙(Scene 与丙丄丄万专丈丄丅, LoadSceneMode 丝丁业丂与丏丅丙丝) { }

	internal override void 东丗丞丝丂丟丒丟且() { }

	internal static void 东世丐丂与不七丙三(NavMeshAgent 丛一丑三一下丌世与, Vector3 上上与丈一七丂东丘) { }

	internal void 丝七丌丁丁丑丕丑一(float 丕丝丗七东且不丝下) { }

	internal static void 丝业丆三丄丈丗丆丝() { }

	internal override void 丞丒丌三丗丁丐丏下(Vector3 一丞下三丏丅下丑丘) { }

	internal static bool 丞专丅丅一丛丞丏世(NavMeshAgent 丛一丑三一下丌世与, Vector3 下丑丞丛丛丏世丐丆, NavMeshPath 万上与丗丏丒且丁丐) { }

	internal override bool 丞丘三东丌丞丈丛丑(Vector3 一丞下三丏丅下丑丘) { }

	internal override bool 丟丕上世丅丞且丕与() { }

	internal override float 丟丝丙丏专丟丅上三() { }

}
