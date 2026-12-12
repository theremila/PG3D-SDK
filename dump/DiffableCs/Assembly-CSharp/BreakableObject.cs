//Type is in global namespace

internal class BreakableObject : PGBehaviour, 世一世丝三丅丗东丏, 七业丅业丅丞丘丂丈
{
	[CompilerGenerated]
	private sealed class 下丒专丛丟丄丏上丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int times; //Field offset: 0x20
		public BreakableObject <>4__this; //Field offset: 0x28
		private int <t>5__2; //Field offset: 0x30
		private WaitForSeconds <waitForSeconds>5__3; //Field offset: 0x38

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
		public 下丒专丛丟丄丏上丁(int <>1__state) { }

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

	private const string 下丝丘下下丑丒一丑; //Field offset: 0x0
	public GameObject breakObject; //Field offset: 0x50
	public GameObject breakEffect; //Field offset: 0x58
	public float healthInit; //Field offset: 0x60
	public float breakEffectTime; //Field offset: 0x64
	[SerializeField]
	private bool isRespawnable; //Field offset: 0x68
	public float respawnTime; //Field offset: 0x6C
	private float 与业三丅丌世世东下; //Field offset: 0x70
	[SerializeField]
	private bool damageExplosion; //Field offset: 0x74
	[SerializeField]
	[Tooltip("При включенном damageExplosion позволяет отключить аим по объекту")]
	private bool disableAimHelp; //Field offset: 0x75
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	public float health; //Field offset: 0x78
	[HideInInspector]
	public short myIndex; //Field offset: 0x7C
	[HideInInspector]
	public bool isKilled; //Field offset: 0x7E
	[Header("For instantly destroyed state")]
	[SerializeField]
	private bool needKeepDestroyedState; //Field offset: 0x7F
	[SerializeField]
	private AnimationClip destroyedAnimationClip; //Field offset: 0x80
	[Header("For show damage for object")]
	[SerializeField]
	[Tooltip("Использовать ли шейдер разрушаемости для показа повреждений")]
	private bool needShowDestructionPercent; //Field offset: 0x88
	[SerializeField]
	[Tooltip("Используется для определения степени повреждений от процента ХП объекта")]
	private AnimationCurve destructionCurve; //Field offset: 0x90
	[SerializeField]
	[Tooltip("Должен ли мерцать объект при получении урона")]
	private bool needShowBlinkingWhenDamage; //Field offset: 0x98
	[SerializeField]
	[Tooltip("Как часто может мерцать объект (раз в сколько секунд)")]
	private float intervalFramesForBlinking; //Field offset: 0x9C
	[Header("For damage explosion")]
	public GameObject explosionEffect; //Field offset: 0xA0
	public GameObject fireEffect; //Field offset: 0xA8
	[Range(1, 100)]
	public float percentHealthForFireEffect; //Field offset: 0xB0
	public float timeToDestroyByFire; //Field offset: 0xB4
	public float damagePercent; //Field offset: 0xB8
	[Header("Common Settings")]
	public GameObject explosionObject; //Field offset: 0xC0
	protected bool 三丕不丄上丟丌三丕; //Field offset: 0xC8
	public bool isPoisoning; //Field offset: 0xC9
	public bool isSlowdown; //Field offset: 0xCA
	protected PhotonView 世丄与丛丌丑且世业; //Field offset: 0xD0
	public int poisonCount; //Field offset: 0xD8
	public bool isIgnoreIgnoreDamage; //Field offset: 0xDC
	public float poisonDamageMultiplier; //Field offset: 0xE0
	public float poisonTime; //Field offset: 0xE4
	[SerializeField]
	internal 丁不丕三丈下上丏丒 poisonType; //Field offset: 0xE8
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0xEC
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0xF0
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0xF4
	public float slowdownTime; //Field offset: 0xF8
	private float 下丌一丕三丐业丈丂; //Field offset: 0xFC
	private bool 七丟丂丁丑丈丞丐丒; //Field offset: 0x100
	private float 七七三丛一丈丏丝世; //Field offset: 0x104
	private List<Material> 丞丟丙丙下丂丏丕东; //Field offset: 0x108
	[CompilerGenerated]
	private readonly string <丛丁丅丟丁丝丝丒下>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly string <丂万东业丕业丕丟业>k__BackingField; //Field offset: 0x118
	private IEnumerator 丝丁丞丙世三丄不丈; //Field offset: 0x120
	private float 丗丐丒丄丑专不一丞; //Field offset: 0x128
	private bool 丕业丁不上丁东丞三; //Field offset: 0x12C
	private float 丛丛丈业丘万丁东丂; //Field offset: 0x130
	private bool 丒且七丈丘丁东七丞; //Field offset: 0x134
	private Collider 丙丅丝一一丈丝上下; //Field offset: 0x138
	private 世一世丝三丅丗东丏 丁丘丞丞三东业丘与; //Field offset: 0x140
	[SerializeField]
	public string lastDamagerName; //Field offset: 0x148
	[SerializeField]
	public int lastDamagerId; //Field offset: 0x150
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x154

	protected override string 一丝三一丙丞丌与丌
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 35
	}

	public override bool 七专业丈丗丏丈三丘
	{
		 get { } //Length: 17
	}

	public override Vector3 丄三丏与与丛丏丁丑
	{
		 get { } //Length: 74
	}

	public override Transform 丆丕丞万丁丗东且丝
	{
		 get { } //Length: 7
	}

	public override bool 丆业丁一丌下且丒专
	{
		 get { } //Length: 5
	}

	public bool 上丂丏丘丈丁丞丄丟
	{
		 get { } //Length: 13
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	protected override string 丗专丅且丒丅世丏与
	{
		[CompilerGenerated]
		 get { } //Length: 8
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

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 6
	}

	public override Collider 丟专专丂三万丛与丏
	{
		 get { } //Length: 8
	}

	public BreakableObject() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	private void Awake() { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public override bool get_IsAiming() { }

	public bool get_isDamaged() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_targetTransform() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 七丆丞专东丙丁丁东) { }

	public byte GetSyncHealth() { }

	public byte GetSyncTimeLeftToRespawn() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void PrepareObject(short 东三丑丗丟丟丑丘与, bool 丅东与丄上丙丆丗丟) { }

	public void ResetState() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	public void SetSyncHealth(byte 下且丂三世不丐丛丟) { }

	public void SetSyncTimeLeftToRespawn(byte 七丝丌丈世下丝三丈) { }

	private void Start() { }

	private void Update() { }

	private void 丁丏丑丑且与丅丆不(世一世丝三丅丗东丏 丁三丒丆不业丒丁业) { }

	private List<Material> 丄世丕丐不丒世丞东(Transform 丝丟丟下七丟三且丞) { }

	private void 丅丁上万丅丁丙万丅() { }

	private void 丅丗不且丈丝不丌丁(世一世丝三丅丗东丏 丁三丒丆不业丒丁业) { }

	private void 丆业三且丕东世丆专(bool 三丂丆丐丌丛东丆与) { }

	private void 丆丛七丙丂丘专丏世(bool 丐丆丗下丙世东业丅 = false) { }

	private void 万七丞丌丛世下丏下(bool 三丂丆丐丌丛东丆与) { }

	[IteratorStateMachine(typeof(下丒专丛丟丄丏上丁))]
	private IEnumerator 上丟丙一一且丙丞上(int 丂下专丏丝丕东丏丁) { }

	private void 下且丟丕丏丆万专丞() { }

	internal void 丌丄世丏下且丙丞丟() { }

	private void 丑丗丝世丂丄丏丛丈() { }

	private void 专一业且丝丈丟丛不() { }

	[CompilerGenerated]
	internal static List<Renderer> 专且丈丄三丌丟丅七(Transform 丘丗丙丞世且丕丁且) { }

	internal void 且一丆丙丐丒丏与丆(bool 三丂丆丐丌丛东丆与) { }

	[CompilerGenerated]
	protected override string 且上上丅丂专丏丝丐() { }

	private void 丕丝万丙丈丘丞丏丈(float 七丆丞专东丙丁丁东, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂 = null) { }

	private void 丘万业丝丐丝丄丆丝(bool 丐丆丗下丙世东业丅) { }

	private void 丙丌丟丒东下丛丑业(世一世丝三丅丗东丏 丘不三丙世丐丄丐丗) { }

	[CompilerGenerated]
	protected override string 丙东丙七东丈丟且丂() { }

	private void 丛丗且丒业丄丒七丕() { }

	private void 东专丙丅丙丒东丌万(int 丘丂丒丙上万丌丈丒) { }

	protected bool 东且专业丟下丈丕丆(Transform 丆丕丞万丁丗东且丝) { }

	private void 丞三万丁丈丄丛丕丄(Transform 上世业且丁丝且丆丘, float 丗专业且下丈丕丈丄, float 丒丟七专丐丘丕丗东, float 丝丟丈七丄丞与丅丒, 世一世丝三丅丗东丏 丁三丒丆不业丒丁业 = null) { }

}
