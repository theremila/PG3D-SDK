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
	private sealed class 上丅东且丛上丞一丐 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 上丅东且丛上丞一丐(int <>1__state) { }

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

	[IteratorStateMachine(typeof(上丅东且丛上丞一丐))]
	private IEnumerator 一丑丝与专丌丘丛与() { }

	private float 丑丞丄丏不七丗丄丗(float 丞丟丙丅下万丒丙七, int 三丗丛七且世丈丝与) { }

	private void 丒丒丄丆世丂专丂丆() { }

	private bool 专业丝上丅丐丂丞世(Selection 东万上丆业丁万丘丏, float 丁万丏丒丑且丕丂与) { }

}
