//Type is in global namespace

internal class HelicopterController : TransportControllerBase, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 一三丗且七万三丏下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一三丗且七万三丏下(int <>1__state) { }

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
	private sealed class 丌丌万丞丈不丂丟丂 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌丌万丞丈不丂丟丂(int <>1__state) { }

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
	private sealed class 与世丝丂丙丈丗丞不 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与世丝丂丙丈丗丞不(int <>1__state) { }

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
	private sealed class 且不七一万丞丙上丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且不七一万丞丙上丈(int <>1__state) { }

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

	private const float 业丁专丝世世三丏丅; //Field offset: 0x0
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
	private int 丕丐丙丈东丒不丈专; //Field offset: 0x188
	public bool isAccelerates; //Field offset: 0x18C
	private float 不丄世丘丝丅与丅七; //Field offset: 0x190
	private float 七万上丑东丏世且丗; //Field offset: 0x194
	private float 丛丌一丞丐丐丘丒丛; //Field offset: 0x198
	private Player_move_c[] 丕丅丈丙丟不世丗丆; //Field offset: 0x1A0
	private Vector3 万不丁与丛不下丘丏; //Field offset: 0x1A8
	[CompilerGenerated]
	private FreeplayVehicleSpawnPoint <丂一丒下七下三丕东>k__BackingField; //Field offset: 0x1B8
	private bool 专丏丁丘丁丆丘丑丝; //Field offset: 0x1C0
	private float 一丏上世丁丝专与丅; //Field offset: 0x1C4
	private float 上业丐丁不丙丁丒七; //Field offset: 0x1C8
	private float 与业一丂丞丒丛丌业; //Field offset: 0x1CC
	private bool 丈不东丅丌下三丒丐; //Field offset: 0x1D0
	private 与丐东丏上与丟与丞 下丗丌丛丂丟丈丂一; //Field offset: 0x1D8
	private 与丐东丏上与丟与丞 业世万丛与一丙丆东; //Field offset: 0x1E0
	private 与丐东丏上与丟与丞 丆东丈不丈丂一丂丛; //Field offset: 0x1E8
	private 与丐东丏上与丟与丞 下丙丟三丄不世下丞; //Field offset: 0x1F0
	private 与丐东丏上与丟与丞 下上丑丒丅七丐世丒; //Field offset: 0x1F8
	private 与丐东丏上与丟与丞 丆丞丈丈专丄丙七丘; //Field offset: 0x200
	private 与丐东丏上与丟与丞 丞业且一丞不丞东上; //Field offset: 0x208
	private bool 丆万丟上丞丙丈丁一; //Field offset: 0x210
	private float 丑丁丗丅丞业与丛丂; //Field offset: 0x214
	[CompilerGenerated]
	private readonly float <丟丌丂丏丙万与丆丐>k__BackingField; //Field offset: 0x218
	private Coroutine 丅丝丐专丂与丐丘丈; //Field offset: 0x220
	private bool 七且丏丅丆丗丝三丞; //Field offset: 0x228

	internal FreeplayVehicleSpawnPoint 一下丐丄丈丅上丆丏
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal virtual Player_move_c[] 丆且丑且丄不上丙丈
	{
		internal get { } //Length: 8
	}

	internal virtual Transform 丆丙不上丟七丆上下
	{
		internal get { } //Length: 30
	}

	internal virtual 丂万丙丟丒丕丒丒丁 万专世丒丕世下七丙
	{
		internal get { } //Length: 6
	}

	internal virtual 万丙丑丞不丞与丗丝 万丙丑丞不丞与丗丝
	{
		internal get { } //Length: 6
	}

	internal virtual string 下丗丙专世七丂且丗
	{
		internal get { } //Length: 44
	}

	internal virtual 下丞丂丒丂业上丒万 下丞丂丒丂业上丒万
	{
		internal get { } //Length: 6
	}

	internal virtual GameObject[] 丌丐丏丁丘丏丞丌业
	{
		internal get { } //Length: 8
	}

	internal virtual TransportViewBase 专丟下丒业丁丙世丈
	{
		internal get { } //Length: 8
	}

	internal virtual TransportEngineBase 丗上七丄下不丐丁丕
	{
		internal get { } //Length: 8
	}

	internal virtual 丂万丙丟丒丕丒丒丁 世丕丗一丂丆丅与丑
	{
		internal get { } //Length: 6
	}

	internal virtual string 丞丆丄不丛不丌且下
	{
		internal get { } //Length: 44
	}

	internal virtual float 丟丄丘上丏丆丏丟丙
	{
		[CompilerGenerated]
		internal get { } //Length: 9
	}

	public HelicopterController() { }

	protected virtual void Awake() { }

	protected void LateUpdate() { }

	protected virtual void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	protected virtual void Update() { }

	internal virtual string 丁七丐丂丐丌东丛丕() { }

	[IteratorStateMachine(typeof(与世丝丂丙丈丗丞不))]
	protected virtual IEnumerator 丁丆丐丒丘世丞丅东(float 丅丅上东丄不专万丝) { }

	[CompilerGenerated]
	private float 丁丏丅丕丌下东丏丂() { }

	private void 丂丘丈丂丘专丅丗丏() { }

	internal virtual 丂万丙丟丒丕丒丒丁 七上下丂丂东东上丆() { }

	[CompilerGenerated]
	private float 丄丐上丛不丆下丅丂() { }

	[CompilerGenerated]
	internal FreeplayVehicleSpawnPoint 丄东丈七丒下丘丂专() { }

	[CompilerGenerated]
	private float 丆丄丗丕丒丙三丟丅() { }

	internal virtual 万丙丑丞不丞与丗丝 丆万丂丌下丟丏且丗() { }

	[IteratorStateMachine(typeof(丌丌万丞丈不丂丟丂))]
	private IEnumerator 丆丑丙丏丂丁专不丅() { }

	private void 丈世丙丂丂丈丆不东() { }

	internal virtual TransportViewBase 丈丛东丞丅万丁丞丅() { }

	[IteratorStateMachine(typeof(一三丗且七万三丏下))]
	protected virtual IEnumerator 上丐丏万丝丌东丄丗(string 丁丗业丑丗万东丁丙) { }

	protected virtual void 下不丟东不七丂丗丁(int 丌丞万与丕东万丁丂) { }

	[CompilerGenerated]
	internal void 丌一丕丟丅丌丑丂业(FreeplayVehicleSpawnPoint 丞丟丙丅下万丒丙七) { }

	internal virtual 丂万丙丟丒丕丒丒丁 不丘丆丛丝丏丑丕丕() { }

	internal virtual TransportEngineBase 不丟丅丅与丞上丐丐() { }

	[CompilerGenerated]
	private float 与丆丆业不丄丕万丐() { }

	private int 丐且丌万丏丞丞丕丞(float 丌丏丛丐丆与丄丄与) { }

	[CompilerGenerated]
	private float 丒一业下丐世丞丛丙() { }

	internal virtual void 专东七丂丞丂七丄丆(bool 丅三丅丈业专世下且) { }

	internal virtual GameObject[] 丗丕丅业丛丟丛丈丏() { }

	internal virtual bool 且丈丌上丗丁下丌丄() { }

	private void 且不丄下丆丆丘丟丝() { }

	private void 丕丗丘三丟丌不东丄() { }

	private Vector3 世下丒丗一丐丗上丂() { }

	internal void 世丗上且丈丗丁丙丅() { }

	internal virtual void 丘丛丟丈不专不丌丆(丞丌丄丝不业丙下万 丆丁世一一三与上丄) { }

	internal virtual string 业业丛丒不业三丘丒() { }

	internal virtual Player_move_c[] 业丛不下丟丛一丒丑() { }

	private void 丛丄丑丆丑专专与一() { }

	private void 丛丛丆丝东丝专不丟() { }

	internal virtual 下丞丂丒丂业上丒万 东七丒与七丑丁一业() { }

	protected virtual void 丝七丛丄丝不丅丏七() { }

	[IteratorStateMachine(typeof(且不七一万丞丙上丈))]
	private IEnumerator 丝不上丗丄东丟一不() { }

	private void 丝丑上丝业下七丗且(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

	internal virtual Transform 丞丅三丐丗与与丌丄() { }

	[CompilerGenerated]
	private float 丞丏丌三丙与万丝业() { }

	private Vector3 丟一上丞丟丑七丗丐() { }

	[CompilerGenerated]
	internal virtual float 丟七丌丛不三丗丗且() { }

}
