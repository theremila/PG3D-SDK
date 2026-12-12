//Type is in global namespace

public class TramObject : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丙不专丈丄丏与下丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙不专丈丄丏与下丄(int <>1__state) { }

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
	private int 一丆万专世丑一丈一; //Field offset: 0x3C
	public float startRotateDist; //Field offset: 0x40
	public PlatformController tramPlatform; //Field offset: 0x48
	public Transform ramPoint; //Field offset: 0x50
	private float 丝上丙丂东丕丑与三; //Field offset: 0x58
	private float 丌与丒丐丌万丗丏且; //Field offset: 0x5C
	public Bounds detectBound; //Field offset: 0x60
	public Animation _animation; //Field offset: 0x78
	public AudioClip startMoveSound; //Field offset: 0x80
	public AudioClip stopMoveSound; //Field offset: 0x88
	public AudioClip startAttackSound; //Field offset: 0x90
	public AudioClip attackSound; //Field offset: 0x98
	public GameObject moveSoundGameObject; //Field offset: 0xA0
	private AudioSource 丏丁且下三丗丏七丕; //Field offset: 0xA8
	private bool 丙丏与丏丛丐东丏丐; //Field offset: 0xB0
	private float 丞丑丟丂业丘七东业; //Field offset: 0xB4
	private bool 丛丑丟丆丈丛丒不丆; //Field offset: 0xB8
	private float 丐一丑丕丟七且丟丐; //Field offset: 0xBC
	private bool 七丈丅丝丈丞专丙丕; //Field offset: 0xC0
	private bool 丈三丛丐丆一万丒丞; //Field offset: 0xC1
	private float 上三且丛丙丑丐丅七; //Field offset: 0xC4
	private bool 丏丑世与丈丝丝丞丕; //Field offset: 0xC8
	private bool 上丌丂且世丞七丙丛; //Field offset: 0xC9
	private float 一丛丞三丑万上万丐; //Field offset: 0xCC
	private float 业丘一丏业丄丏丐丄; //Field offset: 0xD0

	public float 丕丙丂丘且七丌业丈
	{
		 get { } //Length: 132
	}

	public TramObject() { }

	[IteratorStateMachine(typeof(丙不专丈丄丏与下丄))]
	public IEnumerator AttackGate(float 丌一下且丘丗下丙世) { }

	private void Awake() { }

	public void CorrectProgress(float 丈丞上万丈丁东专丐) { }

	public float get_tramDamage() { }

	public bool IsMovingBack() { }

	public bool IsMovingForward() { }

	public void Reset() { }

	public void SetMoving(bool 丘业七丙丏丙东下三, bool 业丈下丑丂丘世丑丁, int 一丆万专世丑一丈一) { }

	public void SetProgress(float 丈丞上万丈丁东专丐) { }

	private void Start() { }

	private void Update() { }

	private void 万与丏专上且丐丗丁() { }

	private void 万丛丂丞丈丂丐丈丏() { }

	private void 下丗东一丁丛上丌七() { }

	private void 与不丁丆丁东三丆下() { }

	private void 丞与丄丙专丆专丄万() { }

	private void 丟丝丆一丂丆丑东丈() { }

}
