//Type is in global namespace

internal class BreakableObject : PGBehaviour, 东与一丈丄丅丒丟丁, 不三东丕丕丂丆丛丌
{
	[CompilerGenerated]
	private sealed class 世七专丝丈与且丘三 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世七专丝丈与且丘三(int <>1__state) { }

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

	private const string 一丌三丏丏与下丗不; //Field offset: 0x0
	public GameObject breakObject; //Field offset: 0x50
	public GameObject breakEffect; //Field offset: 0x58
	public float healthInit; //Field offset: 0x60
	public float breakEffectTime; //Field offset: 0x64
	[SerializeField]
	private bool isRespawnable; //Field offset: 0x68
	public float respawnTime; //Field offset: 0x6C
	private float 上专七丙与丁丁丂业; //Field offset: 0x70
	[SerializeField]
	private bool damageExplosion; //Field offset: 0x74
	[SerializeField]
	[Tooltip("При включенном damageExplosion позволяет отключить аим по объекту")]
	private bool disableAimHelp; //Field offset: 0x75
	[SerializeField]
	[七世与丄专丌丁七东]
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
	protected bool 丛与丏且三七丁且丑; //Field offset: 0xC8
	public bool isPoisoning; //Field offset: 0xC9
	public bool isSlowdown; //Field offset: 0xCA
	protected PhotonView 丞万下且丄与上且丙; //Field offset: 0xD0
	public int poisonCount; //Field offset: 0xD8
	public bool isIgnoreIgnoreDamage; //Field offset: 0xDC
	public float poisonDamageMultiplier; //Field offset: 0xE0
	public float poisonTime; //Field offset: 0xE4
	[SerializeField]
	internal 丒世丐丟丄且丝丙丛 poisonType; //Field offset: 0xE8
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0xEC
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0xF0
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0xF4
	public float slowdownTime; //Field offset: 0xF8
	private float 七丞丞丞业东七丞丂; //Field offset: 0xFC
	private bool 丐丞上丝丄丈丂丑与; //Field offset: 0x100
	private float 三丅丈万不丒丄七东; //Field offset: 0x104
	private List<Material> 且世丞世丐下丄丐七; //Field offset: 0x108
	[CompilerGenerated]
	private readonly string <丏上一丁丕与丝下专>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly string <万丒丝七一丁专丅上>k__BackingField; //Field offset: 0x118
	private IEnumerator 丝上三丆丒丑丙丅丟; //Field offset: 0x120
	private float 专丘丂丝东丄七业丞; //Field offset: 0x128
	private bool 七一万丙丗丆丘丟丑; //Field offset: 0x12C
	private float 专下丛东丙丆丕与世; //Field offset: 0x130
	private bool 丞丅与丙三丐丅丗丗; //Field offset: 0x134
	private Collider 丕丈丞丝丝丞丆丌且; //Field offset: 0x138
	private 东与一丈丄丅丒丟丁 东丏丂丕三丛丒一丛; //Field offset: 0x140
	[SerializeField]
	public string lastDamagerName; //Field offset: 0x148
	[SerializeField]
	public int lastDamagerId; //Field offset: 0x150
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0x154

	public override bool 丁下七下丁丐丁丗丛
	{
		 get { } //Length: 17
	}

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 6
	}

	public override Transform 丄下丐丆下下丗三丗
	{
		 get { } //Length: 7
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
		 get { } //Length: 5
	}

	public override Transform 丑丛万专丌丙丘世丂
	{
		 get { } //Length: 35
	}

	protected override string 丒上一一东丞丑丕丁
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool 丒丛与业丅丆业丙丙
	{
		 get { } //Length: 13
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

	public override bool 东世丈丙且上丝丂丞
	{
		 get { } //Length: 3
	}

	protected override string 丝丛业丕丞丛丕世丙
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BreakableObject() { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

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

	public void GetDamageRPC(float 丒东东丙丈且不专丐) { }

	public byte GetSyncHealth() { }

	public byte GetSyncTimeLeftToRespawn() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void PrepareObject(short 丏丛七专三丕丆世一, bool 丏丞丒丌丆东七丟丕) { }

	public void ResetState() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	public void SetSyncHealth(byte 丗丈丕七丘且丏丄与) { }

	public void SetSyncTimeLeftToRespawn(byte 下丁三丙且丒丄丁丛) { }

	private void Start() { }

	private void Update() { }

	private void 一丆丞专丙丌东世丛() { }

	[CompilerGenerated]
	protected override string 一且下丗丏丌与丁丅() { }

	[CompilerGenerated]
	internal static List<Renderer> 丁万丘与丒丄丑一万(Transform 丑丒丂不丝丛丗丞丐) { }

	private void 丂七丏丒七专丆下丑() { }

	private void 丂丅丌丕丛丟丕一下(int 丘丈下世七丑丘三丗) { }

	private void 丂丐丒丏世丟丒世丘(东与一丈丄丅丒丟丁 丛三丏一丙丗东且丆) { }

	private void 丄与丐丞丐丈丗丑万(bool 丒丝上丌丌东丞万万) { }

	private void 丌与丛万世不丁东丆(东与一丈丄丅丒丟丁 丛三丏一丙丗东且丆) { }

	private void 与丌丑业上丆专丘不() { }

	internal void 丏丅丂丅业不下丆丞(bool 丑丏丝业丈丂一丙上) { }

	[CompilerGenerated]
	protected override string 丑丒丌丑丁丆丞丈丐() { }

	private void 丑丙下丛丂丘丘丄丛(bool 丑丏丝业丈丂一丙上) { }

	private void 丒丙丘与丗丙三且丂(Transform 下丑丞丛丛丏世丐丆, float 与丐丂不万世丌丅丌, float 丛丞丙一丌不下丄丏, float 业丐丙丛丂丕丅三丐, 东与一丈丄丅丒丟丁 丛三丏一丙丗东且丆 = null) { }

	private void 专丌丗下万丅丂专丅() { }

	private void 专业专丂业万丂丆丐(东与一丈丄丅丒丟丁 丟丐丒丞丄丅丑丄且) { }

	protected bool 专东丌丁丗三丂丝上(Transform 丄下丐丆下下丗三丗) { }

	private void 专东丛东丗丛且下丁() { }

	internal void 且丅丟丅丞丌丙不丌() { }

	private void 丕丏丘丄下业一丅丂(bool 丒丝上丌丌东丞万万 = false) { }

	private List<Material> 丙且丙丙丐丒业三丘(Transform 丑世万丝与上七丗丗) { }

	private void 业丒东丁丐丞丐丂丐(bool 丑丏丝业丈丂一丙上) { }

	private void 东丂东丗丟丝丈与专(float 丒东东丙丈且不专丐, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐 = null) { }

	[IteratorStateMachine(typeof(世七专丝丈与且丘三))]
	private IEnumerator 东丟丂丗丟丙东丟丒(int 万丘上丒丌丂丑丕丘) { }

}
