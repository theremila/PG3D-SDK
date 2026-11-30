//Type is in global namespace

public class Gravitan : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丌丄业下世丁万丆下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Gravitan <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 丌丄业下世丁万丆下(int <>1__state) { }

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

	public Vector3 gravitation; //Field offset: 0x20
	[SerializeField]
	private bool instaJump; //Field offset: 0x2C
	[SerializeField]
	private bool changeGravityModifier; //Field offset: 0x2D
	[Range(0.1, 2)]
	[SerializeField]
	private float gravityModifier; //Field offset: 0x30
	[SerializeField]
	private float delayBeforeAddGravitan; //Field offset: 0x34
	private bool 下专丈业一世丄丁七; //Field offset: 0x38
	private bool 丌丂丑丌丕专丑业丐; //Field offset: 0x39

	public Gravitan() { }

	private void OnTriggerEnter(Collider 一东上上丐与丘丐东) { }

	private void OnTriggerExit(Collider 一东上上丐与丘丐东) { }

	[IteratorStateMachine(typeof(丌丄业下世丁万丆下))]
	private IEnumerator 专上下丌世丑丟丆丛(float 丄专丄世与与丆丏丙) { }

}
