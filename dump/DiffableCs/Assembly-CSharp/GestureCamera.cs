//Type is in global namespace

internal sealed class GestureCamera : PGBehaviour, 丆业且七业业丂丂东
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
	private float 丛丙丏世丅丙丙丈下; //Field offset: 0xA0
	public bool isClanWar; //Field offset: 0xA4
	[Range(0, 1)]
	[SerializeField]
	internal float minZoomForTopDownView; //Field offset: 0xA8
	internal bool 丁三丐丟丑丑专丘与; //Field offset: 0xAC
	internal bool 丈丞丄一丒丝东下丝; //Field offset: 0xAD
	private float 丆丞丕丑丟与一丛且; //Field offset: 0xB0
	private GameObject 丞丕丁丅上丁丞业不; //Field offset: 0xB8
	private Vector3 万丙丝且丘丄业丂丛; //Field offset: 0xC0
	private float 丐丂丕丂七丗七不丕; //Field offset: 0xCC
	private bool 丏三丐丙丂丕丌东丕; //Field offset: 0xD0
	private float 丙丁丌不三丑丂不丞; //Field offset: 0xD4
	private float 不丂丕丗丌丅东丞丄; //Field offset: 0xD8
	private bool 丞丂丈且七专丈三丁; //Field offset: 0xDC
	private Vector3 丛丌丄且专丐丞七一; //Field offset: 0xE0
	private float 专不丟丅丑丏万三七; //Field offset: 0xEC
	private bool 丝上丗丄专丅丒下一; //Field offset: 0xF0
	private Quaternion 七丒丛一丘丟丐下丁; //Field offset: 0xF4
	private bool 三下万丈丌且丘丘丗; //Field offset: 0x104
	private Quaternion 丌丅专三丞专丈不丟; //Field offset: 0x108
	private float 一下丝丛一与丌丌一; //Field offset: 0x118

	public override Transform 与丛丒与丝不丈丌丄
	{
		 get { } //Length: 7
	}

	public static float 丑丐世丗丆丘不世丗
	{
		 get { } //Length: 183
		 set { } //Length: 146
	}

	public float 丘丘一丂东业丗下一
	{
		 get { } //Length: 9
		 set { } //Length: 1147
	}

	public Vector3 业丕丏丕丟丈丛丆丛
	{
		 get { } //Length: 71
		 set { } //Length: 128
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

	public void set_Position(Vector3 丞丟丟上七丗不下丐) { }

	public void set_ZoomValue(float 丞丟丟上七丗不下丐) { }

	public static void set_ZoomValue01(float 丞丟丟上七丗不下丐) { }

	public override void SmoothMove(Vector3 三三丟丝丕丝上丕专, float 丛丌万不丌东丗专世) { }

	public override void SmoothRotate(Quaternion 上一业且丈丈丂丏丅, float 一下丝丛一与丌丌一) { }

	public override void SmoothRotate(Vector3 丟不丝丕丆丏丞丟一, float 一下丝丛一与丌丌一) { }

	public override void SmoothRotateX(Vector3 丟不丝丕丆丏丞丟一, float 一下丝丛一与丌丌一) { }

	public override void SmoothRotateY(Vector3 丟不丝丕丆丏丞丟一, float 一下丝丛一与丌丌一) { }

	public override void SmoothZoom(float 专丕丐上丑上丏东下, float 丑丛丘丌上丑丕丘丄) { }

	private void 丄一一丄丞丘丟七东() { }

	private void 万不丆丈丒丏丆丐上() { }

	private void 万丟专专丟丆丒丄丛() { }

	private void 上专三丐下一丘专丆() { }

	private void 丙丄丘专丞七丑丙丘() { }

	internal Vector3 丛七丝丑丙七丐与丑(Vector2 且三丏丂东丕上专七, bool 丁不丘丅丗丒丞丛业 = false) { }

	internal void 东丗丝丏上业丒丈丟(Vector3 三下丁七丕一丒上丄) { }

	private void 丟一丐丕下丅专丛下() { }

	internal Vector3 丟丏丕东丅丏丗下东(Vector3 丛丌丄且专丐丞七一) { }

	private void 丟丟丟丆且丌世业丄() { }

}
