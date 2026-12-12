//Type is in global namespace

internal sealed class DamagedExplosionObject : BaseExplosionObject, 世一世丝三丅丗东丏, 七业丅业丅丞丘丂丈
{
	internal const string 丂丐丈丌丒一万丁丑; //Field offset: 0x0
	private float 七七三丛一丈丏丝世; //Field offset: 0x88
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x8C
	private float 下丌一丕三丐业丈丂; //Field offset: 0x90
	private bool 七丟丂丁丑丈丞丐丒; //Field offset: 0x94
	[Header("Damaged Effect settings")]
	public GameObject fireEffect; //Field offset: 0x98
	[Header("Damaged Health settings")]
	public float healthPoints; //Field offset: 0xA0
	private 世一世丝三丅丗东丏 丁丘丞丞三东业丘与; //Field offset: 0xA8
	[Range(1, 100)]
	public float percentHealthForFireEffect; //Field offset: 0xB0
	public float timeToDestroyByFire; //Field offset: 0xB4

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 5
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
		 get { } //Length: 5
	}

	public override bool 丆业丁一丌下且丒专
	{
		 get { } //Length: 14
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
		 get { } //Length: 9
	}

	public override Collider 丟专专丂三万丛与丏
	{
		 get { } //Length: 8
	}

	public DamagedExplosionObject() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public override bool get_IsAiming() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_targetTransform() { }

	public override Transform get_transform() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	public virtual bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	private void Update() { }

	private void 丆业三且丕东世丆专(bool 三丂丆丐丌丛东丆与) { }

	private void 且一丆丙丐丒丏与丆(bool 三丂丆丐丌丛东丆与) { }

	internal void 丕丝万丙丈丘丞丏丈(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂 = null) { }

	protected virtual void 世丆与世丑丕下万丟() { }

}
