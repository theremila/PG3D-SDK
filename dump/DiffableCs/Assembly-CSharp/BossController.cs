//Type is in global namespace

public sealed class BossController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 万万丂七丌丏七丛七 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万万丂七丌丏七丛七(int <>1__state) { }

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
	private sealed class 丈丅与丙丛丆丑丄三 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丈丅与丙丛丆丑丄三(int <>1__state) { }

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
	private sealed class 丛三丘丙一丂且丅丐 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛三丘丙一丂且丅丐(int <>1__state) { }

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

	private const float 丛丛丁三业丂丄世丗; //Field offset: 0x0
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
	private Dictionary<Int32, Transform> 丝一丝丄万与丟三丒; //Field offset: 0x80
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
	private bool 丄业丌丗丅丝不丕丐; //Field offset: 0xB1
	private Transform 丈丏丄丂丐丙丏不业; //Field offset: 0xB8
	private bool 不丈不丂不丙丐东丁; //Field offset: 0xC0
	private bool 专业与丝且丆世一丑; //Field offset: 0xC1
	[CompilerGenerated]
	private Action<String> 丛丄业丗丘丗丑丌丆; //Field offset: 0xC8
	[CompilerGenerated]
	private Action 丒东东丄丅丄东一且; //Field offset: 0xD0

	public event Action 丒东东丄丅丄东一且
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action<String> 丛丄业丗丘丗丑丌丆
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public float 不丕丙丆七东丑业三
	{
		 get { } //Length: 46
	}

	public Transform 业丅丂丒丈丘丅丛丘
	{
		 get { } //Length: 32
	}

	public Transform 丛丗丂三东一与七不
	{
		 get { } //Length: 8
	}

	public BossController() { }

	[CompilerGenerated]
	public void add_SetTurretMaxHealth(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_ShowBossTargetInUI(Action<String> 丞丟丙丅下万丒丙七) { }

	public void AddDamageable(int 万丛专丏世东丂三东, Transform 丈丟丝丙上丒丙丅丏) { }

	public Transform get_BossFinalPosition() { }

	public float get_BossHealth() { }

	public Transform get_BossTransform() { }

	[CompilerGenerated]
	public void remove_SetTurretMaxHealth(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_ShowBossTargetInUI(Action<String> 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丛三丘丙一丂且丅丐))]
	private IEnumerator 七丏丟东丆丂三下丟() { }

	[IteratorStateMachine(typeof(丈丅与丙丛丆丑丄三))]
	private IEnumerator 丆丄丗丗丝丅三丝丙() { }

	[IteratorStateMachine(typeof(万万丂七丌丏七丛七))]
	private IEnumerator 与三东丁世丞东丘丌() { }

	[CompilerGenerated]
	private int 丐且丅丛世丛丄一东() { }

	private void 丑不一下世丆丐丂业() { }

}
