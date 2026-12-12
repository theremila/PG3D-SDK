//Type is in global namespace

internal sealed class GestureCamera : PGBehaviour, 且丘丘下一丄丛丂丆
{
	public static GestureCamera instance; //Field offset: 0x0
	public Camera camera; //Field offset: 0x50
	public Transform pivot; //Field offset: 0x58
	public DragGesture dragGesture; //Field offset: 0x60
	public PinchGesture pinchGesture; //Field offset: 0x68
	public RotateGesture rotateGesture; //Field offset: 0x70
	public Vector3 cameraMoveStart; //Field offset: 0x78
	public bool limitByRadius; //Field offset: 0x84
	public float Radius; //Field offset: 0x88
	public Vector3 cameraMoveRect; //Field offset: 0x8C
	public float minZoomValue; //Field offset: 0x98
	public float maxZoomValue; //Field offset: 0x9C
	private float 丈丝万丝丟丄丕专与; //Field offset: 0xA0
	public bool isClanWar; //Field offset: 0xA4
	[Range(0, 1)]
	[SerializeField]
	internal float minZoomForTopDownView; //Field offset: 0xA8
	internal bool 七不世丞丆专丛丏丕; //Field offset: 0xAC
	internal bool 丛丄丕丁上丕丛且丘; //Field offset: 0xAD
	private float 丁且且与世世丝下业; //Field offset: 0xB0
	private GameObject 东丅丝不专上与丛丕; //Field offset: 0xB8
	private Vector3 丘丆丙业丛丈不丙丌; //Field offset: 0xC0
	private float 万丕丟三丌丙万上丄; //Field offset: 0xCC
	private bool 丈业丑三一万丄且丕; //Field offset: 0xD0
	private float 与一丆且丕丙不世不; //Field offset: 0xD4
	private float 丆丗不不且丑一东与; //Field offset: 0xD8
	private bool 丙丐丛丘丏丝丘丑七; //Field offset: 0xDC
	private Vector3 丂丕上上且丕上七丟; //Field offset: 0xE0
	private float 丐一丟丆业三丈且丕; //Field offset: 0xEC
	private bool 三丝上丆丗丞丁不东; //Field offset: 0xF0
	private Quaternion 一丂与丟丂丅丁丟丄; //Field offset: 0xF4
	private bool 一七一世下一丞丒且; //Field offset: 0x104
	private Quaternion 丘七丘世万丞与业丅; //Field offset: 0x108
	private float 丅丒七丁世丈丝丆东; //Field offset: 0x118

	public override Transform 丂丄丈丈丙丐丝下业
	{
		 get { } //Length: 7
	}

	public Vector3 七丆丐东丂丌丅丈丅
	{
		 get { } //Length: 71
		 set { } //Length: 128
	}

	public static float 丐业丐丒丛丏专丂丐
	{
		 get { } //Length: 183
		 set { } //Length: 146
	}

	public float 丑丄丄专丈丄丒丝下
	{
		 get { } //Length: 9
		 set { } //Length: 1147
	}

	public GestureCamera() { }

	private void Awake() { }

	public override Transform get_CameraTransform() { }

	public Vector3 get_Position() { }

	public float get_ZoomValue() { }

	public static float get_ZoomValue01() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_Position(Vector3 丞丟丙丅下万丒丙七) { }

	public void set_ZoomValue(float 丞丟丙丅下万丒丙七) { }

	public static void set_ZoomValue01(float 丞丟丙丅下万丒丙七) { }

	public override void SmoothMove(Vector3 上丁丄东专丅丂丏下, float 丛丞丌一丒且丑丛丈) { }

	public override void SmoothRotate(Quaternion 丈丝丕万丗上东丄不, float 丅丒七丁世丈丝丆东) { }

	public override void SmoothRotate(Vector3 与东丐丆丅丅下丑丈, float 丅丒七丁世丈丝丆东) { }

	public override void SmoothRotateX(Vector3 与东丐丆丅丅下丑丈, float 丅丒七丁世丈丝丆东) { }

	public override void SmoothRotateY(Vector3 与东丐丆丅丅下丑丈, float 丅丒七丁世丈丝丆东) { }

	public override void SmoothZoom(float 丈丈上丛专世且不一, float 万一丏三丕业三下丙) { }

	internal Vector3 一丈丙丒丝不丑丕七(Vector2 丆与丛丟丞丒丅丐丈, bool 丄业丏且丛万万丏丂 = false) { }

	private void 不丌东三丙万三七一() { }

	internal Vector3 丕丗丑七三与不丂丛(Vector3 丂丕上上且丕上七丟) { }

	private void 世丛七与与丈丕下丈() { }

	private void 世丞丟且丗丁丝丑万() { }

	private void 丘上业且丌丈丕丌万() { }

	internal void 业丐丝丌世一丑世七(Vector3 丈丈丄东上七丁与三) { }

	private void 业丛下丞下丙丑丌丁() { }

	private void 东丕丘业业一丌丅万() { }

	private void 丞丏专丆丝丘丒丌丂() { }

}
