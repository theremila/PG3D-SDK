//Type is in global namespace

[RequireComponent(typeof(TextMesh))]
internal sealed class TextMeshCountdown : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 世专专丌丟业丟丐不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TextMeshCountdown <>4__this; //Field offset: 0x20
		public float time; //Field offset: 0x28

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
		public 世专专丌丟业丟丐不(int <>1__state) { }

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
	private float TimeInSeconds; //Field offset: 0x50
	[SerializeField]
	private bool isStartOnEnable; //Field offset: 0x54
	private TextMesh 丅与丆上丛与万丄下; //Field offset: 0x58
	private Coroutine 不丌三丞丑丆且业上; //Field offset: 0x60

	public TextMeshCountdown() { }

	private void Awake() { }

	public void SetCountdown(float 丏一丒上丛丝丏三丌) { }

	[IteratorStateMachine(typeof(世专专丌丟业丟丐不))]
	private IEnumerator 不专三丅丝丅世丐专(float 丏一丒上丛丝丏三丌) { }

}
