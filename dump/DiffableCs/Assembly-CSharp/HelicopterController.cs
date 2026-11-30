//Type is in global namespace

internal class HelicopterController : TransportControllerBase, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class 丁不上万丞丅丌世丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20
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
		public 丁不上万丞丅丌世丞(int <>1__state) { }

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
	private sealed class 丗下丁万丁东丄丁三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timeDelay; //Field offset: 0x20
		public HelicopterController <>4__this; //Field offset: 0x28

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
		public 丗下丁万丁东丄丁三(int <>1__state) { }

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
	private sealed class 丕丕丘专丑七丁万丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20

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
		public 丕丕丘专丑七丁万丄(int <>1__state) { }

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
	private sealed class 丕业丅丑丅丑万丙丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20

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
		public 丕业丅丑丅丑万丙丟(int <>1__state) { }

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
	public HelicopterEngine engine; //Field offset: 0xF0
	public HelicopterView view; //Field offset: 0xF8
	public GameObject[] colliders; //Field offset: 0x100
	public HelicopterDeadView deadView; //Field offset: 0x108
	[Header("Sound Params")]
	public AudioSource engineAudioSource; //Field offset: 0x110
	public AudioSource skidAudioSource; //Field offset: 0x118
	public AudioSource freeAudioSource; //Field offset: 0x120
	public AudioSource gravelSource; //Field offset: 0x128
	public AudioClip engineStart; //Field offset: 0x130
	public AudioClip engineOn; //Field offset: 0x138
	public AudioClip engineStop; //Field offset: 0x140
	public AudioClip bump; //Field offset: 0x148
	public AudioClip gear; //Field offset: 0x150
	public AudioClip fire; //Field offset: 0x158
	public AudioClip horn; //Field offset: 0x160
	public AudioClip[] hitSound; //Field offset: 0x168
	public int gears; //Field offset: 0x170
	public float maxSpeed; //Field offset: 0x174
	public float pitchStep; //Field offset: 0x178
	public AnimationCurve pitchCurve; //Field offset: 0x180
	private int 丁丏丙世东丂东丂专; //Field offset: 0x188
	public bool isAccelerates; //Field offset: 0x18C
	private float 丁东丅丙丂一丗业丛; //Field offset: 0x190
	private float 东上世丒丁三丐丙与; //Field offset: 0x194
	private float 世三丅上丟丂丙丟丁; //Field offset: 0x198
	private Player_move_c[] 丗丞丙专业丅丁业三; //Field offset: 0x1A0
	private Vector3 下丑三丄丞万上且丑; //Field offset: 0x1A8
	[CompilerGenerated]
	private FreeplayVehicleSpawnPoint <万一三丛丂丐丒丐丕>k__BackingField; //Field offset: 0x1B8
	private bool 丟业丄丘丑不丘三丅; //Field offset: 0x1C0
	private float 丅丒丙丕丏不与不且; //Field offset: 0x1C4
	private float 丑丝丙丈一世丄丗丏; //Field offset: 0x1C8
	private float 丆三业万丙丄三丏丏; //Field offset: 0x1CC
	private bool 丗丄不丈丂丒丈丙与; //Field offset: 0x1D0
	private 丗万丘丝丈丕七一一 丅万东丑业七丁丗一; //Field offset: 0x1D8
	private 丗万丘丝丈丕七一一 丟丕东上世丆与业三; //Field offset: 0x1E0
	private 丗万丘丝丈丕七一一 丂与东丁丁世丗丄不; //Field offset: 0x1E8
	private 丗万丘丝丈丕七一一 一丐丄万上丁丒丈丙; //Field offset: 0x1F0
	private 丗万丘丝丈丕七一一 丈丑万万丑丞七丈丈; //Field offset: 0x1F8
	private 丗万丘丝丈丕七一一 三丕丄丏上丅丅三丝; //Field offset: 0x200
	private 丗万丘丝丈丕七一一 丛丅丂且三业万丄丑; //Field offset: 0x208
	private bool 丄三上东七丂丄丒丙; //Field offset: 0x210
	private float 下丐丙丁上丆不万丌; //Field offset: 0x214
	[CompilerGenerated]
	private readonly float <丄世丅世丒专丞丈丏>k__BackingField; //Field offset: 0x218
	private Coroutine 丐七丝丁东丑丅丈丙; //Field offset: 0x220
	private bool 丅七丕与下丄万丁丙; //Field offset: 0x228

	internal virtual Player_move_c[] 丁丟丂三丛上丑丒一
	{
		internal get { } //Length: 8
	}

	internal FreeplayVehicleSpawnPoint 丂世丆丗丅业世丈上
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal virtual 丟不丈丐丞且业丘丁 七且丐丆丐丏下七丈
	{
		internal get { } //Length: 6
	}

	internal virtual float 七丕且丄上东业丈丟
	{
		[CompilerGenerated]
		internal get { } //Length: 9
	}

	internal virtual Transform 丄且丂丄与丈上东丘
	{
		internal get { } //Length: 30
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

	public HelicopterController() { }

	protected virtual void Awake() { }

	protected void LateUpdate() { }

	protected virtual void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	protected virtual void Update() { }

	private Vector3 一丅丘一丞三专且且() { }

	internal virtual void 一上且下上丛丄丙丞(bool 专丞丂业丕丄丈丘丄) { }

	internal void 丁丄丈丄丟丌与丌丝() { }

	internal virtual Player_move_c[] 丁丈丘一下上与万丂() { }

	[CompilerGenerated]
	private float 七丅与不世丈不丟丙() { }

	[IteratorStateMachine(typeof(丕丕丘专丑七丁万丄))]
	private IEnumerator 七丌三丟下丏丞东世() { }

	internal virtual 丟不丈丐丞且业丘丁 七东丒且不万一丅专() { }

	[CompilerGenerated]
	internal FreeplayVehicleSpawnPoint 七丞下三丞且三且上() { }

	protected virtual void 丄丐丁丆丗丝丂丏业(int 丙七丘专上丑丄丆丌) { }

	[IteratorStateMachine(typeof(丕业丅丑丅丑万丙丟))]
	private IEnumerator 丅与丛东丐丝丂丄丞() { }

	private Vector3 丅专丛丕一且丒业丟() { }

	[CompilerGenerated]
	private float 丅东丛下业丟丞丐下() { }

	[CompilerGenerated]
	internal void 万丌丁丈丑丑东万丆(FreeplayVehicleSpawnPoint 丞丟丟上七丗不下丐) { }

	internal virtual void 三丌世上丂丕丌上下(三业丟丘丐万丁丛丟 七三丝丌且丈丆丑丒) { }

	internal virtual 丞不不丆丘丄丘丛万 上丄一丛一丙丟丏一() { }

	internal virtual string 上丈丂丑丆丞丑万丈() { }

	private void 上丙东上丁且不丝丁() { }

	[CompilerGenerated]
	private float 下万丘丂三专丄丙丒() { }

	[CompilerGenerated]
	private float 下丏三且上万丂与丕() { }

	[IteratorStateMachine(typeof(丁不上万丞丅丌世丞))]
	protected virtual IEnumerator 丌下丟下业下丁丙丗(string 与丗下丗丑丏世与丏) { }

	internal virtual TransportEngineBase 丌丕下丐三丝丄东下() { }

	internal virtual bool 不丁丁三丙丕业丟下() { }

	internal virtual Transform 不丄丗丝且丗东丙东() { }

	[IteratorStateMachine(typeof(丗下丁万丁东丄丁三))]
	protected virtual IEnumerator 不丟东专丒丞与丄一(float 世世专丁丅丒业三下) { }

	internal virtual 丌三丗世丞三丆丒丘 与三丞且丛丄丙丆下() { }

	private void 丏业丅不丘与丙丐丑() { }

	internal virtual GameObject[] 丐丆上不上丏不丗丙() { }

	internal virtual TransportViewBase 丒专丄丕丌万业丆万() { }

	protected virtual void 丗丁下丙下丑上丑丑() { }

	internal virtual string 丗丆一与丒丂丐丕丒() { }

	private void 且七且丈东三丅一丛() { }

	[CompilerGenerated]
	private float 业丏下一下丁丙且丁() { }

	private int 业丘丝世丆丑丘万丝(float 丟丒丞东丏丆丏丝专) { }

	[CompilerGenerated]
	private float 丛不且下丕与丈丄不() { }

	internal virtual 丟不丈丐丞且业丘丁 丝下下丟下丁丁世丑() { }

	private void 丝丘东不丘下丑世丑() { }

	[CompilerGenerated]
	internal virtual float 丞丆丂丝丏丄丐业丞() { }

	private void 丞丘七丑丘丅世万丟() { }

	private void 丟一丐丕一专一丂业() { }

	private void 丟丕丆丑与专七丌丝(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

}
