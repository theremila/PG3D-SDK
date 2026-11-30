//Type is in global namespace

internal sealed class OrbitalCamera : PGBehaviour, 丆业且七业业丂丂东
{
	public static OrbitalCamera instance; //Field offset: 0x0
	public Camera camera; //Field offset: 0x50
	public Transform pivot; //Field offset: 0x58
	public DragGesture dragGesture; //Field offset: 0x60
	public PinchGesture pinchGesture; //Field offset: 0x68
	public float rotateSensitivity; //Field offset: 0x70
	public float minZoomValue; //Field offset: 0x74
	public float maxZoomValue; //Field offset: 0x78
	private float 丛丙丏世丅丙丙丈下; //Field offset: 0x7C
	private float 丐丂丕丂七丗七不丕; //Field offset: 0x80
	private bool 丟丐丞丙不丑丂且丌; //Field offset: 0x84
	private float 丙丟三世丙业专丈丏; //Field offset: 0x88
	private float 丆丁丟且业三上丂世; //Field offset: 0x8C
	private bool 三丝丅丛丞三万丏丂; //Field offset: 0x90
	private Quaternion 上一业且丈丈丂丏丅; //Field offset: 0x94
	private float 一下丝丛一与丌丌一; //Field offset: 0xA4
	private GameObject 丞丕丁丅上丁丞业不; //Field offset: 0xA8

	public override Transform 与丛丒与丝不丈丌丄
	{
		 get { } //Length: 7
	}

	public static float 丑丐世丗丆丘不世丗
	{
		 get { } //Length: 171
		 set { } //Length: 140
	}

	public float 丘丘一丂东业丗下一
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

	private void 丙丄丘专丞七丑丙丘() { }

	internal Vector3 丛七丝丑丙七丐与丑(Vector2 且三丏丂东丕上专七, bool 丁不丘丅丗丒丞丛业 = false) { }

}
