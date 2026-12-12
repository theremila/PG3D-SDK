//Type is in global namespace

public class VehicleEngine : TransportEngineBase
{
	[CompilerGenerated]
	private sealed class 一三丙丐业丐下下丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleEngine <>4__this; //Field offset: 0x20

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
		public 一三丙丐业丐下下丐(int <>1__state) { }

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

	private const int 丐丑丘丅世丒丕丁三; //Field offset: 0x0
	public float carGrip; //Field offset: 0x70
	public Rigidbody carRigidbody; //Field offset: 0x78
	public Transform CenterOfMass; //Field offset: 0x80
	private bool 万丒丙丆丗丄丅丁丌; //Field offset: 0x88
	internal int 丙丄下世下丒不丂丕; //Field offset: 0x8C
	public float dotProd; //Field offset: 0x90
	public float gearChangeTime; //Field offset: 0x94
	public float gearTime; //Field offset: 0x98
	public float gearTorque; //Field offset: 0x9C
	[Header("Input")]
	public float horizontal; //Field offset: 0xA0
	public bool isBrake; //Field offset: 0xA4
	private bool 业丛世丄不丘丘七专; //Field offset: 0xA5
	public bool isGrounded; //Field offset: 0xA6
	public float maxSpeed; //Field offset: 0xA8
	public GameObject[] sideColliders; //Field offset: 0xB0
	public float startAssistance; //Field offset: 0xB8
	public float startAssistanceStopSpeed; //Field offset: 0xBC
	[SerializeField]
	private float prewarmAssistTimeAction; //Field offset: 0xC0
	[SerializeField]
	private float prewarmAssistTimeGetting; //Field offset: 0xC4
	internal float 丘丄丝丑不丕丆世上; //Field offset: 0xC8
	private float 专与丏下下丝下丆不; //Field offset: 0xCC
	public float torque; //Field offset: 0xD0
	public GameObject unflipCollider; //Field offset: 0xD8
	[SerializeField]
	private VehicleController vehicleController; //Field offset: 0xE0
	public float vertical; //Field offset: 0xE8
	[Header("View")]
	public VehicleView view; //Field offset: 0xF0
	private WheelHit 丄与丕且丄下丌丐业; //Field offset: 0xF8
	protected float 七丞丂丕丐丐丝上且; //Field offset: 0x140
	[Header("Phisics Paramas")]
	public float wheelSteerAngle; //Field offset: 0x144
	public WheelCollider[] wheels; //Field offset: 0x148
	private float 一丞丑丄专一专一丌; //Field offset: 0x150
	private float 三丌丆丁丝丞上东丅; //Field offset: 0x154
	internal float 丘丛丟丏丆上业丙丅; //Field offset: 0x158
	internal float 三丕业丏七丘丛三丐; //Field offset: 0x15C
	internal float 丁丝一且丐不世丞业; //Field offset: 0x160
	private int 东丅丂丒上东世丐不; //Field offset: 0x164
	private string 且不丞丆丈世丙专世; //Field offset: 0x168
	private Coroutine 丗丅丙丕丕丘三丛专; //Field offset: 0x170

	internal virtual float 丆丑不丝业东丈丄丏
	{
		internal get { } //Length: 9
	}

	protected bool 丗业与丈一丟丘且不
	{
		 get { } //Length: 12
	}

	 VehicleController 丞丁丗丙丒下且上下
	{
		 get { } //Length: 8
	}

	public VehicleEngine() { }

	protected virtual void Awake() { }

	private void Start() { }

	private void Update() { }

	internal override void 丁与下上东丛丑东丐() { }

	private void 丂丌丕上丟丟丐下一() { }

	protected override void 七下不不丝丂丑丌丌() { }

	private void 七丑业丅丛丅丟丏丟() { }

	protected override void 丄丞丂丝业丄丁专丛() { }

	[IteratorStateMachine(typeof(一三丙丐业丐下下丐))]
	private IEnumerator 丅丗专与丏丛丈不丞() { }

	internal void 丅东丈丟万丝专丝丏(float 丕七丗专下丝丝东世, float 与不丐下上丙丅业七, float 不丘下丑世上上丛丈) { }

	private void 三东一下丕丄东丌世() { }

	protected override void 丌东丌与且丆丁不与() { }

	internal virtual float 丏丘东不丞丙丙丅七() { }

	protected override void 丏丝下丗不丂丒与且() { }

	protected bool 丒丟丈丒丑丁一专不() { }

	internal void 专丁丆丄丕上七丅与(string 东一与丂丗丛不丘丘, int 丂丕丏丅专丈万丕业, bool 世丌丌丐世不丗不丗) { }

	 VehicleController 专丙丌东业东东丙丑() { }

	private void 丝丞丄下丝且丞丙丒() { }

	internal void 丞万丘丕不且一丞且() { }

}
