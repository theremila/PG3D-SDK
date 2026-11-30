//Type is in global namespace

public class RubickCubeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆丐业丒丝丅丞丄丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RubickCubeController <>4__this; //Field offset: 0x20
		public 丏不且丄丌丝丁七世 face; //Field offset: 0x28
		private Transform <targetTransform>5__2; //Field offset: 0x30
		private float <duration>5__3; //Field offset: 0x38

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
		public 丆丐业丒丝丅丞丄丑(int <>1__state) { }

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

	internal enum 丏不且丄丌丝丁七世 : int
	{
		Blue = 0,
		Red = 1,
		Orange = 2,
		Green = 3,
		Violet = 4,
		White = 5,
	}

	[CompilerGenerated]
	private sealed class 丐世丘丕丛丘三丙丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RubickCubeController <>4__this; //Field offset: 0x20
		private int <prev>5__2; //Field offset: 0x28
		private int <cur>5__3; //Field offset: 0x2C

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
		public 丐世丘丕丛丘三丙丈(int <>1__state) { }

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

	[Header("Behavior settings")]
	public Transform BlueLookAt; //Field offset: 0x20
	public Transform RedLookAt; //Field offset: 0x28
	public Transform OrangeLookAt; //Field offset: 0x30
	public Transform GreenLookAt; //Field offset: 0x38
	public Transform VioletLookAt; //Field offset: 0x40
	public Transform WhiteLookAt; //Field offset: 0x48
	public UnityEvent onBlue; //Field offset: 0x50
	public UnityEvent onRed; //Field offset: 0x58
	public UnityEvent onOrange; //Field offset: 0x60
	public UnityEvent onGreen; //Field offset: 0x68
	public UnityEvent onViolet; //Field offset: 0x70
	public UnityEvent onWhite; //Field offset: 0x78
	[Header("Random behaviour settings")]
	public bool enableRandom; //Field offset: 0x80
	public float intervalBetweenConstructions; //Field offset: 0x84
	private IEnumerator 一丁丞丕丄丕丛且三; //Field offset: 0x88
	public Transform Center; //Field offset: 0x90
	public float rotationDuration; //Field offset: 0x98

	public RubickCubeController() { }

	public void ConstructFace(丏不且丄丌丝丁七世 业丒丞丙且丟丁业丕) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丐世丘丕丛丘三丙丈))]
	public IEnumerator RandomRoutine() { }

	[IteratorStateMachine(typeof(丆丐业丒丝丅丞丄丑))]
	private IEnumerator 丁丕丑丘丗专万专下(丏不且丄丌丝丁七世 业丒丞丙且丟丁业丕) { }

}
