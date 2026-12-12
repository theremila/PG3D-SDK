//Type is in global namespace

internal class DroneController : VTableHolder, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 丁且丞丗丝七与世丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DroneController <>4__this; //Field offset: 0x20
		private GameObject <closestTargetObj>5__2; //Field offset: 0x28
		private float <closestTarget>5__3; //Field offset: 0x30
		private IEnumerator<Transform> <>7__wrap3; //Field offset: 0x38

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
		public 丁且丞丗丝七与世丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	[HideInInspector]
	public PhotonView photonView; //Field offset: 0x30
	public GameObject droneModel; //Field offset: 0x38
	public Animation droneAnimation; //Field offset: 0x40
	public GameObject deactivationEffect; //Field offset: 0x48
	[SerializeField]
	internal Player_move_c owner; //Field offset: 0x50
	public Transform target; //Field offset: 0x58
	private 下七丈丑业万一丛丟 三丁世丆丆丌丝业且; //Field offset: 0x60
	public float maxSpeed; //Field offset: 0x68
	public float acceleration; //Field offset: 0x6C
	public float rotationSpeed; //Field offset: 0x70
	public float maxRadiusScanTarget; //Field offset: 0x74
	public float maxTimerScanTargetIdle; //Field offset: 0x78
	public float maxTimerShot; //Field offset: 0x7C
	private float 丟业上东七业万丐下; //Field offset: 0x80
	private float 丆丕丒世丙丌丈万丛; //Field offset: 0x84
	public AudioClip shotClip; //Field offset: 0x88
	private bool 万业丐东不丆丞世丘; //Field offset: 0x90
	private GameObject 丐丐丁丅且丏专丑三; //Field offset: 0x98
	private float 丛东丁业丅一东七丐; //Field offset: 0xA0
	private string 丗丌丒丛丝丏上丘丕; //Field offset: 0xA8
	private bool 丐丆丄丝丏丗丝与丑; //Field offset: 0xB0
	private AudioSource 三上丑丐丝丝丝丁丘; //Field offset: 0xB8
	private float 丌丏丛丐丆与丄丄与; //Field offset: 0xC0
	private Vector3 丑丏东丏丐丂与丁丆; //Field offset: 0xC4
	private bool 万丕丄丁丑且丝丐丏; //Field offset: 0xD0
	private Vector3 丅丛下下与七三丄与; //Field offset: 0xD4
	private Quaternion 丈丞三丕丑三万一丝; //Field offset: 0xE0

	public bool 丘丌三丝丆丙一专丈
	{
		 get { } //Length: 152
	}

	internal DroneController() { }

	private void Awake() { }

	public void Deactivate() { }

	public void Destroy() { }

	public bool get_isMine() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonSerializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	public void SetParameters(下七丈丑业万一丛丟 丄丞专且世丞丗丘万) { }

	private void Start() { }

	private void Update() { }

	private bool 丁丌丝丘丈丑丑一且(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

	private void 三丟丟丄丅专与业丕() { }

	[IteratorStateMachine(typeof(丁且丞丗丝七与世丏))]
	private IEnumerator 上丟丂丏丕七七丏七() { }

	private void 与丂三丌丕东丈丘丘(Vector3 丐丏世丝丑丌丐万丙) { }

	internal void 与丝丅丘丕上丘丂世() { }

	private void 东世万业七丂万七丆() { }

}
