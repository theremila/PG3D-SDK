//Type is in global namespace

internal sealed class ScreenZonesController : MonoBehaviour
{
	private class Area
	{
		public Transform TopLeft; //Field offset: 0x10
		public Transform BottomRight; //Field offset: 0x18
		public bool LeftHanded; //Field offset: 0x20
		public bool RightHanded; //Field offset: 0x21
		public GameObject Indication; //Field offset: 0x28

		public Area() { }

	}

	[CompilerGenerated]
	private sealed class 丆丁丑丈且丛且三专
	{
		public Vector3 currentPosition; //Field offset: 0x10

		public 丆丁丑丈且丛且三专() { }

		internal int 丞丘丒下与丅东一一(Vector2 point1, Vector2 point2) { }

	}

	[CompilerGenerated]
	private sealed class 丏丙一丄下业丈东丘
	{
		public Vector3 pos; //Field offset: 0x10
		public Comparison<Vector2> <>9__0; //Field offset: 0x20
		public Comparison<Vector2> <>9__1; //Field offset: 0x28

		public 丏丙一丄下业丈东丘() { }

		internal int 与丆丌丈一七丑丁下(Vector2 point1, Vector2 point2) { }

		internal int 丗丏丁丞丌丝与丈一(Vector2 point1, Vector2 point2) { }

	}

	private class 丕丄下且业万万且东
	{
		internal Vector3 三三丟丝丕丝上丕专; //Field offset: 0x10
		internal Vector2[] 丂丛业不丏上丒东不; //Field offset: 0x20
		internal bool 东丂丘丏与且丞不丏; //Field offset: 0x28

		public 丕丄下且业万万且东() { }

	}

	private ControlSizeController 丌丁与丅上丆丆与七; //Field offset: 0x20
	private Area[] 丂东东不丞丞三丝丁; //Field offset: 0x28
	[SerializeField]
	private GameObject ZoneBottonRight; //Field offset: 0x30
	[SerializeField]
	private GameObject ZoneTopLeft; //Field offset: 0x38
	[SerializeField]
	private Area[] Restricted; //Field offset: 0x40
	[SerializeField]
	private Area MapZone; //Field offset: 0x48
	[SerializeField]
	private Area ArsenalZone; //Field offset: 0x50

	public ScreenZonesController() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Update() { }

	internal Vector3 丆七丗专丑丏丞丕且(Vector3 丝不丗丙丏丌万丌丂, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丘专丅丘丐丄且丂不) { }

	internal Vector3 三丌丈丁下丗丈丈世(Vector3 三三丟丝丕丝上丕专, Vector3 万丄丁丂丅世上丒东, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丈丂丘丙业丟且丙丈 = true) { }

	internal bool 上丗与丏丈不丅与丌(Vector3 丝不丗丙丏丌万丌丂, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丘专丅丘丐丄且丂不) { }

	private bool 不丝丝丑一丁丝下丁(Vector3 三三丟丝丕丝上丕专, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丘专丅丘丐丄且丂不, out Vector2[] 丂丛业不丏上丒东不, bool 丈丂丘丙业丟且丙丈 = true) { }

	internal Vector3 丏一且丗上一丕万与(Vector3 三三丟丝丕丝上丕专, Vector3 万丄丁丂丅世上丒东, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丈丂丘丙业丟且丙丈 = true) { }

	private 丕丄下且业万万且东 且丛一下丄丏丗业丐(Vector3 丘上丌万三丛丛一且, Vector3 丝不丗丙丏丌万丌丂, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丈丐且丟丑丞丕三丑, bool 丟不七东丟三丞下东 = false) { }

	private Vector3 丕丝不丂丙业丈丒丒(Vector3 三三丟丝丕丝上丕专, Vector3 万丄丁丂丅世上丒东, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丘专丅丘丐丄且丂不, bool 丈丂丘丙业丟且丙丈 = true) { }

	private 丕丄下且业万万且东 丘丕三一丒丌下专丅(Vector3 丝不丗丙丏丌万丌丂, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丘专丅丘丐丄且丂不) { }

	internal bool 业丆丞丒丐下东丈丐(Vector3 三三丟丝丕丝上丕专, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, out Vector2[] 丂丛业不丏上丒东不, bool 丈丂丘丙业丟且丙丈 = true) { }

	internal bool 丛且与世丏世丏万丙(Vector3 三三丟丝丕丝上丕专, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, out Vector2[] 丂丛业不丏上丒东不, bool 丈丂丘丙业丟且丙丈 = true) { }

	private Vector3 丞业东丛丁丛丁丑丌(丕丄下且业万万且东 丗不专下丒丗丞丝丄, Vector3 三丗丕上七丐与丏丏, float 丂丘丟丂丁丐三不丕, Vector3 丂不丆丏丏一专丁丏, bool 丘专丅丘丐丄且丂不, bool 丈丂丘丙业丟且丙丈) { }

}
