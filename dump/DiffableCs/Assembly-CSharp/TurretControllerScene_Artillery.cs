//Type is in global namespace

internal class TurretControllerScene_Artillery : TurretControllerScene
{
	[CompilerGenerated]
	private sealed class 丕丒丙与丐丆七丂七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_Artillery <>4__this; //Field offset: 0x20
		public Vector2[] attackAngles; //Field offset: 0x28
		public float strenght; //Field offset: 0x30
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x38
		private int <i>5__3; //Field offset: 0x40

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
		public 丕丒丙与丐丆七丂七(int <>1__state) { }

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
	private sealed class 丝下专不东且不丅三 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene_Artillery <>4__this; //Field offset: 0x30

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
		public 丝下专不东且不丅三(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Header("Artillery settings")]
	[SerializeField]
	private bool useAnotherTrajektory; //Field offset: 0x200
	[SerializeField]
	protected float missileLaunchSpeed; //Field offset: 0x204
	[SerializeField]
	private int shootSeriesCount; //Field offset: 0x208
	[SerializeField]
	private float shootSeriesDelay; //Field offset: 0x20C
	[SerializeField]
	protected float minRadiusScanTarget; //Field offset: 0x210
	[SerializeField]
	protected Transform shotPoint; //Field offset: 0x218
	[SerializeField]
	private GameObject rocketPrefab; //Field offset: 0x220
	[SerializeField]
	private ParticleSystem gunFlash; //Field offset: 0x228
	[SerializeField]
	private float shootDispersion; //Field offset: 0x230
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x238
	private bool 丅丙上丂丌业丕丏东; //Field offset: 0x240
	private Coroutine 丕丐丌丑丟丂丐丂丑; //Field offset: 0x248
	protected float 丅丄不丙丁万丈丏不; //Field offset: 0x250
	protected float 一东一丗丞丌丄丞丂; //Field offset: 0x254
	private float 丐世丌且丈丝世丘丅; //Field offset: 0x258
	private float 丏丈丂且上上丗下丗; //Field offset: 0x25C
	private float 东丘丕丌下丑且丟世; //Field offset: 0x260
	private float 丁世丐丆丑世丈丗丘; //Field offset: 0x264
	private Coroutine 东丏丐丐七丒丗上上; //Field offset: 0x268

	private float 一丑丞丘丘丗业且丕
	{
		private get { } //Length: 4
	}

	protected bool 丐丄丄丄丌丏丛丆业
	{
		 get { } //Length: 24
	}

	public TurretControllerScene_Artillery() { }

	protected virtual void Awake() { }

	public virtual void ShotArtillery(Vector2[] 专万丈丑下上且一丈) { }

	public virtual void ShotArtillery(Vector2[] 专万丈丑下上且一丈, float 专且下业丞丟丝且丛) { }

	protected bool 丁下丄丆一丞丆丄丟() { }

	internal static float 万业丕丝丟东丑丆不(Vector3 丞丗丛东七丆丛世不, Vector3 世丕丆丐丌不与丕丞) { }

	[IteratorStateMachine(typeof(丝下专不东且不丅三))]
	private IEnumerable 上丕七丝不三丒丆一(float 丘丗丙上且三丒丏丛) { }

	private float 上丙丏丞丌丗一业一() { }

	protected override bool 丌丞万七与业丁丞七() { }

	protected float 丐上丁三七丒七丕上(bool 业丗东丘丂丘丌上且) { }

	protected float 丐上丁三七丒七丕上(Transform 上世业且丁丝且丆丘) { }

	internal static float 丑丂丕丒且丌七丈丞(Vector3 丞丗丛东七丆丛世不, Vector3 世丕丆丐丌不与丕丞, float 丄丏丄丈与七丏万丈, bool 三丘专丐一丂且丁万) { }

	[IteratorStateMachine(typeof(丕丒丙与丐丆七丂七))]
	private IEnumerator 丗东丂丂丁丌丝丟丆(Vector2[] 专万丈丑下上且一丈, float 丗专世丈丆东丗七丅 = 0) { }

	private void 丘上业丑且七上丅丐(Vector2[] 专万丈丑下上且一丈, float 丗专世丈丆东丗七丅 = 0) { }

	protected float 业丑不丐丝丌丆且世() { }

	private void 东世万业七丂万七丆(float 且不业且业丛下丟万, float 丝丆丙丐三丈丘丐丂, float 丗专世丈丆东丗七丅 = 0) { }

}
