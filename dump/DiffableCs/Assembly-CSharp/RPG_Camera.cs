//Type is in global namespace

public class RPG_Camera : PGBehaviour
{
	internal struct 丈下专丁丈下丒一丅
	{
		public Vector3 专一丞丐万丕丟丟不; //Field offset: 0x0
		public Vector3 与丈与七丅丄上丅业; //Field offset: 0xC
		public Vector3 丛世丈业丌丒丏丐丘; //Field offset: 0x18
		public Vector3 丗丑三丑七专业上丙; //Field offset: 0x24

	}

	public static RPG_Camera instance; //Field offset: 0x0
	private static float 丈丙丞业丁丞丞丂丏; //Field offset: 0x8
	private static float 丞专上丗下丌丟万不; //Field offset: 0xC
	private static float 三与一丙丏丈丆丈丗; //Field offset: 0x10
	private static float 丁业专上丝且世丝丘; //Field offset: 0x14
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
	private float 丌丙丙丌丒丟丕上丄; //Field offset: 0x84
	public bool isDragging; //Field offset: 0x88
	private Vector3 东下上丈且丛丛丁丟; //Field offset: 0x8C
	public float desiredDistance; //Field offset: 0x98
	public float offsetMaxDistance; //Field offset: 0x9C
	public float offsetY; //Field offset: 0xA0
	public float lastDistance; //Field offset: 0xA4
	public float mouseX; //Field offset: 0xA8
	public float deltaMouseX; //Field offset: 0xAC
	private float 不丏丁丝且丘丟丌丏; //Field offset: 0xB0
	private float 与丞七一丛丟丄三丌; //Field offset: 0xB4
	public float mouseY; //Field offset: 0xB8
	public float mouseYSmooth; //Field offset: 0xBC
	private float 上一丐丟下丁丝一丛; //Field offset: 0xC0
	private float 业世丄丘上丆丟丟丕; //Field offset: 0xC4
	private float 丟丙三丁七丂丑丝丏; //Field offset: 0xC8
	private float 世丅丂丏上上与一丟; //Field offset: 0xCC
	private bool 丑丒三下丆丘下丟丈; //Field offset: 0xD0
	private bool 丅丅丒丝万丄丒丄丒; //Field offset: 0xD1
	public Vector2 controlVector; //Field offset: 0xD4
	public Vector3 curTargetEulerAngles; //Field offset: 0xDC
	private RaycastHit 丗上一丁业丈上丞丛; //Field offset: 0xE8
	private float 业丅丆丗丘丞丏东丟; //Field offset: 0x114
	public LayerMask collisionLayer; //Field offset: 0x118

	public RPG_Camera() { }

	private void Awake() { }

	public static void CameraSetup() { }

	public 丈下专丁丈下丒一丅 GetClipPlaneAt(Vector3 丌丅与丙丈三丟不三) { }

	private void OnDestroy() { }

	public void RotateWithCharacter() { }

	private void Start() { }

	private void Update() { }

	public void UpdateMouseX() { }

	private void 丂下丙丒丐丑专一丞() { }

	private float 七丐丕丛丅不业丂丗(Vector3 且丆丑不丄且丂东与, Vector3 丌丆丆丘丞丁一丘且) { }

	private void 丄丄丗丟丂专丑且丙() { }

	private void 丑丝下一丛三丝丏丞() { }

	private bool 且丂专且世万丞丅丐(RaycastHit 丙丟丑丒丙丛丝且丒) { }

	private Vector3 丕且丐丗专一专丟一(float 与丄丕丟丟万丙专七, float 丐且不丂丑丒丐丞丆, float 丅不七丛丁丒丗丄丅) { }

	private float 业专不专东丞与东丅(float 丏东丞丗丈七丁丐万, float 万上丁丕丆丟不三丙, float 丛丆丗专丗一世丙专) { }

}
