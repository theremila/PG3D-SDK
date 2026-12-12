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

	private class 丂丕七丞丕丏丄丁七
	{
		internal Vector3 上丁丄东专丅丂丏下; //Field offset: 0x10
		internal Vector2[] 一丟丏丐丏丗且丌丛; //Field offset: 0x20
		internal bool 丝丒且丟丕丟且一与; //Field offset: 0x28

		public 丂丕七丞丕丏丄丁七() { }

	}

	[CompilerGenerated]
	private sealed class 七东东上下下不丏万
	{
		public Vector3 currentPosition; //Field offset: 0x10

		public 七东东上下下不丏万() { }

		internal int 一丕三丙世且丘万丟(Vector2 point1, Vector2 point2) { }

	}

	[CompilerGenerated]
	private sealed class 专丌七与下丛丘丘丌
	{
		public Vector3 pos; //Field offset: 0x10
		public Comparison<Vector2> <>9__0; //Field offset: 0x20
		public Comparison<Vector2> <>9__1; //Field offset: 0x28

		public 专丌七与下丛丘丘丌() { }

		internal int 丄上不丌且丌丌上一(Vector2 point1, Vector2 point2) { }

		internal int 丒丂丄丈丅万丘下丝(Vector2 point1, Vector2 point2) { }

	}

	private ControlSizeController 丆丒丐三一丛专丄丝; //Field offset: 0x20
	private Area[] 且丛世丒丝一七丗丞; //Field offset: 0x28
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

	internal bool 丁专三丕丟丘丁万丛(Vector3 上丁丄东专丅丂丏下, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, out Vector2[] 一丟丏丐丏丗且丌丛, bool 丞丄一一丐世丞丗丁 = true) { }

	private 丂丕七丞丕丏丄丁七 七丑丁且业丙专丟丈(Vector3 丂丐丗七丗丁专丂一, Vector3 丌丅与丙丈三丟不三, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 与丑丈上且丐一丈东, bool 万不丐专三丝不万丞 = false) { }

	internal bool 万与丝丈丅专丞且丈(Vector3 上丁丄东专丅丂丏下, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, out Vector2[] 一丟丏丐丏丗且丌丛, bool 丞丄一一丐世丞丗丁 = true) { }

	private 丂丕七丞丕丏丄丁七 上世丐丏丈丂业业东(Vector3 丌丅与丙丈三丟不三, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 三万丞丟丘丅一丝一) { }

	internal Vector3 丌丙丌与丌丘丘丄一(Vector3 上丁丄东专丅丂丏下, Vector3 与丒丝丕丏丂丆丐丘, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 丞丄一一丐世丞丗丁 = true) { }

	internal Vector3 不世上七且三丒且一(Vector3 上丁丄东专丅丂丏下, Vector3 与丒丝丕丏丂丆丐丘, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 丞丄一一丐世丞丗丁 = true) { }

	internal Vector3 丐丁丆丐专三且丟丌(Vector3 丌丅与丙丈三丟不三, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 三万丞丟丘丅一丝一) { }

	private bool 丐七一不丙不丞丒业(Vector3 上丁丄东专丅丂丏下, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 三万丞丟丘丅一丝一, out Vector2[] 一丟丏丐丏丗且丌丛, bool 丞丄一一丐世丞丗丁 = true) { }

	private Vector3 丗丈东一丈丂丙丒丙(丂丕七丞丕丏丄丁七 上丗丝万七丅丏万且, Vector3 世丏下下不一一东丑, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 三万丞丟丘丅一丝一, bool 丞丄一一丐世丞丗丁) { }

	private Vector3 丗丐不业丑丗丟且丁(Vector3 上丁丄东专丅丂丏下, Vector3 与丒丝丕丏丂丆丐丘, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 三万丞丟丘丅一丝一, bool 丞丄一一丐世丞丗丁 = true) { }

	internal bool 世丘丁丗七丘七上丟(Vector3 丌丅与丙丈三丟不三, float 万丘三一丕万业丂不, Vector3 丏上丗七丙丈下丑上, bool 三万丞丟丘丅一丝一) { }

}
