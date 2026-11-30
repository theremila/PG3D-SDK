//Type is in global namespace

internal sealed class MobAudioComponent : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丟丏丐丁丌一丄丆丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MobAudioComponent <>4__this; //Field offset: 0x20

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
		public 丟丏丐丁丌一丄丆丙(int <>1__state) { }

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
	private AudioSource audioSource; //Field offset: 0x50
	[SerializeField]
	private AudioClip idleSound; //Field offset: 0x58
	[SerializeField]
	private bool randomPauseInIdleSound; //Field offset: 0x60
	[SerializeField]
	private float minTimePause; //Field offset: 0x64
	[SerializeField]
	private float maxTimePause; //Field offset: 0x68
	private float 上丝丄丐丐东三专与; //Field offset: 0x6C
	private float 丕且专丑丛丘丅丅丞; //Field offset: 0x70
	[SerializeField]
	private bool idleSoundIsStepSound; //Field offset: 0x74
	[SerializeField]
	private AudioClip stepSound; //Field offset: 0x78
	[SerializeField]
	private AudioClip attackSound; //Field offset: 0x80
	[SerializeField]
	private AudioClip takeDamageSound; //Field offset: 0x88
	[SerializeField]
	private AudioClip deathSound; //Field offset: 0x90
	[SerializeField]
	private AudioClip voiceSound; //Field offset: 0x98
	private bool 三丐丙且七一东与万; //Field offset: 0xA0
	private float 丄丈世丕东下丑丐丁; //Field offset: 0xA4

	public MobAudioComponent() { }

	public void PlayVoiceSound() { }

	private void Start() { }

	private void 丂丅丅世七丆丈专丛(AudioClip 丛丝专丘且丞丒丝丅) { }

	internal void 丆七下丑世丏丈不东() { }

	[IteratorStateMachine(typeof(丟丏丐丁丌一丄丆丙))]
	private IEnumerator 上丒丏丛丌丂不不业() { }

	internal void 世丌丛丁丑丝一与世() { }

	private bool 东丝丁丌上丑世丟丈() { }

	private void 丞丑专丏丙丆上丁丌(AudioClip 丛丝专丘且丞丒丝丅) { }

	internal void 丞东丞丄七东丝且丒() { }

	private void 丟丈三丅丘专丆丅不() { }

}
