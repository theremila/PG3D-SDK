//Type is in global namespace

internal sealed class DamagedExplosionObject : BaseExplosionObject, 东与一丈丄丅丒丟丁, 不三东丕丕丂丆丛丌
{
	internal const string 丐下丏丆东丛上丙不; //Field offset: 0x0
	private float 三丅丈万不丒丄七东; //Field offset: 0x88
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0x8C
	private float 七丞丞丞业东七丞丂; //Field offset: 0x90
	private bool 丐丞上丝丄丈丂丑与; //Field offset: 0x94
	[Header("Damaged Effect settings")]
	public GameObject fireEffect; //Field offset: 0x98
	[Header("Damaged Health settings")]
	public float healthPoints; //Field offset: 0xA0
	private 东与一丈丄丅丒丟丁 东丏丂丕三丛丒一丛; //Field offset: 0xA8
	[Range(1, 100)]
	public float percentHealthForFireEffect; //Field offset: 0xB0
	public float timeToDestroyByFire; //Field offset: 0xB4

	public override bool 丁下七下丁丐丁丗丛
	{
		 get { } //Length: 3
	}

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 9
	}

	public override Transform 丄下丐丆下下丗三丗
	{
		 get { } //Length: 5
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
		 get { } //Length: 14
	}

	public override Transform 丑丛万专丌丙丘世丂
	{
		 get { } //Length: 5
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

	public DamagedExplosionObject() { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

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

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	public virtual bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	private void Update() { }

	private void 丏丅丂丅业不下丆丞(bool 丑丏丝业丈丂一丙上) { }

	private void 丑丙下丛丂丘丘丄丛(bool 丑丏丝业丈丂一丙上) { }

	protected virtual void 丛丏上且丝东下丕丑() { }

	internal void 东丂东丗丟丝丈与专(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐 = null) { }

}
