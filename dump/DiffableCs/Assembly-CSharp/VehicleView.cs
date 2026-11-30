//Type is in global namespace

public class VehicleView : TransportViewBase
{
	[CompilerGenerated]
	private sealed class 丂世丄丟丌丆丌且与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleView <>4__this; //Field offset: 0x20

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
		public 丂世丄丟丌丆丌且与(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丑丛与丗丆且丑丝丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleView <>4__this; //Field offset: 0x20
		private Color <col>5__2; //Field offset: 0x28
		private float <f>5__3; //Field offset: 0x38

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
		public 丑丛与丗丆且丑丝丕(int <>1__state) { }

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

	private Material 丗东丌且东专丒且丄; //Field offset: 0xB0
	public GameObject[] brakeHalo; //Field offset: 0xB8
	private bool 三三丒丒丒下丁丒万; //Field offset: 0xC0
	public Material carMat; //Field offset: 0xC8
	public Renderer[] carRenderers; //Field offset: 0xD0
	public LayerMask ground; //Field offset: 0xD8
	private RaycastHit 丅丞下三丝丕万丙三; //Field offset: 0xDC
	private bool 丝丈万丙丞丒丁丙与; //Field offset: 0x108
	private Vector3[] 下三丄丘业丟丈世丛; //Field offset: 0x110
	private bool 丕丑下且丏丄丏与丌; //Field offset: 0x118
	public ParticleSystem[] particles; //Field offset: 0x120
	[Header("Visual Paramas")]
	public Color[] randomColors; //Field offset: 0x128
	public float ressoreLength; //Field offset: 0x130
	public Transform[] steerWheelsVisuals; //Field offset: 0x138
	public GameObject[] trailParticles; //Field offset: 0x140
	public float wheelRadius; //Field offset: 0x148
	public Renderer[] wheelRenderers; //Field offset: 0x150
	public Transform[] wheelVisuals; //Field offset: 0x158
	[Tooltip("установить если нужно чтобы колеса анимировались вместо вращения")]
	public bool IsAnimatedWheels; //Field offset: 0x160
	[SerializeField]
	private bool isDisableStoppingAnimation; //Field offset: 0x161
	[SerializeField]
	private float minSpeedAnimation; //Field offset: 0x164
	private List<Animation> 丏业丒丅丂东丑丈丝; //Field offset: 0x168
	public float AnimationSpeedMultipler; //Field offset: 0x170
	private Single[] 世丁三七世丏丌丒丈; //Field offset: 0x178
	[SerializeField]
	private List<Animation> otherAnimationToStopWhenKilled; //Field offset: 0x180
	[SerializeField]
	private GameObject[] disableForRacingObjects; //Field offset: 0x188
	private Dictionary<Transform, VehicleWheelVisualParameters> 丗且丁丙万下丈下丏; //Field offset: 0x190
	internal int 下丘丏丘下丒丛丁一; //Field offset: 0x198
	private bool 丄上丐丁世东上丆丝; //Field offset: 0x19C
	private float 丝业丐业丌不且丂丁; //Field offset: 0x1A0

	public private float 三丑与丌丂丗世丛一
	{
		 get { } //Length: 9
		private set { } //Length: 9
	}

	internal virtual Material 丑丘下世丂丟万丆丞
	{
		internal get { } //Length: 51
	}

	public VehicleView() { }

	protected virtual void Awake() { }

	public void ChangeSkin() { }

	public float get_deltaWheelPos() { }

	public void Stop() { }

	public void UpdateVisuals(bool 一三丙一丑丌不丒丕, float 丁万丕丒下下上下万, float 业下丘丂不丒丂且一, float 丈丆丌东丏丁丙丛丈, bool 丁且专丄丟下丈丂丝, bool 丙且丟一丛丑丈世丐 = false) { }

	internal virtual void 丄与丐丞丐丈丗丑万() { }

	[IteratorStateMachine(typeof(丂世丄丟丌丆丌且与))]
	private IEnumerator 三丏丆丈丑下丅丟丒() { }

	internal void 上一丄丄业七丗丑上(int 一丏不丞七丟丑一业) { }

	private void 不专丕丑与不七丅丂() { }

	private void 与丌丈丛下丄丝丛丅(bool 一三丙一丑丌不丒丕, float 丁万丕丒下下上下万, float 业下丘丂不丒丂且一) { }

	[IteratorStateMachine(typeof(丑丛与丗丆且丑丝丕))]
	private IEnumerator 丗下世丈丄上七丅丅() { }

	internal virtual Material 丕世丆丕上丅丕世一() { }

	private void 东不丞东丂不丄不丕() { }

	internal void 东丞丏且上丄上万七() { }

	private void 东丟丞丌丟丁丅三丛(bool 一三丙一丑丌不丒丕, float 丁万丕丒下下上下万, float 业下丘丂不丒丂且一) { }

	private void 丝丁丆三丅丘丙丛丙() { }

	internal virtual void 丟丂丌丒丛丌丟与三(float 不万丂丄上丈丑不上) { }

	private void 丟三丕丆万万丁丏专(float 丞丟丟上七丗不下丐) { }

	private void 丟丐丝丐丐一丄三业(float 丈丆丌东丏丁丙丛丈, bool 一三丙一丑丌不丒丕, bool 丁且专丄丟下丈丂丝, bool 丙且丟一丛丑丈世丐 = false) { }

}
