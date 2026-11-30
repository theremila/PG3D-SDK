//Type is in global namespace

public class VehicleEngine : TransportEngineBase
{
	[CompilerGenerated]
	private sealed class 丗丆世上且丐丅丙丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗丆世上且丐丅丙丌(int <>1__state) { }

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

	private const int 专上丌丗丈丙下丁丘; //Field offset: 0x0
	public float carGrip; //Field offset: 0x70
	public Rigidbody carRigidbody; //Field offset: 0x78
	public Transform CenterOfMass; //Field offset: 0x80
	private bool 丟专丆丁丞丗不三丑; //Field offset: 0x88
	internal int 业上东万丂丛专丑丝; //Field offset: 0x8C
	public float dotProd; //Field offset: 0x90
	public float gearChangeTime; //Field offset: 0x94
	public float gearTime; //Field offset: 0x98
	public float gearTorque; //Field offset: 0x9C
	[Header("Input")]
	public float horizontal; //Field offset: 0xA0
	public bool isBrake; //Field offset: 0xA4
	private bool 丛专丈丒丄丞七一专; //Field offset: 0xA5
	public bool isGrounded; //Field offset: 0xA6
	public float maxSpeed; //Field offset: 0xA8
	public GameObject[] sideColliders; //Field offset: 0xB0
	public float startAssistance; //Field offset: 0xB8
	public float startAssistanceStopSpeed; //Field offset: 0xBC
	[SerializeField]
	private float prewarmAssistTimeAction; //Field offset: 0xC0
	[SerializeField]
	private float prewarmAssistTimeGetting; //Field offset: 0xC4
	internal float 丒丅丆丌且上七丞丆; //Field offset: 0xC8
	private float 丂丄上万丞丘丄一七; //Field offset: 0xCC
	public float torque; //Field offset: 0xD0
	public GameObject unflipCollider; //Field offset: 0xD8
	[SerializeField]
	private VehicleController vehicleController; //Field offset: 0xE0
	public float vertical; //Field offset: 0xE8
	[Header("View")]
	public VehicleView view; //Field offset: 0xF0
	private WheelHit 丁专东丁一东丁丕东; //Field offset: 0xF8
	protected float 三丅丞丒且专专丏丙; //Field offset: 0x140
	[Header("Phisics Paramas")]
	public float wheelSteerAngle; //Field offset: 0x144
	public WheelCollider[] wheels; //Field offset: 0x148
	private float 丆世丞万丞东丁丒丌; //Field offset: 0x150
	private float 丏专丝专上丑丛世世; //Field offset: 0x154
	internal float 世丝丒与不丛丆与丂; //Field offset: 0x158
	internal float 丞专专丗世丛丁丁丒; //Field offset: 0x15C
	internal float 丛丈丟丞丗丛丑丗丂; //Field offset: 0x160
	private int 丈丗丘丌丛丂万与丑; //Field offset: 0x164
	private string 专丈丛世丏丁上丟丁; //Field offset: 0x168
	private Coroutine 丈丟七世业丈世丑丒; //Field offset: 0x170

	 VehicleController 下三与丄丘丛与丄丁
	{
		 get { } //Length: 8
	}

	internal virtual float 丑丂万丆丁丛丑丅丘
	{
		internal get { } //Length: 9
	}

	protected bool 丞丏丝三专东丑丒丕
	{
		 get { } //Length: 12
	}

	public VehicleEngine() { }

	protected virtual void Awake() { }

	private void Start() { }

	private void Update() { }

	internal void 丁万丏丛丑丐丒丙丁(string 一丗丒丕丕七丐丐与, int 万不七丒丛丐丂与丘, bool 与丁丟一下丕一丆万) { }

	protected override void 丄且丝专专丞丛世丘() { }

	protected override void 丄丕丛与丅上丝与丌() { }

	protected override void 万丙一且丟世丐上丏() { }

	protected override void 丈世上专上七丞丕丑() { }

	private void 丈业丘万丞丅丛丑东() { }

	internal virtual float 下与七丄丈七下丄丅() { }

	protected bool 不专世丂三丑丕三丅() { }

	[IteratorStateMachine(typeof(丗丆世上且丐丅丙丌))]
	private IEnumerator 不丞丗东不下丑七丄() { }

	internal override void 丏丛一丘三专丅丙东() { }

	private void 丐丑不丄丞丅丕丈丐() { }

	internal void 丑且丈七一世丒下丂() { }

	internal void 丕七丑丑上丞万丂丝(float 丕丘丟三丞丘丌丈且, float 丒东丒专丘丂丕丝丘, float 丒丁丏丝一丘丐丁丁) { }

	 VehicleController 丘专丅丂三丞万丝丛() { }

	private void 丘丞丂与丁丆业不丙() { }

	private void 东不丞东丂不丄不丕() { }

}
