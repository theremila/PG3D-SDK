namespace PGCompany.Campaign._5Chapter;

public sealed class BackgroundAudioSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丆东丛丐三东专三丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x20
		public float fadeDuration; //Field offset: 0x28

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
		public 丆东丛丐三东专三丒(int <>1__state) { }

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
	private sealed class 丘丌丞丄丐丞丈三丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float duration; //Field offset: 0x20
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x28
		public float to; //Field offset: 0x30
		public float from; //Field offset: 0x34
		private float <time>5__2; //Field offset: 0x38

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
		public 丘丌丞丄丐丞丈三丅(int <>1__state) { }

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
	private sealed class 业丝丞丒万下三下丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float fadeDuration; //Field offset: 0x20
		public BackgroundAudioSwitcher <>4__this; //Field offset: 0x28
		public AudioClip newClip; //Field offset: 0x30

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
		public 业丝丞丒万下三下丏(int <>1__state) { }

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

	public static AudioSource AudioSource; //Field offset: 0x0
	private static float 三丝不丈丅丌丄万丛; //Field offset: 0x8
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0x50
	[Min(0)]
	[SerializeField]
	private float defaultFadeDuration; //Field offset: 0x58
	[SerializeField]
	private bool playBackgroundMusicOnStart; //Field offset: 0x5C
	[SerializeField]
	private AudioClip battleClip; //Field offset: 0x60
	[SerializeField]
	private AudioClip bossClip; //Field offset: 0x68
	private Coroutine 丕丛丒丗丙一丆丂丂; //Field offset: 0x70

	private static BackgroundAudioSwitcher() { }

	public BackgroundAudioSwitcher() { }

	private void Awake() { }

	public void EnterBattle() { }

	public void EnterBoss() { }

	public void PlayTrack(AudioClip 世丁专一万丐不丛丈, Nullable<Single> 上三丐丂丐丟丞丆丘 = null, bool 丘丟丈不丂丈丏一上 = false) { }

	public static void SetBackgroundMusicEnabled(bool 丗三丛丄与丁丆丗丆) { }

	public static void SetBackgroundMusicVolume(float 上丌世丄东丕丂丆专) { }

	private void Start() { }

	public void StopTrack(Nullable<Single> 上三丐丂丐丟丞丆丘 = null) { }

	[IteratorStateMachine(typeof(丘丌丞丄丐丞丈三丅))]
	private IEnumerator 一丛丑上专一丙丒丏(float 且丆丑不丄且丂东与, float 丌丆丆丘丞丁一丘且, float 丆丒丂上丌万丟丗丗) { }

	[IteratorStateMachine(typeof(丆东丛丐三东专三丒))]
	private IEnumerator 丐东一丟且东丞丝世(float 上三丐丂丐丟丞丆丘) { }

	[IteratorStateMachine(typeof(业丝丞丒万下三下丏))]
	private IEnumerator 东丒丒丑丞业丁丟丛(AudioClip 世业丁三丕东业与丙, float 上三丐丂丐丟丞丆丘) { }

	private void 丝业丛丗丛且专丟专() { }

	private void 丟一东业丐丏专丛一() { }

}
