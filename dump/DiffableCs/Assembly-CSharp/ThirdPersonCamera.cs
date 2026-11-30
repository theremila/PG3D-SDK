//Type is in global namespace

internal class ThirdPersonCamera : BaseCamera
{
	[CompilerGenerated]
	private sealed class 丏一一丑世丆丟丅丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ThirdPersonCamera <>4__this; //Field offset: 0x20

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
		public 丏一一丑世丆丟丅丝(int <>1__state) { }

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

	internal struct 丘丏丐丐丐丛丝丗世
	{
		public Vector3 丕世三丘丘世丌万丘; //Field offset: 0x0
		public Vector3 丝丌丈丞丂丟丛丆与; //Field offset: 0xC
		public Vector3 七业丒丒丄丙丁丑业; //Field offset: 0x18
		public Vector3 丅丄丏丄与丝丒丒上; //Field offset: 0x24

	}

	public static float startMouseXForShattle; //Field offset: 0x0
	private static float 丁丐丏丅世丐丟业丏; //Field offset: 0x4
	private static float 三且丐下丆业丗一丑; //Field offset: 0x8
	private static float 业丕下丟不丆丄丘丄; //Field offset: 0xC
	private static float 丑丐丟一丄丅丗丑且; //Field offset: 0x10
	public Transform gunPivot; //Field offset: 0xA8
	public Transform cameraVisualPivot; //Field offset: 0xB0
	public float TimeRotationCam; //Field offset: 0xB8
	public float distanceMin; //Field offset: 0xBC
	public float mouseSpeed; //Field offset: 0xC0
	public float mouseScroll; //Field offset: 0xC4
	public float mouseSmoothingFactor; //Field offset: 0xC8
	public float camDistanceSpeed; //Field offset: 0xCC
	public float camBottomDistance; //Field offset: 0xD0
	public float firstPersonThreshold; //Field offset: 0xD4
	public float characterFadeThreshold; //Field offset: 0xD8
	public float speedRotateXOnGo; //Field offset: 0xDC
	public bool isDragging; //Field offset: 0xE0
	private bool 三东与丘丂专丅丟业; //Field offset: 0xE1
	private Vector3 丒世丑上不丝且不专; //Field offset: 0xE4
	public float desiredDistance; //Field offset: 0xF0
	public float offsetMaxDistance; //Field offset: 0xF4
	public float offsetY; //Field offset: 0xF8
	public float lastDistance; //Field offset: 0xFC
	public float deltaMouseX; //Field offset: 0x100
	private float 七丗丁丐丁且万丙丕; //Field offset: 0x104
	private float 丂不丒丘丏丝丕七丒; //Field offset: 0x108
	public float mouseYSmooth; //Field offset: 0x10C
	private float 与丛丑东丁且丟丏丟; //Field offset: 0x110
	public float mouseYMin; //Field offset: 0x114
	public float mouseYMax; //Field offset: 0x118
	private float 丗丙丛丛丄丏丌且三; //Field offset: 0x11C
	private bool 业下与与丞丒东丗七; //Field offset: 0x120
	internal float 东丌丈丒上丕丈三丄; //Field offset: 0x124
	public Vector2 controlVector; //Field offset: 0x128
	public Vector3 curTargetEulerAngles; //Field offset: 0x130
	[SerializeField]
	private float clipMoveTime; //Field offset: 0x13C
	private RaycastHit 丈丅丟丛与一与不丝; //Field offset: 0x140
	private float 丅丞丅丕丘与丟且万; //Field offset: 0x16C
	public LayerMask collisionLayer; //Field offset: 0x170
	private Vector3 专业丆丘丑丛丟丘丏; //Field offset: 0x174
	private Quaternion 丑且丟七三丌丄丌不; //Field offset: 0x180
	[SerializeField]
	private float shoulderZoomCamDistance; //Field offset: 0x190
	[SerializeField]
	private float shoulderZoomCamSpeed; //Field offset: 0x194
	[SerializeField]
	private float shoulderZoomFovChangeSpeed; //Field offset: 0x198
	private Coroutine 丞丞丞丙丒丆丏丁丞; //Field offset: 0x1A0
	private float 丛丕丒丛七丌万丐且; //Field offset: 0x1A8
	private float 丂业万丈世丁丌七世; //Field offset: 0x1AC
	private float 丆不丘与丘七丛专丏; //Field offset: 0x1B0
	public float z; //Field offset: 0x1B4
	public Vector3 offsetLook; //Field offset: 0x1B8
	private bool 世丗丁丙世上丌丑丝; //Field offset: 0x1C4

	public ThirdPersonCamera() { }

	protected virtual void Awake() { }

	public 丘丏丐丐丐丛丝丗世 GetClipPlaneAt(Vector3 丝不丗丙丏丌万丌丂) { }

	private void LateUpdate() { }

	[Obsolete]
	internal virtual void OnDestroy() { }

	public void SetFollowPivot() { }

	private void Start() { }

	[Obsolete]
	internal virtual void 一不丞东不丒下东丑() { }

	[IteratorStateMachine(typeof(丏一一丑世丆丟丅丝))]
	private IEnumerator 丁一丐丞且丝丏丁丕() { }

	private void 丁丑一丐丘丟丁丗世() { }

	[Obsolete]
	internal virtual void 丁丞丏万丝丘丁丗三() { }

	internal virtual void 七丒专东丗一丏一三(Vector2 丏丟七东上上且丑且, bool 丕万东七与业专且丘 = false) { }

	[Obsolete]
	internal virtual void 丆丑七丘丌丘丈且不() { }

	[Obsolete]
	internal virtual void 万丂且不丒丘丄丏丟() { }

	internal virtual void 上丕下不丛丕万丅不(Quaternion 丒七丂专东丝丄丛与) { }

	internal virtual void 下不丏业三丁丅丕丁(Vector2 丏丟七东上上且丑且, float 万丏东且东丕丞业上, bool 三万上专丛上丞丝世, bool 一七不丕三业三上丄 = false, bool 与与万丁万丘丟与丞 = false) { }

	[Obsolete]
	internal virtual void 丌专丐且丅丛丅专七() { }

	private void 不万丄丞丙上一丞与() { }

	[Obsolete]
	internal virtual void 不不丈丛丘丏万丗东() { }

	private bool 丏丆丗丛丒丟业下三(RaycastHit 业丞丑丂丅丁丘上下) { }

	private void 丐丗丏丟丞丁且丐下(string 丄万上丆与丘且一丆) { }

	private void 丒与丁丛上丐七丘丛() { }

	private Vector3 丒丛丘专丟丈丕世丁(float 下七丂丌东丗万丞不, float 丈丑丗丌七下丈丏丘, float 丑丏丗丙丄丏丁不且) { }

	private float 丒丞与一丛丑且东且(float 丞万丐丏万世下丅丕, float 丘世丁丑丁世东三丌, float 丄与丄丅丕世丝丆七) { }

	[Obsolete]
	internal virtual void 专丑三丘丌丌上七丛(Transform 且万丏丂丆丘东丈丆, Transform 三丁七一一丘丄与丁 = null) { }

	private float 且丘且一丘丁丝七丂(Vector3 七丆业专丒丌丌丏丄, Vector3 丄丗丈万丆丅丅丏不) { }

	private void 丕丄丞上万丆丙万丅() { }

	internal virtual void 丕业丘丟丌丈丆不三(Quaternion 丞与丘丈丈丗丌丟丑 = null) { }

	private void 世丏丞丙丘上一丐丐() { }

	[Obsolete]
	internal virtual void 世且丞业万万上丏丝() { }

	[Obsolete]
	internal virtual void 丙业不不丘与丛丘世() { }

	internal virtual void 业丂世丕万丌丛丛丗() { }

	[Obsolete]
	internal virtual void 业丞业丑丆专丕万丈() { }

}
