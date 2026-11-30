//Type is in global namespace

internal sealed class WheelSpinner : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 丗万丐丒三东下专七 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗万丐丒三东下专七(int <>1__state) { }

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
	private WheelProgressCellView 丗专丅丅丈丞业万丛; //Field offset: 0x90
	private Coroutine 丞与三不东丄丙丄世; //Field offset: 0x98

	internal WheelProgressCellView 上丈丟丗且万且丝丑
	{
		internal get { } //Length: 8
	}

	public WheelSpinner() { }

	private void 丑丗业丏丈丂万三专() { }

	[IteratorStateMachine(typeof(丗万丐丒三东下专七))]
	private IEnumerator 世丄世丆丒专丝丛丅(float 上与丞丁丐丂丗世丗, int 上丆且不一一世丟丟, float 上丆丗丙丐丘丅丄丈) { }

	internal WheelProgressCellView 丝丒丈不且丕丗丄丏() { }

	internal virtual void 丟七丆丘东丝东丘与(WheelProgressCellView 丐下丝丁丁丏丆万丁) { }

}
