//Type is in global namespace

public class Gravitan : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丗下三丌一丑一不丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗下三丌一丑一不丄(int <>1__state) { }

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
	private bool 丈七丌丙业专丅丂丝; //Field offset: 0x38
	private bool 业丄丞丕丄丘七专七; //Field offset: 0x39

	public Gravitan() { }

	private void OnTriggerEnter(Collider 丌丝丅丈丛丑下丕丐) { }

	private void OnTriggerExit(Collider 丌丝丅丈丛丑下丕丐) { }

	[IteratorStateMachine(typeof(丗下三丌一丑一不丄))]
	private IEnumerator 万万丅丈丒丈丁丘丅(float 丘丗丙上且三丒丏丛) { }

}
