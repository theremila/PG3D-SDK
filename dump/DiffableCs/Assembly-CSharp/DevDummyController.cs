//Type is in global namespace

internal sealed class DevDummyController : MonoBehaviour, 东与一丈丄丅丒丟丁, 不三东丕丕丂丆丛丌, 丗世三且丑三上丂一, 丕三丏丟丞丏且专丅
{
	[CompilerGenerated]
	private sealed class 丆且上丂丂上丟业丞 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆且上丂丂上丟业丞(int <>1__state) { }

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
	private Action<丑丁七丟东丙三一专> 丗下七丗丗丞丐丈丙; //Field offset: 0x20
	[CompilerGenerated]
	private Action<丗世三且丑三上丂一> 七一丟下丛三丝七七; //Field offset: 0x28
	[CompilerGenerated]
	private Action<丒丝丑七与丛丐万三> 业丁不世三丝丅丂丘; //Field offset: 0x30
	public Collider _aimCollider; //Field offset: 0x38
	public Collider _bodyAimCollider; //Field offset: 0x40
	public Collider _headAimCollider; //Field offset: 0x48
	public Animation _animation; //Field offset: 0x50
	private Collider 丙丕丒丞丒丆丗丒丏; //Field offset: 0x58
	private SkinnedMeshRenderer 丝业丙丙丝七丂丝三; //Field offset: 0x60
	private Texture 一与一丐丁丂丟世丆; //Field offset: 0x68
	private Single[] 下专专万不且丕丛且; //Field offset: 0x70
	private int 三丑丞万丞业丏丞丌; //Field offset: 0x78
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
	internal List<GameObject> 丁丕专与与丟丞专一; //Field offset: 0xB0
	private readonly string 丂丒丟专上丙丏丕丘; //Field offset: 0xB8
	private float 丛丆丈七丒上丝东东; //Field offset: 0xC0
	private string 上丛丘丛丏丞丏丈丒; //Field offset: 0xC8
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
	private bool 丆世且业上丕丟丗下; //Field offset: 0xEC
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
	private Shader 三丗与不丂丒丅丌丆; //Field offset: 0x110
	private Shader 不丙上丆下丗世丅丕; //Field offset: 0x118
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0x120

	public override event Action<丗世三且丑三上丂一> 七一丟下丛三丝七七
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Action<丑丁七丟东丙三一专> 丗下七丗丗丞丐丈丙
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Action<丒丝丑七与丛丐万三> 业丁不世三丝丅丂丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override float 一丆上业东丕东与业
	{
		 get { } //Length: 9
	}

	public override bool 丁下七下丁丐丁丗丛
	{
		 get { } //Length: 3
	}

	public override Transform 丂丟丘丙丑上丈东丅
	{
		 get { } //Length: 8
	}

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 9
	}

	public override Transform 丄下丐丆下下丗三丗
	{
		 get { } //Length: 35
	}

	public override Collider 万丅且业一丗业丆丄
	{
		 get { } //Length: 5
	}

	public override Vector3 万业丌丘一七三丝丒
	{
		 get { } //Length: 74
	}

	public override bool 丈丏业丄丕丌七丗丝
	{
		 get { } //Length: 102
	}

	private bool 下东下下丞丗丈丛三
	{
		private get { } //Length: 133
	}

	public override Transform 丑丛万专丌丙丘世丂
	{
		 get { } //Length: 35
	}

	public override Vector3 专业三丛丅丆且下不
	{
		 get { } //Length: 86
	}

	public override Collider 世不丛万丐不丅专丕
	{
		 get { } //Length: 5
	}

	public override Collider 丙丄丑东丝丒专丑丐
	{
		 get { } //Length: 5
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

	public DevDummyController() { }

	[CompilerGenerated]
	public override void add_OnDamagedByMe(Action<丑丁七丟东丙三一专> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void add_OnHealedByMe(Action<丒丝丑七与丛丐万三> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void add_OnHidedFromView(Action<丗世三且丑三上丂一> 丞丟丟上七丗不下丐) { }

	public override void AddHealthFromWeaponOnline(一东世丄世丗七丛丏 丕专丕丁专与万业一) { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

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

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void remove_OnDamagedByMe(Action<丑丁七丟东丙三一专> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void remove_OnHealedByMe(Action<丒丝丑七与丛丐万三> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void remove_OnHidedFromView(Action<丗世三且丑三上丂一> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	public void SetTexture(Texture 丗丅丝丝丄丛与丅三) { }

	public void SetXRayShader(bool 下丛万丄丈一丗丘丕) { }

	private void Update() { }

	private void 丄一丗与一上丅与专(且业丏与七丘东丝丞 业丒丁一丗上丑丛与) { }

	private bool 丆一丝东不丞丐不丆() { }

	private void 上三丒丒丗东丌丅丁() { }

	[IteratorStateMachine(typeof(丆且上丂丂上丟业丞))]
	private IEnumerator 与东丕丌与丝专丞丘(bool 丌丆上丏丕丑不丕专) { }

}
