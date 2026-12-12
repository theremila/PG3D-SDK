//Type is in global namespace

internal sealed class WheelSpinner : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 专丙丌丏一专万且丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelSpinner <>4__this; //Field offset: 0x20
		public float finalRotation; //Field offset: 0x28
		public int fullSpinCount; //Field offset: 0x2C
		public float duration; //Field offset: 0x30
		private Transform <source>5__2; //Field offset: 0x38
		private float <startRotation>5__3; //Field offset: 0x40
		private float <endRotation>5__4; //Field offset: 0x44
		private float <t>5__5; //Field offset: 0x48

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
		public 专丙丌丏一专万且丈(int <>1__state) { }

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
	private Transform spinnerTransfotm; //Field offset: 0x60
	[SerializeField]
	private WheelLayout wheelLayout; //Field offset: 0x68
	[SerializeField]
	private WheelDragger wheelDragger; //Field offset: 0x70
	[SerializeField]
	private bool counterClockwise; //Field offset: 0x78
	[SerializeField]
	private int fullSpinCount; //Field offset: 0x7C
	[SerializeField]
	private float duration; //Field offset: 0x80
	[SerializeField]
	private float randomOffPercent; //Field offset: 0x84
	[SerializeField]
	private AnimationCurve animationCurve; //Field offset: 0x88
	private WheelProgressCellView 丗不丁丙丟下丐丆丈; //Field offset: 0x90
	private Coroutine 丆丞东万丕丆丛上丝; //Field offset: 0x98

	internal WheelProgressCellView 下丟不丂与丛丛丞丒
	{
		internal get { } //Length: 8
	}

	public WheelSpinner() { }

	internal virtual void 丄业丅一一丙丝丘丗(WheelProgressCellView 丗丞丏与万业丘专业) { }

	[IteratorStateMachine(typeof(专丙丌丏一专万且丈))]
	private IEnumerator 下丂丕丁丁下不专丏(float 丈丘丛与丗三丏七东, int 东丅丅丝丈丝丂业丌, float 丆丒丂上丌万丟丗丗) { }

	private void 丒丙丙丑下丛丏东万() { }

	internal WheelProgressCellView 丞上丙丟与下丟与丂() { }

}
