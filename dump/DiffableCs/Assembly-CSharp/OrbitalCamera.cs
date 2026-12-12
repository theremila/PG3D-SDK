//Type is in global namespace

internal sealed class OrbitalCamera : PGBehaviour, 且丘丘下一丄丛丂丆
{
	public static OrbitalCamera instance; //Field offset: 0x0
	public Camera camera; //Field offset: 0x50
	public Transform pivot; //Field offset: 0x58
	public DragGesture dragGesture; //Field offset: 0x60
	public PinchGesture pinchGesture; //Field offset: 0x68
	public float rotateSensitivity; //Field offset: 0x70
	public float minZoomValue; //Field offset: 0x74
	public float maxZoomValue; //Field offset: 0x78
	private float 丈丝万丝丟丄丕专与; //Field offset: 0x7C
	private float 万丕丟三丌丙万上丄; //Field offset: 0x80
	private bool 丂丗丛一且丌丌一上; //Field offset: 0x84
	private float 丙丗丘一丗丄丘丕业; //Field offset: 0x88
	private float 丏丈且丁三且丐不上; //Field offset: 0x8C
	private bool 丘丏丞七丙丟丁丂丂; //Field offset: 0x90
	private Quaternion 丈丝丕万丗上东丄不; //Field offset: 0x94
	private float 丅丒七丁世丈丝丆东; //Field offset: 0xA4
	private GameObject 东丅丝不专上与丛丕; //Field offset: 0xA8

	public override Transform 丂丄丈丈丙丐丝下业
	{
		 get { } //Length: 7
	}

	public static float 丐业丐丒丛丏专丂丐
	{
		 get { } //Length: 171
		 set { } //Length: 140
	}

	public float 丑丄丄专丈丄丒丝下
	{
		 get { } //Length: 6
		 set { } //Length: 146
	}

	public OrbitalCamera() { }

	private void Awake() { }

	public override Transform get_CameraTransform() { }

	public float get_ZoomValue() { }

	public static float get_ZoomValue01() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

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

	private void 丘上业且丌丈丕丌万() { }

	private void 业丛下丞下丙丑丌丁() { }

}
