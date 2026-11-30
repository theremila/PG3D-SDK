namespace PGCompany.Campaign._5Chapter;

public sealed class BackgroundAudioSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 七一丐丆丘且丟丏东 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七一丐丆丘且丟丏东(int <>1__state) { }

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
	private sealed class 下三丞下丟与七丝丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 下三丞下丟与七丝丏(int <>1__state) { }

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
	private sealed class 专东万与三丙丞丄丘 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专东万与三丙丞丄丘(int <>1__state) { }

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
	private static float 万下丝丂不万丝丄与; //Field offset: 0x8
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
	private Coroutine 丒丈丂丗万上业一且; //Field offset: 0x70

	private static BackgroundAudioSwitcher() { }

	public BackgroundAudioSwitcher() { }

	private void Awake() { }

	public void EnterBattle() { }

	public void EnterBoss() { }

	public void PlayTrack(AudioClip 丞丌专丝万丟丄丁丂, Nullable<Single> 丝且丟丒一七丞丕丞 = null, bool 丏下不东世一七丏丈 = false) { }

	public static void SetBackgroundMusicEnabled(bool 丄丌万一专丁丆丕丄) { }

	public static void SetBackgroundMusicVolume(float 丒丌七且丂丝不不丗) { }

	private void Start() { }

	public void StopTrack(Nullable<Single> 丝且丟丒一七丞丕丞 = null) { }

	private void 丈丕丗世业专业丟丑() { }

	[IteratorStateMachine(typeof(下三丞下丟与七丝丏))]
	private IEnumerator 丈丟丒下上丘七丘东(float 七丆业专丒丌丌丏丄, float 丄丗丈万丆丅丅丏不, float 上丆丗丙丐丘丅丄丈) { }

	private void 不丕丐丂东下上与一() { }

	[IteratorStateMachine(typeof(专东万与三丙丞丄丘))]
	private IEnumerator 世东丌一且丕丟丟丆(AudioClip 丅丄丝丂丕丕丟丄丁, float 丝且丟丒一七丞丕丞) { }

	[IteratorStateMachine(typeof(七一丐丆丘且丟丏东))]
	private IEnumerator 丛七三丆东丐丄上与(float 丝且丟丒一七丞丕丞) { }

}
