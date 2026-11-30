//Type is in global namespace

internal class DroneController : VTableHolder, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class 丑丝丏丘丁上丂丞丁 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丝丏丘丁上丂丞丁(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[HideInInspector]
	public PhotonView photonView; //Field offset: 0x30
	public GameObject droneModel; //Field offset: 0x38
	public Animation droneAnimation; //Field offset: 0x40
	public GameObject deactivationEffect; //Field offset: 0x48
	[SerializeField]
	internal Player_move_c owner; //Field offset: 0x50
	public Transform target; //Field offset: 0x58
	private 东丏丘世丏三丐三丘 丂三一与不丅丁丂业; //Field offset: 0x60
	public float maxSpeed; //Field offset: 0x68
	public float acceleration; //Field offset: 0x6C
	public float rotationSpeed; //Field offset: 0x70
	public float maxRadiusScanTarget; //Field offset: 0x74
	public float maxTimerScanTargetIdle; //Field offset: 0x78
	public float maxTimerShot; //Field offset: 0x7C
	private float 七上东不丈丌丏丏万; //Field offset: 0x80
	private float 东世一丁一东业丑东; //Field offset: 0x84
	public AudioClip shotClip; //Field offset: 0x88
	private bool 与三丙东世丞且上丏; //Field offset: 0x90
	private GameObject 丗一丝三万上专下专; //Field offset: 0x98
	private float 丙世上丂业万丅丝丛; //Field offset: 0xA0
	private string 丅不丗丘丗丒业丏丈; //Field offset: 0xA8
	private bool 世专丂下不上三万丟; //Field offset: 0xB0
	private AudioSource 业丗东丂丁丂丙一丂; //Field offset: 0xB8
	private float 丟丒丞东丏丆丏丝专; //Field offset: 0xC0
	private Vector3 不上万丏丆万丙下一; //Field offset: 0xC4
	private bool 万世丂丂一丁丏丌专; //Field offset: 0xD0
	private Vector3 丗丘下万三丅七东丂; //Field offset: 0xD4
	private Quaternion 三不万专丌丑丞丟七; //Field offset: 0xE0

	public bool 丌丐上丟三丐丛丕丛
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

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void OnPhotonSerializeView(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	public void SetParameters(东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄) { }

	private void Start() { }

	private void Update() { }

	private bool 三丕丁丕与丛丏丙万(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	private void 丑下丘业丐丑丈丑丂() { }

	private void 丗一不世丑且丅七七(Vector3 丌不丆丄丌专三丆丈) { }

	private void 丗丑下一丄丕一丄专() { }

	internal void 且世丁丂丏丈丂上丈() { }

	[IteratorStateMachine(typeof(丑丝丏丘丁上丂丞丁))]
	private IEnumerator 丝一三东丈业专且丞() { }

}
