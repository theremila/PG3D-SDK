//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class OnClickDestroy : MonoBehaviour, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 丑上丝且专丁世丙丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OnClickDestroy <>4__this; //Field offset: 0x20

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
		public 丑上丝且专丁世丙丑(int <>1__state) { }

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

	public bool DestroyByRpc; //Field offset: 0x28

	public OnClickDestroy() { }

	[IteratorStateMachine(typeof(丑上丝且专丁世丙丑))]
	[业丟世丏丈丆东丐丒]
	internal IEnumerator DestroyRpc() { }

	public void OnClick() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

}
