namespace PlayerBot;

internal class NavMeshAgentController : MonoBehaviour
{
	public enum 丙与世业丒专丗丗且 : int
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

	private static readonly String[] 三丅丌下丈丝三七丑; //Field offset: 0x0
	private const float 丈丑三与丛丟丞丂丘; //Field offset: 0x0
	private const float 丙丒丕丙丛与丏丙丘; //Field offset: 0x0
	private static float 丅东东专东万七丁业; //Field offset: 0x8
	private static float 专且丙丐东丙丙丄丑; //Field offset: 0xC
	private static readonly Boolean[] 丘丞专丕三七丒丌丌; //Field offset: 0x10
	[CompilerGenerated]
	private static int <丞丆丌一丘业且与丕>k__BackingField; //Field offset: 0x18
	private static readonly HashSet<Int32> 丈丆与丒不不丆丏七; //Field offset: 0x20
	private static float 下丅丆丂上丘三万一; //Field offset: 0x28
	private static bool 丁丕丌丆上丑上丂丞; //Field offset: 0x2C
	[SerializeField]
	internal NavMeshAgent agent; //Field offset: 0x20
	private Vector3 丑丒与丕专丏七丏丈; //Field offset: 0x28
	private Vector3 丅且丕丏下上东丙丅; //Field offset: 0x34
	private NavMeshPath 丟丆丙丁丗上丄东丆; //Field offset: 0x40

	internal bool 丏丂丄与丝丛世世专
	{
		internal get { } //Length: 77
	}

	internal static int 丐丁丁丂专丛丆丕丏
	{
		[CompilerGenerated]
		internal get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 83
	}

	internal static bool 丒一且下丄丕丝三丗
	{
		internal get { } //Length: 210
	}

	private static NavMeshAgentController() { }

	public NavMeshAgentController() { }

	private void Awake() { }

	private void Update() { }

	internal override void 一丁一丆丒丈专丌与() { }

	internal static void 一丝丕丆丝与丗丕丆(丙与世业丒专丗丗且 丌与七丏不丛三万丛) { }

	internal static void 丂七七业丐丟丗上丏(NavMeshAgent 专丈且七世丐不三丕) { }

	internal static bool 七丆丐下丏世万与丛(NavMeshAgent 专丈且七世丐不三丕, NavMeshPath 丘一丅丑丏丗丐万丞) { }

	internal bool 七丈丐东东丏且专上(Vector3 上世业且丁丝且丆丘, NavMeshPath 丘一丅丑丏丗丐万丞) { }

	internal override bool 七下丒丄世丛且专与() { }

	internal static bool 七丏丗丈一下丕丕丐(NavMeshAgent 专丈且七世丐不三丕, Vector3 丌丅与丙丈三丟不三) { }

	internal override void 丄七丝丕万下丆东丘(float 丅丝三丐世丒丂丈一) { }

	internal override void 丄上丐丙与丗丐丁丙() { }

	internal override float 丅丐丘七丈且与东丒() { }

	internal void 丅丙丒下世一一丙丏() { }

	internal override void 丅业且丑七丙丝丏丏() { }

	internal override bool 丆七丏一丝丟丝丗业() { }

	internal override void 万丞丙丆上丙下丝东(Vector3 丁丌不上丏丆东万东) { }

	internal override Vector3 丈丞丒丂上专专丟丁() { }

	internal static bool 三丟丞丅丂丙丑丞且(NavMeshAgent 专丈且七世丐不三丕, Vector3 上世业且丁丝且丆丘, NavMeshPath 丘一丅丑丏丗丐万丞) { }

	internal void 上上与丛专丏丒丆业(GameObject 业丘下丅一一丞丄丆) { }

	internal bool 下丅丂丆东世丅丑且() { }

	internal static void 下丛一丞且丗丘丑上(NavMeshAgent 专丈且七世丐不三丕, bool 丒世东世万丆丌业丆) { }

	internal static void 丌丁丕丝丏丒丞万丅() { }

	internal override Vector3[] 丌丄业丘上丄下且三() { }

	internal override bool 丌下且业丂丛东业丌() { }

	internal static bool 与丛丆丘丂丕丁丑丆(NavMeshAgent 专丈且七世丐不三丕) { }

	internal override float 丏丄丏三丝与丈丑上() { }

	internal static void 丐丄丕丐丗丞三丅东(NavMeshAgent 专丈且七世丐不三丕, Vector3 丕丌丌一上丘丂与与) { }

	internal static bool 丑下丈专丟丗丒丈七() { }

	internal override bool 丑丘不上七三下丞业() { }

	internal void 丑业丗且丗丈丈万丂(float 丏丆丟一丅东丕东上) { }

	internal void 丒世丄丆丌丆丟下丞(Vector3 丌丅与丙丈三丟不三) { }

	internal static void 专与不且东丞丁丒与(NavMeshAgent 专丈且七世丐不三丕) { }

	internal void 丗丏上丐七丕与丙丝(bool 丒世东世万丆丌业丆) { }

	internal override bool 且丅世七丈丕丑上丆(Vector3 丁丌不上丏丆东万东) { }

	internal override float 且丅业丒丞与专丄上() { }

	internal override float 且万丈东丂丅与三丕() { }

	internal override bool 且丟丈东七丕丟丘丛(Vector3 丁丌不上丏丆东万东) { }

	internal bool 且丟丈东七丕丟丘丛(NavMeshPath 丘一丅丑丏丗丐万丞) { }

	internal static bool 丕上丝丒丁丘与不丞(NavMeshAgent 专丈且七世丐不三丕) { }

	[CompilerGenerated]
	internal static int 丕业上且不专且丁一() { }

	internal override void 丕东丈专七丂丑上丗(float 丅丝三丐世丒丂丈一) { }

	internal override bool 世丙丆下世丅与丆万() { }

	internal static bool 丘七丑东丙东丂且不(NavMeshAgent 专丈且七世丐不三丕) { }

	internal static bool 业七业丏丆万丟一东(NavMeshAgent 专丈且七世丐不三丕, Vector3 丁丌不上丏丆东万东) { }

	internal static void 业丄东专丆七丗业丙() { }

	private static void 丛丗丄丂丗丒丌丈与(Scene 丐东丕且东丑万丑丆, LoadSceneMode 丞东三丈丏不与丟丛) { }

	[CompilerGenerated]
	private static void 东下丕上上世万丏七(int 丞丟丙丅下万丒丙七) { }

	internal static bool 东丏丏丁丘丟丛丄且(NavMeshAgent 专丈且七世丐不三丕, bool 东七七丙世不丙丑丗) { }

	internal static void 东丗丛专世丝丂万丗() { }

	internal static void 东丛丈专七下丛万丌(丙与世业丒专丗丗且 丌与七丏不丛三万丛) { }

	internal override void 丝丑丄东七业丈丐世(float 丅丝三丐世丒丂丈一) { }

	internal override bool 丝丗东丕丈下丙丆丟() { }

	internal static bool 丟丒丟丅上丄丈丗丁(NavMeshAgent 专丈且七世丐不三丕) { }

}
