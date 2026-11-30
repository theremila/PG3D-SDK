//Type is in global namespace

internal sealed class TurretControllerScene_BoomerangRocketLauncher : TurretControllerScene_Tower
{
	private enum 丐丞丕丘丟丘不丑世 : int
	{
		ReadyForShot = 0,
		Shooting = 1,
		Reloading = 2,
	}

	[CompilerGenerated]
	private sealed class 丝丕一丕丂丑丐丑丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丝丕一丕丂丑丐丑丛(int <>1__state) { }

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
	private ShurikenMovementTurretRocket 丑业丐世丒丙下丆三; //Field offset: 0x2C8
	private ShurikenAttackTurretRocket 业业丗世丅与且丕丑; //Field offset: 0x2D0
	private Vector3 丒丂丅与与丂世丁丞; //Field offset: 0x2D8
	[SerializeField]
	private 丐丞丕丘丟丘不丑世 currentState; //Field offset: 0x2E4
	private bool 丝与丐丏丑丛七丁上; //Field offset: 0x2E8

	public TurretControllerScene_BoomerangRocketLauncher() { }

	protected virtual void Start() { }

	public virtual void StartDeactivate(bool 东丁世不不万丑七专) { }

	protected virtual void Update() { }

	private void 一丛丑丈丕丕丈丛下() { }

	[IteratorStateMachine(typeof(丝丕一丕丂丑丐丑丛))]
	private IEnumerator 丆东业丅万丐世丈三() { }

	protected virtual void 上丈且丞丙丟且丙丕() { }

	internal void 与丄与丙下业丞丒下() { }

	protected virtual void 丑下丘业丐丑丈丑丂() { }

	internal void 丘丁丁丏且专丅丞丄() { }

	protected virtual void 业丛丏丂丏丆丕上上() { }

	private float 东不丅丐不丙上不业() { }

	private void 丝丟丒丙万世丕丞万() { }

	protected virtual void 丟丗丁丒丑一丏丟不() { }

}
