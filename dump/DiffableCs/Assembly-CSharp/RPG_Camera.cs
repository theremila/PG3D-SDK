//Type is in global namespace

public class RPG_Camera : PGBehaviour
{
	internal struct 丘丏丐丐丐丛丝丗世
	{
		public Vector3 丕世三丘丘世丌万丘; //Field offset: 0x0
		public Vector3 丝丌丈丞丂丟丛丆与; //Field offset: 0xC
		public Vector3 七业丒丒丄丙丁丑业; //Field offset: 0x18
		public Vector3 丅丄丏丄与丝丒丒上; //Field offset: 0x24

	}

	public static RPG_Camera instance; //Field offset: 0x0
	private static float 丁丐丏丅世丐丟业丏; //Field offset: 0x8
	private static float 三且丐下丆业丗一丑; //Field offset: 0xC
	private static float 业丕下丟不丆丄丘丄; //Field offset: 0x10
	private static float 丑丐丟一丄丅丗丑且; //Field offset: 0x14
	[HideInInspector]
	public static Camera cam; //Field offset: 0x18
	public Transform cameraPivot; //Field offset: 0x50
	public float TimeRotationCam; //Field offset: 0x58
	public float distance; //Field offset: 0x5C
	public float distanceMin; //Field offset: 0x60
	public float distanceMax; //Field offset: 0x64
	public float mouseSpeed; //Field offset: 0x68
	public float mouseScroll; //Field offset: 0x6C
	public float mouseSmoothingFactor; //Field offset: 0x70
	public float camDistanceSpeed; //Field offset: 0x74
	public float camBottomDistance; //Field offset: 0x78
	public float firstPersonThreshold; //Field offset: 0x7C
	public float characterFadeThreshold; //Field offset: 0x80
	private float 丞不三丕一丞丑丅丞; //Field offset: 0x84
	public bool isDragging; //Field offset: 0x88
	private Vector3 丒世丑上不丝且不专; //Field offset: 0x8C
	public float desiredDistance; //Field offset: 0x98
	public float offsetMaxDistance; //Field offset: 0x9C
	public float offsetY; //Field offset: 0xA0
	public float lastDistance; //Field offset: 0xA4
	public float mouseX; //Field offset: 0xA8
	public float deltaMouseX; //Field offset: 0xAC
	private float 七丗丁丐丁且万丙丕; //Field offset: 0xB0
	private float 丂不丒丘丏丝丕七丒; //Field offset: 0xB4
	public float mouseY; //Field offset: 0xB8
	public float mouseYSmooth; //Field offset: 0xBC
	private float 与丛丑东丁且丟丏丟; //Field offset: 0xC0
	private float 上丟丙丏丗丒丁丏丘; //Field offset: 0xC4
	private float 丕且不丈三世与丙不; //Field offset: 0xC8
	private float 丗丙丛丛丄丏丌且三; //Field offset: 0xCC
	private bool 业下与与丞丒东丗七; //Field offset: 0xD0
	private bool 丅丝丈且丂丗与丁下; //Field offset: 0xD1
	public Vector2 controlVector; //Field offset: 0xD4
	public Vector3 curTargetEulerAngles; //Field offset: 0xDC
	private RaycastHit 丈丅丟丛与一与不丝; //Field offset: 0xE8
	private float 丅丞丅丕丘与丟且万; //Field offset: 0x114
	public LayerMask collisionLayer; //Field offset: 0x118

	public RPG_Camera() { }

	private void Awake() { }

	public static void CameraSetup() { }

	public 丘丏丐丐丐丛丝丗世 GetClipPlaneAt(Vector3 丝不丗丙丏丌万丌丂) { }

	private void OnDestroy() { }

	public void RotateWithCharacter() { }

	private void Start() { }

	private void Update() { }

	public void UpdateMouseX() { }

	private void 丁丑一丐丘丟丁丗世() { }

	private void 不万丄丞丙上一丞与() { }

	private bool 丏丆丗丛丒丟业下三(RaycastHit 业丞丑丂丅丁丘上下) { }

	private void 丒与丁丛上丐七丘丛() { }

	private Vector3 丒丛丘专丟丈丕世丁(float 下七丂丌东丗万丞不, float 丈丑丗丌七下丈丏丘, float 丑丏丗丙丄丏丁不且) { }

	private float 丒丞与一丛丑且东且(float 丞万丐丏万世下丅丕, float 丘世丁丑丁世东三丌, float 丄与丄丅丕世丝丆七) { }

	private float 且丘且一丘丁丝七丂(Vector3 七丆业专丒丌丌丏丄, Vector3 丄丗丈万丆丅丅丏不) { }

}
