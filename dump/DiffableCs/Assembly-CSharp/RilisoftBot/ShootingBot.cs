namespace RilisoftBot;

internal class ShootingBot : BaseShootingBot, 世世且丙业丄万与七, 丈丒三上丕业七上丙, 丏专丙丂一不丟丙且
{
	private const float 业丐丂专丈专丂丐丁; //Field offset: 0x0
	private float 七丛丕专世丝东下世; //Field offset: 0x378
	public float angle; //Field offset: 0x37C
	private List<Transform> 丏丄丟与丝上丏丆下; //Field offset: 0x380
	public float damagePerHitMin; //Field offset: 0x388
	public GameObject effectExplosion; //Field offset: 0x390
	public float force; //Field offset: 0x398
	[Header("Automatic bullet speed settings")]
	public bool isCalculateSpeedBullet; //Field offset: 0x39C
	[Header("Physics shot settings")]
	public bool isMoveByPhysics; //Field offset: 0x39D
	[Header("Explosion damage settings")]
	public bool isProjectileExplosion; //Field offset: 0x39E
	public float radiusExplosion; //Field offset: 0x3A0
	[Header("Shooting sound settings")]
	public AudioClip shootingSound; //Field offset: 0x3A8
	public float speedBullet; //Field offset: 0x3B0
	[SerializeField]
	private SphereCollider headCollider; //Field offset: 0x3B8
	[SerializeField]
	private BoxCollider bodyCollider; //Field offset: 0x3C0
	private bool 丅丟丝世丄与七不丅; //Field offset: 0x3C8

	public override float 一专下三与下不丗丑
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override GameObject 丁下丒丒丗丙上丞丒
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public override bool 丂丌下东且三东万丏
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal bool 丈丆丛丙丒丕与不东
	{
		internal set { } //Length: 7
	}

	public override float 丒丟丛上丒丒三丞一
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override float 丗下不丞万丕丆丗业
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public ShootingBot() { }

	public override float get_p_damagePerHitMin() { }

	public override GameObject get_p_effectExplosion() { }

	public override bool get_p_isProjectileExplosion() { }

	public override float get_p_radiusExplosion() { }

	public override float get_p_speedBullet() { }

	public virtual bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public override void set_p_damagePerHitMin(float 丞丟丙丅下万丒丙七) { }

	public override void set_p_effectExplosion(GameObject 丞丟丙丅下万丒丙七) { }

	public override void set_p_isProjectileExplosion(bool 丞丟丙丅下万丒丙七) { }

	public override void set_p_radiusExplosion(float 丞丟丙丅下万丒丙七) { }

	public override void set_p_speedBullet(float 丞丟丙丅下万丒丙七) { }

	public void SetActiveHeadBodyCollider(bool 丅丐丛丛丞丟万丆丕) { }

	protected virtual void 一丑丄丁丌东丘专万(int 与丕下不丆且丈一丒) { }

	private BulletForBot 丁业三世丐业业上丘() { }

	protected virtual void 丁业丏且丄丘三三三() { }

	private void 丈丅丄丂三丝专丙丁(Vector3 三丟世丏丅三丐丄万, Vector3 丞丂丕七丏上三丐丁, bool 不丞丑丟丙东东世上 = false, float 丘丄丏丙丞三丝东丝 = 0, float 丄万不丞业丒丝一丞 = 2, float 下丁丁专丒万丘下丆 = 10) { }

	private BulletForBot 丈丈丘丏丁丘三丗丄() { }

	private void 丈丟丐万世丏一专丙(GameObject 上世业且丁丝且丆丘, Vector3 丒丘丘丘丕丌丐丁丛, bool 丏且东丂业专丝丁与) { }

	protected virtual void 上上与丛专丏丒丆业() { }

	private void 上丏世丅丝专业丏丆(Vector3 三丟世丏丅三丐丄万, Vector3 丞丂丕七丏上三丐丁, bool 丏且东丂业专丝丁与, bool 丛且丑丐上业业丑不 = false, float 丘丄丏丙丞三丝东丝 = 0, float 丄万不丞业丒丝一丞 = 2, float 下丁丁专丒万丘下丆 = 10) { }

	private float 不丂丄专丄丒丛丏丕() { }

	protected virtual void 与东丌下丛且丂丗丁(Transform 三丟世丏丅三丐丄万, GameObject 上世业且丁丝且丆丘, bool 丛且丑丐上业业丑不 = false, float 丘丄丏丙丞三丝东丝 = 0, float 丄万不丞业丒丝一丞 = 2, float 下丁丁专丒万丘下丆 = 10) { }

	internal void 丑万丞丐一专丙丁七(bool 丞丟丙丅下万丒丙七) { }

	private float 丘丛丕丒丌三丒世一(Transform 上世业且丁丝且丆丘, Vector3 上丁丄东专丅丂丏下) { }

}
