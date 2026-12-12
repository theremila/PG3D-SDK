//Type is in global namespace

internal sealed class TurretControllerScene_BoomerangRocketLauncher : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 丌丏丘不丑丗且且丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_BoomerangRocketLauncher <>4__this; //Field offset: 0x20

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
		public 丌丏丘不丑丗且且丝(int <>1__state) { }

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

	private enum 丕丌世丏丕丘丘丁世 : int
	{
		ReadyForShot = 0,
		Shooting = 1,
		Reloading = 2,
	}

	[Header("Boomerang Rocketslauncher settings")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x2A0
	[SerializeField]
	private GameObject rocketPrefab; //Field offset: 0x2A8
	[SerializeField]
	private float rocketSpeed; //Field offset: 0x2B0
	[SerializeField]
	private GameObject currentRocket; //Field offset: 0x2B8
	[SerializeField]
	internal float deltaY; //Field offset: 0x2C0
	private ShurikenMovementTurretRocket 世万与丆七丛丌世一; //Field offset: 0x2C8
	private ShurikenAttackTurretRocket 丟丘上丘丁不丐专三; //Field offset: 0x2D0
	private Vector3 世丕丆丐丌不与丕丞; //Field offset: 0x2D8
	[SerializeField]
	private 丕丌世丏丕丘丘丁世 currentState; //Field offset: 0x2E4
	private bool 世丐下丟丐丏世上东; //Field offset: 0x2E8

	public TurretControllerScene_BoomerangRocketLauncher() { }

	protected virtual void Start() { }

	public virtual void StartDeactivate(bool 上丈丈丐丗不世且世) { }

	protected virtual void Update() { }

	private float 一与下丑丈丛丗七东() { }

	[IteratorStateMachine(typeof(丌丏丘不丑丗且且丝))]
	private IEnumerator 丄丁丙业丝不上丝丘() { }

	protected virtual void 丄万丒丈丝丁业一丄() { }

	protected virtual void 三丟丟丄丅专与业丕() { }

	protected virtual void 不丘上不丄不东丘丅() { }

	internal void 与丛丒丕世上丕丁丙() { }

	private void 丐业丒丐业上丘三丛() { }

	internal void 丘丘不丑丛丕丐丂业() { }

	private void 丛丘上上丒丙丛业丅() { }

	protected virtual void 丝丁世丘世上七丙丑() { }

}
