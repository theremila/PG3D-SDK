//Type is in global namespace

internal class TurretControllerScene : FortEquipObject, 世一世丝三丅丗东丏, 七业丅业丅丞丘丂丈
{
	[CompilerGenerated]
	private sealed class 丗一七业下丞且且上 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene <>4__this; //Field offset: 0x30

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
		public 丗一七业下丞且且上(int <>1__state) { }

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
	private sealed class 丛三丑丙丞上丒三丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene <>4__this; //Field offset: 0x20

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
		public 丛三丑丙丞上丒三丌(int <>1__state) { }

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

	[SerializeField]
	protected float ignoreTargetRadius; //Field offset: 0xD8
	[Header("Additional damage settings")]
	[SerializeField]
	protected bool isMainGun; //Field offset: 0xDC
	[SerializeField]
	protected 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0xE0
	[SerializeField]
	internal 丁不丕三丈下上丏丒 poisonType; //Field offset: 0xE4
	[SerializeField]
	protected float poisonDamageMultipier; //Field offset: 0xE8
	[SerializeField]
	protected int poisonHitsCount; //Field offset: 0xEC
	[SerializeField]
	protected float poisonHitsDelay; //Field offset: 0xF0
	[Header("Slow Settings")]
	[SerializeField]
	private bool _slowTarget; //Field offset: 0xF4
	[SerializeField]
	private float _percentSlow; //Field offset: 0xF8
	[Header("Main sound settings")]
	public AudioClip turretActivSound; //Field offset: 0x100
	public AudioClip turretDeadSound; //Field offset: 0x108
	public AudioClip turretDeactivationSound; //Field offset: 0x110
	public AudioClip hitSound; //Field offset: 0x118
	[Header("Animation Settings")]
	public bool useIdleAnimation; //Field offset: 0x120
	[Header("Other")]
	public bool isCampaignTurret; //Field offset: 0x121
	public Renderer turretRenderer; //Field offset: 0x128
	public GameObject explosionAnimObj; //Field offset: 0x130
	public GameObject isEnemySprite; //Field offset: 0x138
	public Transform healthBar; //Field offset: 0x140
	public TextMesh nickLabel; //Field offset: 0x148
	public Material inactiveMaterial; //Field offset: 0x150
	public Animation animation; //Field offset: 0x158
	public bool setMaterialsForEnemy; //Field offset: 0x160
	public Material[] enemyMaterials; //Field offset: 0x168
	public GameObject workingSound; //Field offset: 0x170
	public GameObject workingParticle; //Field offset: 0x178
	protected bool 丄且专且且丒东丈丈; //Field offset: 0x180
	[HideInInspector]
	public bool isEnemyTurret; //Field offset: 0x181
	protected float 丝三下专上丌丟不世; //Field offset: 0x184
	protected float 丅丌上丗丅丘业上且; //Field offset: 0x188
	private int 丟业上东七业万丐下; //Field offset: 0x18C
	private int 丁丂丆丄丟专丈丄丈; //Field offset: 0x190
	private int 丘丂专丟丅丝丛丙专; //Field offset: 0x194
	private int 丒东丂丈且丆丏且七; //Field offset: 0x198
	private int 且丘丑丗丘东万丘且; //Field offset: 0x19C
	private bool 丞丝东丏丙东丗丐丂; //Field offset: 0x1A0
	private BoxCollider 丐三一上东丘丞与丈; //Field offset: 0x1A8
	private bool 东丏丙丙业三七上丗; //Field offset: 0x1B0
	public float destroyTurretTime; //Field offset: 0x1B4
	protected string 丗丌丒丛丝丏上丘丕; //Field offset: 0x1B8
	private bool 三一万与丞丗东世丐; //Field offset: 0x1C0
	protected AudioSource 三上丑丐丝丝丝丁丘; //Field offset: 0x1C8
	private string 丄世丌丅下丗丒丌下; //Field offset: 0x1D0
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x1D8
	protected Dictionary<世一世丝三丅丗东丏, Single> 丆三丞丁丞世丐丘丗; //Field offset: 0x1E0
	[SerializeField]
	private Material _material; //Field offset: 0x1E8
	private Material 东三世丛丘一丂丗丆; //Field offset: 0x1F0
	[SerializeField]
	private List<Renderer> _renderers; //Field offset: 0x1F8

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 35
	}

	protected float 丂丕与世丄丟七丄丂
	{
		 get { } //Length: 362
	}

	public float 丂丛丐丑七丂丂专丒
	{
		 get { } //Length: 26
	}

	public override bool 七专业丈丗丏丈三丘
	{
		 get { } //Length: 3
	}

	public override Vector3 丄三丏与与丛丏丁丑
	{
		 get { } //Length: 74
	}

	public override Transform 丆丕丞万丁丗东且丝
	{
		 get { } //Length: 35
	}

	public override bool 丆业丁一丌下且丒专
	{
		 get { } //Length: 111
	}

	private float 丌万三不丕丘丗丄丅
	{
		private get { } //Length: 40
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float 丗东丅丗丄世丙丅丌
	{
		 get { } //Length: 40
	}

	public override Collider 丕丛丟丑丞七丙东丟
	{
		 get { } //Length: 8
	}

	public override Collider 丙丗丆丐丂专丐丟且
	{
		 get { } //Length: 8
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	protected float 丛丝东东不与下丐世
	{
		 get { } //Length: 7
	}

	protected float 东七丏三东且东万世
	{
		 get { } //Length: 26
	}

	public float 丝上东专丐丌丕丅且
	{
		 get { } //Length: 114
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 7
	}

	public override Collider 丟专专丂三万丛与丏
	{
		 get { } //Length: 8
	}

	public TurretControllerScene() { }

	public virtual void Activate() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	public virtual void AttackTargetRPC(bool 七专万丒专世丏一不 = false) { }

	protected override void Awake() { }

	public virtual void Deactivate() { }

	public void DeactivateDelayed() { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public float get_IgnoreRadius() { }

	public override bool get_IsAiming() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public float get_SplashRadius() { }

	public override Transform get_targetTransform() { }

	public float get_TimeEffect() { }

	public override Transform get_transform() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	protected override void LateUpdate() { }

	public void MeKill(string 业一上丗万丈丐丛丝, int 且丑丆一与丆丗且七) { }

	public void MeKillRPC(int 且丝下丈丕丁丌丆丙) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	protected override void Start() { }

	public override void StartDeactivate(bool 上丈丈丐丗不世且世) { }

	public void SynchHealth(float 丂丄丌丄丌丁业丟丒) { }

	protected override void Update() { }

	protected bool 丁丌丝丘丈丑丑一且(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

	[IteratorStateMachine(typeof(丗一七业下丞且且上))]
	private IEnumerable 丂丄丐丈丒丐丙东一(float 丘丗丙上且三丒丏丛) { }

	protected float 丆一业丈三丝业三丟() { }

	private float 万业万丙世丛丐丄丘() { }

	protected override void 三丟丟丄丅专与业丕() { }

	internal virtual void 上上与丛专丏丒丆业(byte 三丄丛丛丌丂三丂丏, BaseEquipmentController 丘丘丂世丄万丛丏世) { }

	protected override void 上丟丂丏丕七七丏七() { }

	protected float 下专世丈丝且丑丟万() { }

	internal virtual void 丌与丒丑丌丐不丟丁(float 丒三丏下丕丆七丙万, int 且丝下丈丕丁丌丆丙 = 0, 丆七丂不万万丆与下 丁下丗丏丛丄万不下 = 0) { }

	protected override void 不丘上不丄不东丘丅() { }

	private void 不丝东七不丝丒丛丗() { }

	protected float 与丂丈丏东丏丌丒万() { }

	protected override void 与丗丕三与丏丞七丒() { }

	private void 且丕丐丕丄上丙丟丈() { }

	private void 世丁丈三一丒丄丂业() { }

	protected void 丙业丏丆东丘丟业丗(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

	[IteratorStateMachine(typeof(丛三丑丙丞上丒三丌))]
	protected IEnumerator 业丅与业且丘专丁丁() { }

	protected override void 丛丂丆专业丐下且专() { }

	private void 东东上上丑不丐不丄() { }

	protected override void 丝丁世丘世上七丙丑() { }

	private void 丝丙下丛不世丁丁丗() { }

	protected override void 丟丏丐与丁七七丗东() { }

}
