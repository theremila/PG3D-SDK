//Type is in global namespace

public class TrainObject : MonoBehaviour
{
	[HideInInspector]
	public float allPathProgress; //Field offset: 0x20
	public float wheelsSpeed; //Field offset: 0x24
	public Single[] forwardSpeed; //Field offset: 0x28
	internal float 且丂与业不与丈业与; //Field offset: 0x30
	[HideInInspector]
	public float backwardSpeed; //Field offset: 0x34
	public float accelerationSpeed; //Field offset: 0x38
	public bool isMoving; //Field offset: 0x3C
	public bool movingBackward; //Field offset: 0x3D
	private int 丆丐丘业丄丝丌不丝; //Field offset: 0x40
	public float startRotateDist; //Field offset: 0x44
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丝上丙丂东丕丑与三; //Field offset: 0x58
	private float 丌与丒丐丌万丗丏且; //Field offset: 0x5C
	public float detectRaduis; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x68
	public AudioClip startMoveSound; //Field offset: 0x70
	public AudioClip stopMoveSound; //Field offset: 0x78
	public AudioClip startAttackSound; //Field offset: 0x80
	public AudioClip attackSound; //Field offset: 0x88
	public GameObject moveSoundGameObject; //Field offset: 0x90
	private AudioSource 丏丁且下三丗丏七丕; //Field offset: 0x98
	private bool 丙丏与丏丛丐东丏丐; //Field offset: 0xA0
	internal TrainPathController 丈上丙一丆丕丗丞上; //Field offset: 0xA8
	protected float 丞丑丟丂业丘七东业; //Field offset: 0xB0
	protected bool 丛丑丟丆丈丛丒不丆; //Field offset: 0xB4

	public TrainObject() { }

	private void Awake() { }

	public void CorrectProgress(float 丈丞上万丈丁东专丐) { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	private void LateUpdate() { }

	public void Reset() { }

	public void SetMoving(bool 丘业七丙丏丙东下三, bool 业丈下丑丂丘世丑丁, int 丆丐丘业丄丝丌不丝) { }

	public void SetProgress(float 丈丞上万丈丁东专丐) { }

	private void Start() { }

	private void Update() { }

	protected override void 丄三丆丟七丅丅丂丅() { }

	private void 丆丄下丝上专丄世丒() { }

	private void 万与丏专上且丐丗丁() { }

	internal void 上上与丛专丏丒丆业(TrainPathController 丈上丙一丆丕丗丞上) { }

	protected override void 与丄与丁丒七丏上东(TramPath 上丅丟丂丌东丛下丝) { }

	private void 与不丁丆丁东三丆下() { }

	protected override void 丕丄业丆丘丟三丌万() { }

	protected override void 丘丅丝业丅丆丈万丏(TramPath 上丅丟丂丌东丛下丝) { }

	protected override void 业丑丕丕丂下丕丅丄(float 丅丙不丞不三丙丗不) { }

	protected override void 业丗丝且不丗东丁丞() { }

}
