//Type is in global namespace

internal sealed class ScreenSizePrefabSelector : PGBehaviour
{
	private class Selection
	{
		[Header("Ratio from (inclusive)")]
		[SerializeField]
		private float ratioFrom; //Field offset: 0x10
		[Header("Ratio to (inclusive)")]
		[SerializeField]
		private float ratioTo; //Field offset: 0x14
		[SerializeField]
		private GameObject target; //Field offset: 0x18

		public float RatioFrom
		{
			 get { } //Length: 6
		}

		public float RatioTo
		{
			 get { } //Length: 6
		}

		public GameObject Target
		{
			 get { } //Length: 5
		}

		public Selection() { }

		public float get_RatioFrom() { }

		public float get_RatioTo() { }

		public GameObject get_Target() { }

	}

	[CompilerGenerated]
	private sealed class 世上丙七丝丑不专三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ScreenSizePrefabSelector <>4__this; //Field offset: 0x20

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
		public 世上丙七丝丑不专三(int <>1__state) { }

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
	private List<Selection> selections; //Field offset: 0x50
	[SerializeField]
	private Selection defaultSelection; //Field offset: 0x58
	[Header("Amount of digits after the decimal point when comparing screen ratios")]
	[SerializeField]
	private int precision; //Field offset: 0x60

	public ScreenSizePrefabSelector() { }

	private void OnEnable() { }

	private bool 一丝丅丈丑丑丆专丕(Selection 专三丟丈与丑丗丘丄, float 不丛业丗业专万丝丁) { }

	private void 一丞丈丂丐丄丟丕丆() { }

	private float 丁丁下丈下丄丙七上(float 丞丟丟上七丗不下丐, int 丂三丕三丒七一丞丅) { }

	[IteratorStateMachine(typeof(世上丙七丝丑不专三))]
	private IEnumerator 丒上丛不专丅不丁与() { }

}
