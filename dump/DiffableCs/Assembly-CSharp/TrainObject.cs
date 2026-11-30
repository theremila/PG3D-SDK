//Type is in global namespace

public class TrainObject : MonoBehaviour
{
	[HideInInspector]
	public float allPathProgress; //Field offset: 0x20
	public float wheelsSpeed; //Field offset: 0x24
	public Single[] forwardSpeed; //Field offset: 0x28
	internal float 七丈上丝丄丗丒丛万; //Field offset: 0x30
	[HideInInspector]
	public float backwardSpeed; //Field offset: 0x34
	public float accelerationSpeed; //Field offset: 0x38
	public bool isMoving; //Field offset: 0x3C
	public bool movingBackward; //Field offset: 0x3D
	private int 丏丂丅丕一丄丆世丟; //Field offset: 0x40
	public float startRotateDist; //Field offset: 0x44
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丂东丈上上不丕丈丄; //Field offset: 0x58
	private float 丟业业不丐万东丕丏; //Field offset: 0x5C
	public float detectRaduis; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x68
	public AudioClip startMoveSound; //Field offset: 0x70
	public AudioClip stopMoveSound; //Field offset: 0x78
	public AudioClip startAttackSound; //Field offset: 0x80
	public AudioClip attackSound; //Field offset: 0x88
	public GameObject moveSoundGameObject; //Field offset: 0x90
	private AudioSource 丐丒丅东丝东七丐且; //Field offset: 0x98
	private bool 丑与丘不丏丈上丆丌; //Field offset: 0xA0
	internal TrainPathController 丙丈万丁丞七东东丘; //Field offset: 0xA8
	protected float 丝东丂三东专丞丗丂; //Field offset: 0xB0
	protected bool 丑丟丄丅丗丒不一丘; //Field offset: 0xB4

	public TrainObject() { }

	private void Awake() { }

	public void CorrectProgress(float 丈丟丌丞丕丛东丛丄) { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	private void LateUpdate() { }

	public void Reset() { }

	public void SetMoving(bool 下丒丄且丙丘专上三, bool 三丗丁丐丅下丛一丐, int 丏丂丅丕一丄丆世丟) { }

	public void SetProgress(float 丈丟丌丞丕丛东丛丄) { }

	private void Start() { }

	private void Update() { }

	internal void 丈丂丗丙丆丘万下三(TrainPathController 丙丈万丁丞七东东丘) { }

	private void 丌丆丗丒丆丘不且与() { }

	protected override void 不丞丕业丄下丒与三() { }

	protected override void 丑七丕丕七丕世三专() { }

	protected override void 专丂七丑丝一不丏上(TramPath 丟不丐三且丒且丙丕) { }

	protected override void 丗丈丁丒东世丏丝下() { }

	private void 世丕丘与专丏业丏东() { }

	protected override void 丙丙业专丒丆丝丅丕(float 三与三丅下丐丂且丁) { }

	protected override void 业东丑丅丒万丅丐丛(TramPath 丟不丐三且丒且丙丕) { }

	private void 丟专业下丗一世丗东() { }

}
