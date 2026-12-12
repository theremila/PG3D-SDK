//Type is in global namespace

internal sealed class DevDummyController : MonoBehaviour, 世一世丝三丅丗东丏, 七业丅业丅丞丘丂丈, 丕丏丞与三丝丟三丙, 丂上不不与丛丁丞丝
{
	[CompilerGenerated]
	private sealed class 丅丟丌丝东丐丛且丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DevDummyController <>4__this; //Field offset: 0x20
		public bool isPoison; //Field offset: 0x28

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
		public 丅丟丌丝东丐丛且丄(int <>1__state) { }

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
	private Action<丈丞丑丕丄丟专丐丁> 丏丄丝不三三丌丁丐; //Field offset: 0x20
	[CompilerGenerated]
	private Action<丕丏丞与三丝丟三丙> 丈丗丈丏丕丁丛与东; //Field offset: 0x28
	[CompilerGenerated]
	private Action<丕三丈丂且丞东丛丏> 世丞丌万丌一丁丈专; //Field offset: 0x30
	public Collider _aimCollider; //Field offset: 0x38
	public Collider _bodyAimCollider; //Field offset: 0x40
	public Collider _headAimCollider; //Field offset: 0x48
	public Animation _animation; //Field offset: 0x50
	private Collider 丁丌丒丐东三丌专丛; //Field offset: 0x58
	private SkinnedMeshRenderer 东丗丁七丅三丕丒丆; //Field offset: 0x60
	private Texture 丑丘丐丁丑丗丘世丐; //Field offset: 0x68
	private Single[] 丞丘丙丟丑丏专上万; //Field offset: 0x70
	private int 且世丘三业丐万丂专; //Field offset: 0x78
	[SerializeField]
	private Texture hitTexture; //Field offset: 0x80
	[SerializeField]
	private Texture poisonHitTexture; //Field offset: 0x88
	[SerializeField]
	private TextMesh damagesTextMesh; //Field offset: 0x90
	[SerializeField]
	private Transform healthBar; //Field offset: 0x98
	[SerializeField]
	private float healthOnRespawn; //Field offset: 0xA0
	[SerializeField]
	private float maxHitPoints; //Field offset: 0xA4
	[SerializeField]
	private int takenDamagesCapacity; //Field offset: 0xA8
	internal List<GameObject> 丒丆与丟丑丁世三丞; //Field offset: 0xB0
	private readonly string 世丆丏一丐丆且丗丞; //Field offset: 0xB8
	private float 丗且且丞丕丈丁丂丏; //Field offset: 0xC0
	private string 丘丈专丒下丏丌丒丗; //Field offset: 0xC8
	public bool isFriendly; //Field offset: 0xD0
	[SerializeField]
	private bool needShowExplosion; //Field offset: 0xD1
	[SerializeField]
	private GameObject explosionGameObject; //Field offset: 0xD8
	[Header("Sniper Dummy")]
	[SerializeField]
	private bool _isSniperDummy; //Field offset: 0xE0
	[SerializeField]
	private float _timeForHide; //Field offset: 0xE4
	[SerializeField]
	private float _currentTimeForHide; //Field offset: 0xE8
	private bool 丙丑丗丂且世世丈东; //Field offset: 0xEC
	[SerializeField]
	private bool _respawnAtStartPoint; //Field offset: 0xED
	[SerializeField]
	private MovingDummy _moveDummy; //Field offset: 0xF0
	[SerializeField]
	private bool DoNotTouchThis; //Field offset: 0xF8
	[SerializeField]
	private string _keyLocalizeName; //Field offset: 0x100
	[SerializeField]
	private Transform SumDamagesIndicationHolder; //Field offset: 0x108
	private Shader 丁丈丙丄且丏丕丙丟; //Field offset: 0x110
	private Shader 丝专丅丟业丐不丘丁; //Field offset: 0x118
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x120

	public override event Action<丕丏丞与三丝丟三丙> 丈丗丈丏丕丁丛与东
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Action<丈丞丑丕丄丟专丐丁> 丏丄丝不三三丌丁丐
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Action<丕三丈丂且丞东丛丏> 世丞丌万丌一丁丈专
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override float 丁三丏丅七三丒世东
	{
		 get { } //Length: 9
	}

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 35
	}

	public override bool 七专业丈丗丏丈三丘
	{
		 get { } //Length: 3
	}

	public override Vector3 丄三丏与与丛丏丁丑
	{
		 get { } //Length: 74
	}

	public override Transform 丅丆丄丗一一丝三业
	{
		 get { } //Length: 8
	}

	public override Transform 丆丕丞万丁丗东且丝
	{
		 get { } //Length: 35
	}

	public override bool 丆业丁一丌下且丒专
	{
		 get { } //Length: 102
	}

	private bool 丆丛丈七七丐七七丞
	{
		private get { } //Length: 133
	}

	public override Vector3 丏丁丝丏丌丁丂丄不
	{
		 get { } //Length: 86
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override Collider 丕丛丟丑丞七丙东丟
	{
		 get { } //Length: 5
	}

	public override Collider 丙丗丆丐丂专丐丟且
	{
		 get { } //Length: 5
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 9
	}

	public override Collider 丟专专丂三万丛与丏
	{
		 get { } //Length: 5
	}

	public DevDummyController() { }

	[CompilerGenerated]
	public override void add_OnDamagedByMe(Action<丈丞丑丕丄丟专丐丁> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void add_OnHealedByMe(Action<丕三丈丂且丞东丛丏> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void add_OnHidedFromView(Action<丕丏丞与三丝丟三丙> 丞丟丙丅下万丒丙七) { }

	public override void AddHealthFromWeaponOnline(丟丙下丒与专下丘丌 一丝万万上丌丙丆上) { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	private void Awake() { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override float get_DamageIndicationHeightOffset() { }

	public override Collider get_headAimCollider() { }

	public override bool get_IsAiming() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Vector3 get_MyTransformPosition() { }

	public override Transform get_SumDamagesIndicatorPlaceHolder() { }

	public override Transform get_targetTransform() { }

	public override Transform get_transform() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void remove_OnDamagedByMe(Action<丈丞丑丕丄丟专丐丁> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void remove_OnHealedByMe(Action<丕三丈丂且丞东丛丏> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void remove_OnHidedFromView(Action<丕丏丞与三丝丟三丙> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	public void SetTexture(Texture 丛专丗下丕专丆丗丌) { }

	public void SetXRayShader(bool 一丕丝且丌业丕不业) { }

	private void Update() { }

	private void 丂丌不丌丑丅丌丄万() { }

	private void 万一丈三一丒丛东三(丆七丂不万万丆与下 丗丟丁丘上丛丅丘丘) { }

	[IteratorStateMachine(typeof(丅丟丌丝东丐丛且丄))]
	private IEnumerator 丈丙丛专丄丑七丑丈(bool 丛丆且七丄丆万一东) { }

	private bool 与丌丌丏丟下丆丛与() { }

}
