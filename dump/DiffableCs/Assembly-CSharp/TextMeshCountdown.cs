//Type is in global namespace

[RequireComponent(typeof(TextMesh))]
internal sealed class TextMeshCountdown : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 七一丄丟丌业下丙下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七一丄丟丌业下丙下(int <>1__state) { }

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
	private TextMesh 上丕专不万丐丝上下; //Field offset: 0x58
	private Coroutine 丏专东丆世与专丞世; //Field offset: 0x60

	public TextMeshCountdown() { }

	private void Awake() { }

	public void SetCountdown(float 与丒丘一丌不万万丘) { }

	[IteratorStateMachine(typeof(七一丄丟丌业下丙下))]
	private IEnumerator 丐丄世一与丌下丄三(float 与丒丘一丌不万万丘) { }

}
