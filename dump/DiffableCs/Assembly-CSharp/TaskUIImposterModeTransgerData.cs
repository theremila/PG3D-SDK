//Type is in global namespace

internal sealed class TaskUIImposterModeTransgerData : TaskUIImposterModeAbstract
{
	[CompilerGenerated]
	private sealed class 下专三丏丆丏不一不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TaskUIImposterModeTransgerData <>4__this; //Field offset: 0x20
		private int <days>5__2; //Field offset: 0x28
		private int <hours>5__3; //Field offset: 0x2C
		private int <mins>5__4; //Field offset: 0x30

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
		public 下专三丏丆丏不一不(int <>1__state) { }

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
	private float barTime; //Field offset: 0x68
	[SerializeField]
	private UISprite progressBar; //Field offset: 0x70
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x78
	[SerializeField]
	private UILabel percentLabel; //Field offset: 0x80
	[SerializeField]
	private GameObject state_Initial; //Field offset: 0x88
	[SerializeField]
	private GameObject state_Bar; //Field offset: 0x90
	[SerializeField]
	private GameObject completeMessage; //Field offset: 0x98
	private float 下丘不丈七下丙丕上; //Field offset: 0xA0
	public AudioClip fillingClip; //Field offset: 0xA8
	public AudioSource audioSource; //Field offset: 0xB0
	private Coroutine 且丘丙丏丄丐丕丙丗; //Field offset: 0xB8

	public TaskUIImposterModeTransgerData() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_OnStartButtonPressed() { }

	[IteratorStateMachine(typeof(下专三丏丆丏不一不))]
	private IEnumerator 丈丏丁一七丙丑丘丙() { }

	protected virtual void 丑万丙丈与丒丆丘七() { }

	protected virtual void 丕丙七万丛业丑万万() { }

	private void 丞业下丘万万一丏与() { }

}
