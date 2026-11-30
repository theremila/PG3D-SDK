//Type is in global namespace

public class TramObject : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丑丂与不丆东丆丕不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TramObject <>4__this; //Field offset: 0x20
		public float newHealth; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丑丂与不丆东丆丕不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[HideInInspector]
	public float allPathProgress; //Field offset: 0x20
	public float wheelsSpeed; //Field offset: 0x24
	[HideInInspector]
	public Single[] forwardSpeed; //Field offset: 0x28
	[HideInInspector]
	public float backwardSpeed; //Field offset: 0x30
	public float accelerationSpeed; //Field offset: 0x34
	public bool isMoving; //Field offset: 0x38
	public bool movingBackward; //Field offset: 0x39
	private int 三丑丛与丆丟丑丁且; //Field offset: 0x3C
	public float startRotateDist; //Field offset: 0x40
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丂东丈上上不丕丈丄; //Field offset: 0x58
	private float 丟业业不丐万东丕丏; //Field offset: 0x5C
	public Bounds detectBound; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x78
	public AudioClip startMoveSound; //Field offset: 0x80
	public AudioClip stopMoveSound; //Field offset: 0x88
	public AudioClip startAttackSound; //Field offset: 0x90
	public AudioClip attackSound; //Field offset: 0x98
	public GameObject moveSoundGameObject; //Field offset: 0xA0
	private AudioSource 丐丒丅东丝东七丐且; //Field offset: 0xA8
	private bool 丑与丘不丏丈上丆丌; //Field offset: 0xB0
	private float 丝东丂三东专丞丗丂; //Field offset: 0xB4
	private bool 丑丟丄丅丗丒不一丘; //Field offset: 0xB8
	private float 丞一丄一万丏丕与丗; //Field offset: 0xBC
	private bool 与专丄丛七丙业东世; //Field offset: 0xC0
	private bool 丕丕七专丑世丌丏丆; //Field offset: 0xC1
	private float 丛丂专丒丛丒业丐丄; //Field offset: 0xC4
	private bool 丕丟丏不丄七丂丒丗; //Field offset: 0xC8
	private bool 且丝丌丐丏丘丗一丒; //Field offset: 0xC9
	private float 业丒专与丗丆丑三丒; //Field offset: 0xCC
	private float 丆三下丂与专七丁丏; //Field offset: 0xD0

	public float 丐一下丛丒丝上丅专
	{
		 get { } //Length: 132
	}

	public TramObject() { }

	[IteratorStateMachine(typeof(丑丂与不丆东丆丕不))]
	public IEnumerator AttackGate(float 丏丂丛丄专丕丒三世) { }

	private void Awake() { }

	public void CorrectProgress(float 丈丟丌丞丕丛东丛丄) { }

	public float get_tramDamage() { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	public void Reset() { }

	public void SetMoving(bool 下丒丄且丙丘专上三, bool 三丗丁丐丅下丛一丐, int 三丑丛与丆丟丑丁且) { }

	public void SetProgress(float 丈丟丌丞丕丛东丛丄) { }

	private void Start() { }

	private void Update() { }

	private void 丌丆丗丒丆丘不且与() { }

	private void 专业丌丘丙世丈丒丄() { }

	private void 丗世三世丛丗丑丅一() { }

	private void 丞丐且东丝东三丄东() { }

	private void 丟丌丈业丛丝专且不() { }

	private void 丟专业下丗一世丗东() { }

}
