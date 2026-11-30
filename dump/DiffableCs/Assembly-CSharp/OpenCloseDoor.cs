//Type is in global namespace

internal class OpenCloseDoor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 且世丗丂丅丑丌下业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且世丗丂丅丑丌下业(int <>1__state) { }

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
	private sealed class 丕丙专丙世七世七丘 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丕丙专丙世七世七丘(int <>1__state) { }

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
	private float 丁丕丘世丐专世丁三; //Field offset: 0x60
	[SerializeField]
	private AudioSource myAudio; //Field offset: 0x68
	[SerializeField]
	private AudioClip openSound; //Field offset: 0x70
	[SerializeField]
	private AudioClip closeSound; //Field offset: 0x78
	private Coroutine 世丐三七丐一上丅业; //Field offset: 0x80
	private Coroutine 上且丅丆三丈且不丄; //Field offset: 0x88

	public OpenCloseDoor() { }

	private void Awake() { }

	public void StartCloseDoor(bool 且与下丒丛七七丆丂 = false) { }

	public void StartOpenDoor() { }

	private void 丄万丏专东丟丌业丙() { }

	[IteratorStateMachine(typeof(且世丗丂丅丑丌下业))]
	private IEnumerator 上丐业丆丄丙丗专丏() { }

	[IteratorStateMachine(typeof(丕丙专丙世七世七丘))]
	private IEnumerator 不丕丄丝上丘丕丁丗() { }

	private void 丕东丌丙下三丒三丌() { }

}
