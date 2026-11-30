namespace RilisoftBot;

internal class ShootingBot : BaseShootingBot, 丛且与一丙丄丌三下, 丆一丗丁与不丝世丟, 上三丆且丅丌丏丒专
{
	private const float 丁丙丞丁丄丛丐丅丒; //Field offset: 0x0
	private float 上丒东且丞丑专上丌; //Field offset: 0x378
	public float angle; //Field offset: 0x37C
	private List<Transform> 一上丕下东不业东丐; //Field offset: 0x380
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
	private bool 丈丆丏上丅丗丛丕与; //Field offset: 0x3C8

	internal bool 一一专上世丆东丏丒
	{
		internal set { } //Length: 7
	}

	public override bool 丈丕万丕世且丁丏丁
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public override GameObject 上丗丕丘丝三丒丞与
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public override float 丌世不丙丑丛丗且丗
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override float 与丝丄丐丟与丄与七
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override float 丒三一东丁七丙丄丝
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

	public virtual bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public override void set_p_damagePerHitMin(float 丞丟丟上七丗不下丐) { }

	public override void set_p_effectExplosion(GameObject 丞丟丟上七丗不下丐) { }

	public override void set_p_isProjectileExplosion(bool 丞丟丟上七丗不下丐) { }

	public override void set_p_radiusExplosion(float 丞丟丟上七丗不下丐) { }

	public override void set_p_speedBullet(float 丞丟丟上七丗不下丐) { }

	public void SetActiveHeadBodyCollider(bool 东丂下丁丕丆丄一丒) { }

	private float 丅上丅与丞且专丌且() { }

	internal void 丆与三丟丛丄丘丏业(bool 丞丟丟上七丗不下丐) { }

	protected virtual void 丈丂丗丙丆丘万下三() { }

	private BulletForBot 丈丒丞丌上丒丕万丘() { }

	private void 丈专一专专丟三万丐(Vector3 丙东上丐丞丝丐业丟, Vector3 下不丙三丌下丑丅丁, bool 与丁丄丑丘不丗一丏, bool 丑丑业下专丌世丐丞 = false, float 丘丐丂丂与与丆不上 = 0, float 丆丗丅丅三专东丅丒 = 2, float 丈上七丗丕下丙丗上 = 10) { }

	protected virtual void 丏丞丁东且丈丆丐丛(int 丘丞下丌丏丝丞丞丙) { }

	protected virtual void 丑东丆不丅丆丙丛丙() { }

	private float 丘不丅上丅丗丑丝丏(Transform 下丑丞丛丛丏世丐丆, Vector3 三三丟丝丕丝上丕专) { }

	private BulletForBot 丙专丗丌不丙业丄丕() { }

	protected virtual void 业万丙丛丆丂上下专(Transform 丙东上丐丞丝丐业丟, GameObject 下丑丞丛丛丏世丐丆, bool 丑丑业下专丌世丐丞 = false, float 丘丐丂丂与与丆不上 = 0, float 丆丗丅丅三专东丅丒 = 2, float 丈上七丗丕下丙丗上 = 10) { }

	private void 东丙上丝丗一丁丙下(Vector3 丙东上丐丞丝丐业丟, Vector3 下不丙三丌下丑丅丁, bool 一丐丙丑丙且丄业七 = false, float 丘丐丂丂与与丆不上 = 0, float 丆丗丅丅三专东丅丒 = 2, float 丈上七丗丕下丙丗上 = 10) { }

	private void 丝七七三且丕丙丁丟(GameObject 下丑丞丛丛丏世丐丆, Vector3 丂丟与丝丁丛丈不丏, bool 与丁丄丑丘不丗一丏) { }

}
