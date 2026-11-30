//Type is in global namespace

internal sealed class OpenCloseDoorTriggerByPlayers : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Player_move_c, Boolean> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丙丁万丕业世丝丌丟(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丁专丄万丕丈专且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OpenCloseDoorTriggerByPlayers <>4__this; //Field offset: 0x20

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
		public 丘丁专丄万丕丈专且(int <>1__state) { }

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

	private List<Player_move_c> 丗丘丈丞世丌专丕丙; //Field offset: 0x50
	[SerializeField]
	private List<OpenCloseDoor> doors; //Field offset: 0x58
	[SerializeField]
	private List<AudioSource> doorsAudioSource; //Field offset: 0x60
	[SerializeField]
	private AudioClip openDoorAudioClip; //Field offset: 0x68
	[SerializeField]
	private AudioClip closeDoorAudioClip; //Field offset: 0x70
	[SerializeField]
	private AudioClip forceCloseDoorAudioClip; //Field offset: 0x78
	[SerializeField]
	private AudioClip forceOpenDoorAudioClip; //Field offset: 0x80
	private bool 一与丒与不丂东丞七; //Field offset: 0x88
	[SerializeField]
	private List<GameObject> enableWhenForceClose; //Field offset: 0x90
	[SerializeField]
	private List<Collider> allDoorsColliders; //Field offset: 0x98
	private bool 三丁丕下丟不丞与丟; //Field offset: 0xA0
	private bool 业丑丙丟世丆业专丄; //Field offset: 0xA1
	private bool 丒丑下丗一世三丂丘; //Field offset: 0xA2
	private bool 丘万业丄丘丏丒丒丈; //Field offset: 0xA3
	private bool 下丄丆丕丞丗丞丒七; //Field offset: 0xA4

	private int 丒丟东丅丒且七丟丛
	{
		private get { } //Length: 60
	}

	public OpenCloseDoorTriggerByPlayers() { }

	private void OnTriggerEnter(Collider 东丙丘丘万七且专丗) { }

	private void OnTriggerExit(Collider 东丙丘丘万七且专丗) { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丘丁专丄万丕丈专且))]
	private IEnumerator 一丙且丅上丛且丌下() { }

	private void 丂丈丝一丘下三丅丐(bool 丄丄三三丈上专丗丌 = false) { }

	private void 丄七丁专丅丞东丐七() { }

	private int 丄丌丒七上丞丑丘丏() { }

	private void 丅丂丄世丗丌丛七丐(bool 下不东业上丘丑丏丄) { }

	private void 丑丘丟丘丙丒丒丟丅() { }

	private void 且丈丘上丄专丗专丕(AudioClip 丛丝专丘且丞丒丝丅) { }

	internal void 丘世丂丛且丅丅丗丛() { }

	private void 东不丞东丂不丄不丕() { }

	private void 东丒世丑丏丅与与万() { }

	private void 丞丟丛丄丕丞丈丁专() { }

	private void 丟丅丆丂丌丂与专丏() { }

	private void 丟丆东丆丑丙丗世丘() { }

	internal void 丟丘世丙世丕丁丅不() { }

}
