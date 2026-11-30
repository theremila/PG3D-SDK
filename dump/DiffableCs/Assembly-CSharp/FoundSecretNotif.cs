//Type is in global namespace

internal sealed class FoundSecretNotif : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丂丞丆丝丗丕丕丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float s; //Field offset: 0x20
		public FoundSecretNotif <>4__this; //Field offset: 0x28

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
		public 丄丂丞丆丝丗丕丕丙(int <>1__state) { }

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
	private string secretFoundLabelKey; //Field offset: 0x50
	[SerializeField]
	private UILabel label; //Field offset: 0x58
	[SerializeField]
	private float waitTime; //Field offset: 0x60

	public FoundSecretNotif() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丄丂丞丆丝丗丕丕丙))]
	private IEnumerator 丄丌丄三丑丌上业东(float 丆专丆七丛丁丆万丂) { }

}
