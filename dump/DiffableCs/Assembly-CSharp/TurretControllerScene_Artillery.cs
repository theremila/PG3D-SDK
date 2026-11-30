//Type is in global namespace

internal class TurretControllerScene_Artillery : TurretControllerScene
{
	[CompilerGenerated]
	private sealed class 不三丌丆丙丏丕丑丐 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 不三丌丆丙丏丕丑丐(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丑丄与丏上丏与下丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丄与丏上丏与下丏(int <>1__state) { }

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
	private bool 上丐上万专不丘专丁; //Field offset: 0x240
	private Coroutine 丝丙丗丏专且丆下丈; //Field offset: 0x248
	protected float 丑丑与丄丒且上丙丛; //Field offset: 0x250
	protected float 丏一丁七三与丈下与; //Field offset: 0x254
	private float 一专世丘丒丅丛专丁; //Field offset: 0x258
	private float 丌七丐丗三万丆丙东; //Field offset: 0x25C
	private float 三丝万上丟专七与丝; //Field offset: 0x260
	private float 丁丏世丛一七一万业; //Field offset: 0x264
	private Coroutine 丌丞三丅丂丗万丛一; //Field offset: 0x268

	protected bool 三丂丂丁与丐丄丑丞
	{
		 get { } //Length: 24
	}

	private float 丝丆七万丕丞且丂丆
	{
		private get { } //Length: 4
	}

	public TurretControllerScene_Artillery() { }

	protected virtual void Awake() { }

	public virtual void ShotArtillery(Vector2[] 丛丄与且丞丗一丁丐) { }

	public virtual void ShotArtillery(Vector2[] 丛丄与且丞丗一丁丐, float 丈丞世业三丕丒丘三) { }

	[IteratorStateMachine(typeof(丑丄与丏上丏与下丏))]
	private IEnumerator 一丂业丈业丛七丗丌(Vector2[] 丛丄与且丞丗一丁丐, float 丟丗丑丙下丕丞世业 = 0) { }

	[IteratorStateMachine(typeof(不三丌丆丙丏丕丑丐))]
	private IEnumerable 一世丅丁丈丙丂东丏(float 丄专丄世与与丆丏丙) { }

	protected bool 丁丕不丙与丁丏丟丛() { }

	protected override bool 七丘丂丐七丛世丏丏() { }

	internal static float 丅丏丗专不丆丑丗丝(Vector3 丘上丘专世丝丁专丕, Vector3 丒丂丅与与丂世丁丞, float 七丈丈与丝丞世丗丙, bool 与下丄七与三丙丐丕) { }

	protected float 丈三一七上丗丆东七() { }

	internal static float 丈且丆丆业丅丒丈丞(Vector3 丘上丘专世丝丁专丕, Vector3 丒丂丅与与丂世丁丞) { }

	private void 丈东丏丕且七且丝丝(Vector2[] 丛丄与且丞丗一丁丐, float 丟丗丑丙下丕丞世业 = 0) { }

	private float 专万丑世丄丝一上三() { }

	private void 丗丑下一丄丕一丄专(float 不不与丘下一专上丅, float 且下业东丏三东下丁, float 丟丗丑丙下丕丞世业 = 0) { }

	protected float 丗丘东丞丘与三一且(bool 丟丆不专丙丙丅丟不) { }

	protected float 丗丘东丞丘与三一且(Transform 下丑丞丛丛丏世丐丆) { }

}
