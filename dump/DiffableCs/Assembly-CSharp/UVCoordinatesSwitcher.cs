//Type is in global namespace

internal sealed class UVCoordinatesSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丆丆丅一不丙丘丏世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UVCoordinatesSwitcher <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 丆丆丅一不丙丘丏世(int <>1__state) { }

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
	private List<Vector2> uvOffsets; //Field offset: 0x50
	[SerializeField]
	private List<Single> delays; //Field offset: 0x58
	[SerializeField]
	private string texturePropertyName; //Field offset: 0x60
	[SerializeField]
	private bool isCyclic; //Field offset: 0x68
	[SerializeField]
	private Renderer rendererToSwitch; //Field offset: 0x70
	private IEnumerator 丅丟丝三丏与世七上; //Field offset: 0x78
	private int 三丏东上丕丕丛丑丁; //Field offset: 0x80

	public UVCoordinatesSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丆丆丅一不丙丘丏世))]
	private IEnumerator 丗世丟一丈丏万三丑(int 专丞世三丂专七丞丂) { }

}
