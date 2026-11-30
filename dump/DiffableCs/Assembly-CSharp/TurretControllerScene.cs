//Type is in global namespace

internal class TurretControllerScene : FortEquipObject, 东与一丈丄丅丒丟丁, 不三东丕丕丂丆丛丌
{
	[CompilerGenerated]
	private sealed class 上丛下专丐丈丂丌丂 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 上丛下专丐丈丂丌丂(int <>1__state) { }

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
	private sealed class 丘丝世丌丈丕万丐下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丘丝世丌丈丕万丐下(int <>1__state) { }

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
	protected 丞丗丄丛七丘世世丕 typeDead; //Field offset: 0xE0
	[SerializeField]
	internal 丒世丐丟丄且丝丙丛 poisonType; //Field offset: 0xE4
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
	protected bool 丏丛丌七不丘丗丝不; //Field offset: 0x180
	[HideInInspector]
	public bool isEnemyTurret; //Field offset: 0x181
	protected float 下丒业丑丗业丙丏丞; //Field offset: 0x184
	protected float 丒丄丛世丂丑丞上一; //Field offset: 0x188
	private int 七上东不丈丌丏丏万; //Field offset: 0x18C
	private int 一丛丛不丅丙世丌丛; //Field offset: 0x190
	private int 东丂丝业丙丕丄业不; //Field offset: 0x194
	private int 世丆丘丈丙丌丆丞丟; //Field offset: 0x198
	private int 丅专东下业丁下七下; //Field offset: 0x19C
	private bool 专世一业七丞七下专; //Field offset: 0x1A0
	private BoxCollider 万丂上上且丅丈且丛; //Field offset: 0x1A8
	private bool 丁丆丐三与丈世世上; //Field offset: 0x1B0
	public float destroyTurretTime; //Field offset: 0x1B4
	protected string 丅不丗丘丗丒业丏丈; //Field offset: 0x1B8
	private bool 丆下上丈丈丑与上三; //Field offset: 0x1C0
	protected AudioSource 业丗东丂丁丂丙一丂; //Field offset: 0x1C8
	private string 丅三丗丙丘一世丗下; //Field offset: 0x1D0
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0x1D8
	protected Dictionary<东与一丈丄丅丒丟丁, Single> 万丏丗丗丆丒丏下且; //Field offset: 0x1E0
	[SerializeField]
	private Material _material; //Field offset: 0x1E8
	private Material 下丏下丙丏与丙丅丌; //Field offset: 0x1F0
	[SerializeField]
	private List<Renderer> _renderers; //Field offset: 0x1F8

	public override bool 丁下七下丁丐丁丗丛
	{
		 get { } //Length: 3
	}

	protected float 丂丈丛丘世丙丕丄一
	{
		 get { } //Length: 362
	}

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 7
	}

	public override Transform 丄下丐丆下下丗三丗
	{
		 get { } //Length: 35
	}

	public override Collider 万丅且业一丗业丆丄
	{
		 get { } //Length: 8
	}

	public override Vector3 万业丌丘一七三丝丒
	{
		 get { } //Length: 74
	}

	public override bool 丈丏业丄丕丌七丗丝
	{
		 get { } //Length: 111
	}

	public float 下丈丞上丌丝且丗丝
	{
		 get { } //Length: 26
	}

	public float 下下万丕丘丁丛丑丆
	{
		 get { } //Length: 114
	}

	protected float 与东东不丈丒丁一不
	{
		 get { } //Length: 7
	}

	public float 丏丌丕丅专丗丌七专
	{
		 get { } //Length: 40
	}

	public override Transform 丑丛万专丌丙丘世丂
	{
		 get { } //Length: 35
	}

	public override Collider 世不丛万丐不丅专丕
	{
		 get { } //Length: 8
	}

	public override Collider 丙丄丑东丝丒专丑丐
	{
		 get { } //Length: 8
	}

	public override int 业丑东东丌业丅丅丒
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private float 丛丌丘且世丝丈丄丅
	{
		private get { } //Length: 40
	}

	public override bool 东世丈丙且上丝丂丞
	{
		 get { } //Length: 3
	}

	protected float 丝七丅世业丝上丅且
	{
		 get { } //Length: 26
	}

	public TurretControllerScene() { }

	public virtual void Activate() { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

	public virtual void AttackTargetRPC(bool 专丈丐三丅丈丞东丟 = false) { }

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

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	protected override void LateUpdate() { }

	public void MeKill(string 丏不万丈丗且一丘丐, int 丛下三专不丝七丌丐) { }

	public void MeKillRPC(int 丝世上丁与丕不专丘) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	protected override void Start() { }

	public override void StartDeactivate(bool 东丁世不不万丑七专) { }

	public void SynchHealth(float 丆丄不丗业丞与世丅) { }

	protected override void Update() { }

	internal virtual void 一丑业丗丆专丁上丝(float 丌丒下一丐丙丛七丄, int 丝世上丁与丕不专丘 = 0, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈 = 0) { }

	[IteratorStateMachine(typeof(丘丝世丌丈丕万丐下))]
	protected IEnumerator 丁丅丝且丁丘丌业丑() { }

	private float 丄七丘丂七专丝不丞() { }

	internal virtual void 丈丂丗丙丆丘万下三(byte 丟丝万丏丟丑丈丗业, BaseEquipmentController 丌丏与丂不丘专不丛) { }

	protected void 丈且丅且丄丅丆丝上(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	protected float 丈丝世专世丟丏丙万() { }

	protected bool 三丕丁丕与丛丏丙万(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	private void 上丆丝丏业七三丗一() { }

	protected float 不丐丘业下一不专丒() { }

	private void 丏丝丗丌丏丟丁七丐() { }

	private void 丐东丗丈业上丂丘丈() { }

	protected override void 丑下丘业丐丑丈丑丂() { }

	protected override void 丗丑丒丛丛丙东丒世() { }

	protected float 丘丑丌丄丂丅丗东不() { }

	protected override void 业丛丏丂丏丆丕上上() { }

	[IteratorStateMachine(typeof(上丛下专丐丈丂丌丂))]
	private IEnumerable 业丛丏丏下丘专不东(float 丄专丄世与与丆丏丙) { }

	protected override void 丛不丈三丁东丏且丛() { }

	protected override void 东丞丗专丐七丞东丂() { }

	protected override void 丝一三东丈业专且丞() { }

	private void 丝丁丆三丅丘丙丛丙() { }

	private void 丝丟丄丁丆丏业东丌() { }

	protected override void 丟丗丁丒丑一丏丟不() { }

}
