//Type is in global namespace

public class VehicleView : TransportViewBase
{
	[CompilerGenerated]
	private sealed class 丁丑业丒七丆与丆丂 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁丑业丒七丆与丆丂(int <>1__state) { }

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
	private sealed class 东七丗丟一丝丘三业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 东七丗丟一丝丘三业(int <>1__state) { }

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

	private Material 三丒一丄丐丒世丒丝; //Field offset: 0xB0
	public GameObject[] brakeHalo; //Field offset: 0xB8
	private bool 业且丝业丈丄丅丏东; //Field offset: 0xC0
	public Material carMat; //Field offset: 0xC8
	public Renderer[] carRenderers; //Field offset: 0xD0
	public LayerMask ground; //Field offset: 0xD8
	private RaycastHit 世丗丏丂七丂一丟世; //Field offset: 0xDC
	private bool 一丝丘业上丌丌丗业; //Field offset: 0x108
	private Vector3[] 丐万丟东七丗丏丝丄; //Field offset: 0x110
	private bool 万丄一三不与东专丐; //Field offset: 0x118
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
	private List<Animation> 丄丅丗且丁丐丐丕丛; //Field offset: 0x168
	public float AnimationSpeedMultipler; //Field offset: 0x170
	private Single[] 丗丌丏专下七东丐丁; //Field offset: 0x178
	[SerializeField]
	private List<Animation> otherAnimationToStopWhenKilled; //Field offset: 0x180
	[SerializeField]
	private GameObject[] disableForRacingObjects; //Field offset: 0x188
	private Dictionary<Transform, VehicleWheelVisualParameters> 不丙丐丒万下世业丗; //Field offset: 0x190
	internal int 丙丗三丄七丌丈与丟; //Field offset: 0x198
	private bool 万三丏且丟丛不万丐; //Field offset: 0x19C
	private float 世丌丈不丐丝丐上丏; //Field offset: 0x1A0

	internal virtual Material 丝丏丏且万丛丂东丕
	{
		internal get { } //Length: 51
	}

	public private float 丟上丄丟丈丌丕专丙
	{
		 get { } //Length: 9
		private set { } //Length: 9
	}

	public VehicleView() { }

	protected virtual void Awake() { }

	public void ChangeSkin() { }

	public float get_deltaWheelPos() { }

	public void Stop() { }

	public void UpdateVisuals(bool 业丂万下丏且丛丌丄, float 专业丈丗丂世不丞丂, float 专丘丟丞丅丆丆世一, float 七万丕丆三丁丕世万, bool 业丞丑且丁一丄与万, bool 一一七专丕与不丕丟 = false) { }

	private void 丄丄丏丅丂丌丌一七(float 七万丕丆三丁丕世万, bool 业丂万下丏且丛丌丄, bool 业丞丑且丁一丄与万, bool 一一七专丕与不丕丟 = false) { }

	private void 丅一业丝丒丒世三七(bool 业丂万下丏且丛丌丄, float 专业丈丗丂世不丞丂, float 专丘丟丞丅丆丆世一) { }

	private void 三丏七丈丕丑丏丝丐(bool 业丂万下丏且丛丌丄, float 专业丈丗丂世不丞丂, float 专丘丟丞丅丆丆世一) { }

	[IteratorStateMachine(typeof(东七丗丟一丝丘三业))]
	private IEnumerator 丌丐七丈且业三万丌() { }

	[IteratorStateMachine(typeof(丁丑业丒七丆与丆丂))]
	private IEnumerator 丌专下不丆丙与丗不() { }

	private void 不丝东七不丝丒丛丗() { }

	private void 丒丂七东丈世丗一丌(float 丞丟丙丅下万丒丙七) { }

	internal virtual Material 丒丝丂丕且丏世丒丆() { }

	internal void 世不丐世丐丟与专丈() { }

	internal virtual void 丘万业丝丐丝丄丆丝() { }

	private void 丛丈丁丒世丑丑丏丑() { }

	internal virtual void 东丐丌专丕世东一专(float 丈丘且丟世丙丄万丘) { }

	internal void 丝不丁不东丝丒下丟(int 丆丌丕丘丝万丄丛丂) { }

	private void 丝丞丄下丝且丞丙丒() { }

}
