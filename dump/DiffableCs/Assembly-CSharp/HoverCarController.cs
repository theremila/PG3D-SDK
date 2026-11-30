//Type is in global namespace

internal class HoverCarController : TransportControllerBase, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class 丄万丝丏丌丘世业与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HoverCarController <>4__this; //Field offset: 0x20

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
		public 丄万丝丏丌丘世业与(int <>1__state) { }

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
	private sealed class 丆世丒丗丝不东丘丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HoverCarController <>4__this; //Field offset: 0x20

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
		public 丆世丒丗丝不东丘丝(int <>1__state) { }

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
	private sealed class 不丆东丅丌丑万七一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HoverCarController <>4__this; //Field offset: 0x20
		public string viewId; //Field offset: 0x28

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
		public 不丆东丅丌丑万七一(int <>1__state) { }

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
	private sealed class 丗丌东业丆专丕三丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timeDelay; //Field offset: 0x20
		public HoverCarController <>4__this; //Field offset: 0x28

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
		public 丗丌东业丆专丕三丅(int <>1__state) { }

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

	private const float 东万丏丏丌丛七丂且; //Field offset: 0x0
	public HoverCarEngine engine; //Field offset: 0xF0
	public HoverCarView view; //Field offset: 0xF8
	public GameObject[] colliders; //Field offset: 0x100
	public float maxSpeedGetOutPlayer; //Field offset: 0x108
	public float maxDamageGetOutPlayer; //Field offset: 0x10C
	[Header("Sound Params")]
	public AudioSource engineAudioSource; //Field offset: 0x110
	public AudioSource freeAudioSource; //Field offset: 0x118
	public AudioSource gravelSource; //Field offset: 0x120
	public AudioClip engineStart; //Field offset: 0x128
	public AudioClip engineOn; //Field offset: 0x130
	public AudioClip engineStop; //Field offset: 0x138
	public AudioClip bump; //Field offset: 0x140
	public AudioClip gear; //Field offset: 0x148
	public AudioClip fire; //Field offset: 0x150
	public AudioClip horn; //Field offset: 0x158
	public AudioClip[] hitSound; //Field offset: 0x160
	public int gears; //Field offset: 0x168
	public float maxSpeed; //Field offset: 0x16C
	public float pitchStep; //Field offset: 0x170
	public AnimationCurve pitchCurve; //Field offset: 0x178
	private int 丁丏丙世东丂东丂专; //Field offset: 0x180
	public bool isAccelerates; //Field offset: 0x184
	private float 丁东丅丙丂一丗业丛; //Field offset: 0x188
	private float 东上世丒丁三丐丙与; //Field offset: 0x18C
	private float 世三丅上丟丂丙丟丁; //Field offset: 0x190
	private Player_move_c[] 丗丞丙专业丅丁业三; //Field offset: 0x198
	private Vector3 下丑三丄丞万上且丑; //Field offset: 0x1A0
	private 丗万丘丝丈丕七一一 丅万东丑业七丁丗一; //Field offset: 0x1B0
	private 丗万丘丝丈丕七一一 丟丕东上世丆与业三; //Field offset: 0x1B8
	private 丗万丘丝丈丕七一一 丂与东丁丁世丗丄不; //Field offset: 0x1C0
	private 丗万丘丝丈丕七一一 一丐丄万上丁丒丈丙; //Field offset: 0x1C8
	private 丗万丘丝丈丕七一一 丂一丙丄丗丌世且丆; //Field offset: 0x1D0
	private float 下丐丙丁上丆不万丌; //Field offset: 0x1D8
	[CompilerGenerated]
	private float <丌丏丕丗丏丝三丑丐>k__BackingField; //Field offset: 0x1DC
	private Coroutine 丐七丝丁东丑丅丈丙; //Field offset: 0x1E0
	private bool 丅七丕与下丄万丁丙; //Field offset: 0x1E8

	internal virtual Player_move_c[] 丁丟丂三丛上丑丒一
	{
		internal get { } //Length: 8
	}

	internal virtual 丟不丈丐丞且业丘丁 七且丐丆丐丏下七丈
	{
		internal get { } //Length: 6
	}

	internal virtual float 七丕且丄上东业丈丟
	{
		internal get { } //Length: 161
	}

	internal virtual Transform 丄且丂丄与丈上东丘
	{
		internal get { } //Length: 7
	}

	internal virtual TransportEngineBase 下丑七丂专一丏与丆
	{
		internal get { } //Length: 8
	}

	internal virtual 丌三丗世丞三丆丒丘 丌三丗世丞三丆丒丘
	{
		internal get { } //Length: 6
	}

	internal virtual string 不上丛丁丒丙丙万且
	{
		internal get { } //Length: 44
	}

	internal virtual TransportViewBase 与七七丒业世丛丁丏
	{
		internal get { } //Length: 8
	}

	internal virtual float 与上与丌万丌丗不丗
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	internal virtual GameObject[] 丏丆丅丕下且丆丄一
	{
		internal get { } //Length: 8
	}

	internal virtual string 丐下丁与一丑不丑业
	{
		internal get { } //Length: 44
	}

	internal virtual 丞不不丆丘丄丘丛万 丞不不丆丘丄丘丛万
	{
		internal get { } //Length: 6
	}

	internal virtual 丟不丈丐丞且业丘丁 丟丟丝丗与业万与丙
	{
		internal get { } //Length: 6
	}

	public HoverCarController() { }

	protected virtual void Awake() { }

	protected virtual void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	protected virtual void Update() { }

	protected Vector2 一丅丘一丞三专且且() { }

	internal virtual void 一上且下上丛丄丙丞(bool 专丞丂业丕丄丈丘丄) { }

	internal void 丁丄丈丄丟丌与丌丝() { }

	internal virtual Player_move_c[] 丁丈丘一下上与万丂() { }

	[IteratorStateMachine(typeof(丆世丒丗丝不东丘丝))]
	private IEnumerator 七丌三丟下丏丞东世() { }

	internal virtual 丟不丈丐丞且业丘丁 七东丒且不万一丅专() { }

	protected virtual void 丄丐丁丆丗丝丂丏业(int 丙七丘专上丑丄丆丌) { }

	[IteratorStateMachine(typeof(丄万丝丏丌丘世业与))]
	private IEnumerator 丅与丛东丐丝丂丄丞() { }

	protected Vector2 丅专丛丕一且丒业丟() { }

	[CompilerGenerated]
	private float 丆丅丘丘丄丒丗不丘() { }

	internal virtual void 三丌世上丂丕丌上下(三业丟丘丐万丁丛丟 七三丝丌且丈丆丑丒) { }

	[CompilerGenerated]
	private float 上丂丕丝丌丒七丘下() { }

	internal virtual 丞不不丆丘丄丘丛万 上丄一丛一丙丟丏一() { }

	internal virtual string 上丈丂丑丆丞丑万丈() { }

	[IteratorStateMachine(typeof(不丆东丅丌丑万七一))]
	protected virtual IEnumerator 丌下丟下业下丁丙丗(string 与丗下丗丑丏世与丏) { }

	internal virtual TransportEngineBase 丌丕下丐三丝丄东下() { }

	[CompilerGenerated]
	internal virtual float 丌业下丑丙三东与下() { }

	internal virtual bool 不丁丁三丙丕业丟下() { }

	internal virtual Transform 不丄丗丝且丗东丙东() { }

	[IteratorStateMachine(typeof(丗丌东业丆专丕三丅))]
	protected virtual IEnumerator 不丟东专丒丞与丄一(float 世世专丁丅丒业三下) { }

	[CompilerGenerated]
	internal virtual void 与丂业世丂丆丑丈上(float 丞丟丟上七丗不下丐) { }

	internal virtual 丌三丗世丞三丆丒丘 与三丞且丛丄丙丆下() { }

	[CompilerGenerated]
	private float 与业丑丄丟东专丞丕() { }

	internal virtual GameObject[] 丐丆上不上丏不丗丙() { }

	internal virtual TransportViewBase 丒专丄丕丌万业丆万() { }

	internal virtual string 丗丆一与丒丂丐丕丒() { }

	private void 且七且丈东三丅一丛() { }

	private int 业丘丝世丆丑丘万丝(float 丟丒丞东丏丆丏丝专) { }

	[CompilerGenerated]
	private float 丛丂丕不不丆不业丐() { }

	internal virtual 丟不丈丐丞且业丘丁 丝下下丟下丁丁世丑() { }

	private void 丝丘东不丘下丑世丑() { }

	internal virtual float 丞丆丂丝丏丄丐业丞() { }

	private void 丟丕丆丑与专七丌丝(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

}
