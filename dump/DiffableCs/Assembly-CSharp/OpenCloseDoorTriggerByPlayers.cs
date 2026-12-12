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

		internal bool 丂丟丞且万丟一下专(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 专丏丙不丌世丄丕丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专丏丙不丌世丄丕丗(int <>1__state) { }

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

	private List<Player_move_c> 丄丑丘世东丈丅丐丌; //Field offset: 0x50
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
	private bool 业七世丁七丑丒一丏; //Field offset: 0x88
	[SerializeField]
	private List<GameObject> enableWhenForceClose; //Field offset: 0x90
	[SerializeField]
	private List<Collider> allDoorsColliders; //Field offset: 0x98
	private bool 下三丞不丟丈且丌丗; //Field offset: 0xA0
	private bool 丙业丄三丛与上东丝; //Field offset: 0xA1
	private bool 丂丘专丛业丏世下丁; //Field offset: 0xA2
	private bool 丟七一丙丘东丑专丒; //Field offset: 0xA3
	private bool 七丄七丞东丛与专一; //Field offset: 0xA4

	private int 丆丕丆丒丈丈三丁丘
	{
		private get { } //Length: 60
	}

	public OpenCloseDoorTriggerByPlayers() { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	private void OnTriggerExit(Collider 丙丁不下下丅东丄三) { }

	private void Start() { }

	private void Update() { }

	private void 丂与三七丂丕且丒丒() { }

	private void 丄上丂不七丄丕与丆() { }

	private int 丈丑世丄丒且丕下丑() { }

	internal void 上丆东丘丞上丛丗丟() { }

	[IteratorStateMachine(typeof(专丏丙不丌世丄丕丗))]
	private IEnumerator 上且业丈丐下丆世丅() { }

	private void 下万下万万丆三丂丕() { }

	private void 丏丕丑丂万丞丆丂与(AudioClip 一丏七下丈万丟丅业) { }

	private void 丏东丄丏下一且世丌() { }

	private void 丒且上丄丅七丛丄丟() { }

	private void 专上一万丒与丑丄与(bool 丗丛丛一下一且丟业) { }

	private void 丘万丆丘丒万专且世() { }

	internal void 业丛丝东丟丂丙下业() { }

	private void 丛与专丛丑丄丒丈丌(bool 丞上丏丏万丒丒不丁 = false) { }

	private void 丝丞丄下丝且丞丙丒() { }

}
