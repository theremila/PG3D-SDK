//Type is in global namespace

internal sealed class TurretControllerScene_PoisonPlant : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 一下丟上丐七丈下丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_PoisonPlant <>4__this; //Field offset: 0x20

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
		public 一下丟上丐七丈下丒(int <>1__state) { }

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

	[Header("PoisonPlant")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x2A0
	[SerializeField]
	private GameObject chargePrefab; //Field offset: 0x2A8
	[SerializeField]
	private float chargeSpeed; //Field offset: 0x2B0
	public Transform shotPoint; //Field offset: 0x2B8
	public float angle; //Field offset: 0x2C0

	public TurretControllerScene_PoisonPlant() { }

	[IteratorStateMachine(typeof(一下丟上丐七丈下丒))]
	private IEnumerator 丐业下丅且丆丆专丅() { }

	protected virtual void 丟丗丁丒丑一丏丟不() { }

}
