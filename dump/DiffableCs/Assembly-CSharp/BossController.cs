//Type is in global namespace

public sealed class BossController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 三不丐丌丂丟业丙与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20
		private float <elapsed>5__2; //Field offset: 0x28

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
		public 三不丐丌丂丟业丙与(int <>1__state) { }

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
	private sealed class 上丑丘三上丟上丐丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20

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
		public 上丑丘三上丟上丐丌(int <>1__state) { }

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
	private sealed class 丐丌七三万上丁丑丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20
		private int <rndDamagebleNumber>5__2; //Field offset: 0x28
		private FortEquipObject <damageable>5__3; //Field offset: 0x30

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
		public 丐丌七三万上丁丑丐(int <>1__state) { }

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

	private const float 丞丟上丐与下上七丑; //Field offset: 0x0
	public const string TurretTarget; //Field offset: 0x0
	public const string BaseTarget; //Field offset: 0x0
	[SerializeField]
	private GameObject turretDamageEffect; //Field offset: 0x50
	[SerializeField]
	private GameObject shieldDamageEffect; //Field offset: 0x58
	[SerializeField]
	private GameObject shieldDamageEffectSecondPhase; //Field offset: 0x60
	[Header("Second phase")]
	public bool isSecondPhase; //Field offset: 0x68
	public float secondPhaseBossHP; //Field offset: 0x6C
	public float secondPhaseDamageRadius; //Field offset: 0x70
	public float idleDelay; //Field offset: 0x74
	public float duration; //Field offset: 0x78
	private Dictionary<Int32, Transform> 一丟丞丏三丆业七下; //Field offset: 0x80
	[SerializeField]
	private CampaignPartBase baseTransform; //Field offset: 0x88
	[SerializeField]
	private ShootingBot shootingBot; //Field offset: 0x90
	[SerializeField]
	private BotAiController bossAIController; //Field offset: 0x98
	[SerializeField]
	private Transform bossStartPosition; //Field offset: 0xA0
	[SerializeField]
	private Transform bossFinalPosition; //Field offset: 0xA8
	[SerializeField]
	private bool lockVerticalRotation; //Field offset: 0xB0
	private bool 丟丛丂万三丝与专上; //Field offset: 0xB1
	private Transform 丘专丕上七丘丄一一; //Field offset: 0xB8
	private bool 丈与与下丈丞丌丆丏; //Field offset: 0xC0
	private bool 丑丟不与与万与东与; //Field offset: 0xC1
	[CompilerGenerated]
	private Action<String> 丕业丘丂三丄上世丅; //Field offset: 0xC8
	[CompilerGenerated]
	private Action 三丝下一三丗丄丝丝; //Field offset: 0xD0

	public event Action 三丝下一三丗丄丝丝
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action<String> 丕业丘丂三丄上世丅
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public float 丏业丒丌丆上丈丌丁
	{
		 get { } //Length: 46
	}

	public Transform 丗丞丞丅不下丁丛丑
	{
		 get { } //Length: 32
	}

	public Transform 东专丛丑丆丅丒丘丒
	{
		 get { } //Length: 8
	}

	public BossController() { }

	[CompilerGenerated]
	public void add_SetTurretMaxHealth(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_ShowBossTargetInUI(Action<String> 丞丟丟上七丗不下丐) { }

	public void AddDamageable(int 丌不丄专丐丂丘与专, Transform 一丙丈丅丑一世丛丑) { }

	public Transform get_BossFinalPosition() { }

	public float get_BossHealth() { }

	public Transform get_BossTransform() { }

	[CompilerGenerated]
	public void remove_SetTurretMaxHealth(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_ShowBossTargetInUI(Action<String> 丞丟丟上七丗不下丐) { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丐丌七三万上丁丑丐))]
	private IEnumerator 万丈丝不丅丐与东丛() { }

	[CompilerGenerated]
	private int 与丂万上丒丝下七丑() { }

	private void 丗丞丆丐丈丁丅丏不() { }

	[IteratorStateMachine(typeof(上丑丘三上丟上丐丌))]
	private IEnumerator 丙丂三丈上丒丌业业() { }

	[IteratorStateMachine(typeof(三不丐丌丂丟业丙与))]
	private IEnumerator 东丏与上丗三丁东丗() { }

}
