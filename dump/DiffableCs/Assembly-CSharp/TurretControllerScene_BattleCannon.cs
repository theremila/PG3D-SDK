//Type is in global namespace

internal sealed class TurretControllerScene_BattleCannon : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 丏丗丙下丕丙上丐上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Vector3 endShootPosition; //Field offset: 0x20
		public Vector3 startShootPosition; //Field offset: 0x2C
		public Transform gunBarrel; //Field offset: 0x38
		public float shootTime; //Field offset: 0x40
		public float pauseBeforeReturn; //Field offset: 0x44
		public float returnTime; //Field offset: 0x48
		private Vector3 <offset>5__2; //Field offset: 0x4C
		private float <currentTime>5__3; //Field offset: 0x58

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
		public 丏丗丙下丕丙上丐上(int <>1__state) { }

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

	[Header("Battle Cannon settings")]
	public ParticleSystem gunFlash; //Field offset: 0x2A0
	public AudioClip shotClip; //Field offset: 0x2A8
	public Transform shotPoint1; //Field offset: 0x2B0
	public Transform shotPoint2; //Field offset: 0x2B8
	public float dissipation; //Field offset: 0x2C0
	[Header("Front Gun Barrel settings")]
	public Transform frontGunBarrel; //Field offset: 0x2C8
	public Vector3 startFrontGunBarrelPosition; //Field offset: 0x2D0
	public Vector3 endFrontGunBarrelPosition; //Field offset: 0x2DC
	public float shootFrontGunBarrelAnimationTime; //Field offset: 0x2E8
	public float returnFrontGunBarrelAnimationTime; //Field offset: 0x2EC
	public float frontGunBarrelPauseBeforeReturn; //Field offset: 0x2F0
	[Header("Back Gun Barrel settings")]
	public Transform backGunBarrel; //Field offset: 0x2F8
	public Vector3 startBackGunBarrelPosition; //Field offset: 0x300
	public Vector3 endBackGunBarrelPosition; //Field offset: 0x30C
	public float shootBackGunBarrelAnimationTime; //Field offset: 0x318
	public float returnBackGunBarrelAnimationTime; //Field offset: 0x31C
	public float backGunBarrelPauseBeforeReturn; //Field offset: 0x320
	[Header("Shell cannon settings")]
	public GameObject shellPrefab; //Field offset: 0x328
	[SerializeField]
	private float shellSpeed; //Field offset: 0x330

	public TurretControllerScene_BattleCannon() { }

	[IteratorStateMachine(typeof(丏丗丙下丕丙上丐上))]
	private IEnumerator 万东丌丘三丂三丂上(Transform 丐丈专丒丕丟世丑丞, Vector3 世丁东丌丂不丕上丅, Vector3 丙丐丙丙世丗丂丘丟, float 丞且丆丅专业丂丌丘, float 不世丝下丂丁东丘万, float 一专丂丄不丄东业下) { }

	protected virtual void 丟丗丁丒丑一丏丟不() { }

}
