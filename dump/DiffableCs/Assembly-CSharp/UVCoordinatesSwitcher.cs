//Type is in global namespace

internal sealed class UVCoordinatesSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 万丟业丄丗业丗三丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万丟业丄丗业丗三丛(int <>1__state) { }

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
	private IEnumerator 丕丛三丙丏万三丑丙; //Field offset: 0x78
	private int 丐三丈不丕丌丞丟丅; //Field offset: 0x80

	public UVCoordinatesSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(万丟业丄丗业丗三丛))]
	private IEnumerator 上丕与不七万丒丌七(int 丂丑且七丏且丄丆丌) { }

}
