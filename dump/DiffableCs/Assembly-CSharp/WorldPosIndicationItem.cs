//Type is in global namespace

internal class WorldPosIndicationItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 专丙丑丂一丂丑丅丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delayTime; //Field offset: 0x20
		public WorldPosIndicationItem <>4__this; //Field offset: 0x28
		public float from; //Field offset: 0x30
		public float to; //Field offset: 0x34
		public float time; //Field offset: 0x38
		private float <timer>5__2; //Field offset: 0x3C
		private bool <blameFromTo>5__3; //Field offset: 0x40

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
		public 专丙丑丂一丂丑丅丞(int <>1__state) { }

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

	[SerializeField]
	protected UITexture iconTexture; //Field offset: 0x20
	[SerializeField]
	protected UITexture directionArrowTexture; //Field offset: 0x28
	[SerializeField]
	private Transform directionArrowTransform; //Field offset: 0x30
	[SerializeField]
	private float indicationRadius; //Field offset: 0x38
	[SerializeField]
	private float indicationPivotOffset; //Field offset: 0x3C
	[SerializeField]
	private GameObject visualizePoint; //Field offset: 0x40
	[SerializeField]
	private PGTweenerAlpha _tweenerAlpha; //Field offset: 0x48
	protected Transform 丁与不丌丈丌丒不且; //Field offset: 0x50
	private bool 丈丕与丝下丏丝专丄; //Field offset: 0x58
	private Vector3 东万不丕丝丈丝下丐; //Field offset: 0x5C
	public bool clampOnScreen; //Field offset: 0x68
	private Transform 上万业丄业丝万丐丈; //Field offset: 0x70

	public WorldPosIndicationItem() { }

	protected override void Awake() { }

	protected override void LateUpdate() { }

	[IteratorStateMachine(typeof(专丙丑丂一丂丑丅丞))]
	private IEnumerator 一万万丕丅丕万丒不(float 七丆业专丒丌丌丏丄, float 丄丗丈万丆丅丅丏不, float 与丒丘一丌不万万丘, float 丂三丘专且不上丌丂) { }

	internal void 丐丟丘丟丌丈丆丕东(Transform 下丑丞丛丛丏世丐丆, float 丁东七丗丑丁专万丒 = 0) { }

	internal void 丑丝丁与丒丆丑丆丟(Texture 丅东不丄与丕丗一丌, Color 下三东上丆三丘丟丈) { }

	internal void 丑丝丁与丒丆丑丆丟(Texture 丅东不丄与丕丗一丌) { }

	internal void 丒丒专世丞丈丈丁丛() { }

	internal void 丕丁丄丏上东丅丘丅(bool 且三丆丈丙丏东丏业) { }

	internal void 丘丈丑七丞丒东丏丒(float 七丆业专丒丌丌丏丄, float 丄丗丈万丆丅丅丏不, float 与丒丘一丌不万万丘, float 丂三丘专且不上丌丂) { }

	internal override void 业丆丗丒三丌七万丏(Color 下三东上丆三丘丟丈) { }

	internal void 丝业丑世三丙且万丂(Vector3 三三丟丝丕丝上丕专) { }

}
