//Type is in global namespace

internal class OpenCloseDoor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁丞丞丗不丐丐不丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoor <>4__this; //Field offset: 0x20
		private float <currentDeltaTime>5__2; //Field offset: 0x28
		private Vector3 <startPosition>5__3; //Field offset: 0x2C
		private Quaternion <startRotation>5__4; //Field offset: 0x38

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
		public 丁丞丞丗不丐丐不丒(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 业一万三丑丞丆丝丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoor <>4__this; //Field offset: 0x20
		private float <currentDeltaTime>5__2; //Field offset: 0x28
		private Vector3 <startPosition>5__3; //Field offset: 0x2C
		private Quaternion <startRotation>5__4; //Field offset: 0x38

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
		public 业一万三丑丞丆丝丘(int <>1__state) { }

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
	private Vector3 _openPositionDoor; //Field offset: 0x20
	[SerializeField]
	private Vector3 _closePositionDoor; //Field offset: 0x2C
	[SerializeField]
	private bool calculateRotation; //Field offset: 0x38
	[SerializeField]
	private Quaternion _openRotationDoor; //Field offset: 0x3C
	[SerializeField]
	private Quaternion _closeRotationDoor; //Field offset: 0x4C
	[SerializeField]
	private float _deltaTime; //Field offset: 0x5C
	private float 万丌不丏丟与不丐丞; //Field offset: 0x60
	[SerializeField]
	private AudioSource myAudio; //Field offset: 0x68
	[SerializeField]
	private AudioClip openSound; //Field offset: 0x70
	[SerializeField]
	private AudioClip closeSound; //Field offset: 0x78
	private Coroutine 一丑丆丈专丘丗下丐; //Field offset: 0x80
	private Coroutine 上丅业丆专丝三与丕; //Field offset: 0x88

	public OpenCloseDoor() { }

	private void Awake() { }

	public void StartCloseDoor(bool 丈丐下丞丗丟丗一丟 = false) { }

	public void StartOpenDoor() { }

	[IteratorStateMachine(typeof(丁丞丞丗不丐丐不丒))]
	private IEnumerator 丁丞七一丄不且下与() { }

	private void 丅东七丙丗三丂丘丂() { }

	[IteratorStateMachine(typeof(业一万三丑丞丆丝丘))]
	private IEnumerator 丈丕丙丟上一丒七不() { }

	private void 丒丂丘丂丅丄丗丑丝() { }

}
