namespace RilisoftBot;

internal class BaseShootingBot : BaseBot, 丈丒三上丕业七上丙, 丏专丙丂一不丟丙且
{
	protected const int 不丙丘丈丌丅下丙丞; //Field offset: 0x0
	private bool 丗一丗丈与丏上不丌; //Field offset: 0x328
	private int 丙丂丛丝丐丙东丙丏; //Field offset: 0x32C
	private int 丗上丛丗丗下万丁丈; //Field offset: 0x330
	private int 丁丘与且丆世业不三; //Field offset: 0x334
	public bool isBossScaller; //Field offset: 0x338
	[Header("Shooting damage settings")]
	public GameObject bulletPrefab; //Field offset: 0x340
	protected GameObject[] 丁七丕丘丄丝世丒与; //Field offset: 0x348
	protected GameObject[] 专专丑丝丘丕七专丈; //Field offset: 0x350
	protected float 丙且下且丆上丅丕丙; //Field offset: 0x358
	public Transform[] firePoints; //Field offset: 0x360
	public Transform headPoint; //Field offset: 0x368
	public bool isFriendlyFire; //Field offset: 0x370
	public bool isSequentialShooting; //Field offset: 0x371
	[Header("Detect shot settings")]
	public float rangeShootingDistance; //Field offset: 0x374

	public override bool 且下业一不且且丘丕
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public override float 丙丒专下万专专专与
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public BaseShootingBot() { }

	public virtual bool CheckEnemyInAttackZone(float 丑丙丝专丏丏世七三) { }

	public override bool get_p_isFriendlyFire() { }

	public override float get_p_rangeShootingDistance() { }

	public virtual Vector3 GetHeadPoint() { }

	public virtual float GetMaxAttackDistance() { }

	public override void set_p_isFriendlyFire(bool 丞丟丙丅下万丒丙七) { }

	public override void set_p_rangeShootingDistance(float 丞丟丙丅下万丒丙七) { }

	protected override void 一丑丄丁丌东丘专万(int 与丕下不丆且丈一丒) { }

	protected virtual void 丁业丏且丄丘三三三() { }

	protected override void 丅丞东丞七丆丅东下() { }

	protected GameObject 万丛丈丈不上丆丟东() { }

	protected virtual void 上上与丛专丏丒丆业() { }

	internal virtual void 上丗丐丏丘三东东七() { }

	protected GameObject 不与丞丁丏下丝且东() { }

	protected override void 与东丌下丛且丂丗丁(Transform 三丟世丏丅三丐丄万, GameObject 上世业且丁丝且丆丘, bool 丛且丑丐上业业丑不 = false, float 丘丄丏丙丞三丝东丝 = 0, float 丄万不丞业丒丝一丞 = 2, float 下丁丁专丒万丘下丆 = 10) { }

	protected override void 丐丄丑丆丆丝丒丒下(GameObject 上世业且丁丝且丆丘, bool 丛且丑丐上业业丑不 = false, float 丘丄丏丙丞三丝东丝 = 0, float 丄万不丞业丒丝一丞 = 2, float 下丁丁专丒万丘下丆 = 10) { }

	protected override Transform 丑万丗东丈丌世丄丆() { }

	internal virtual void 丗丟丙世专丙上丗丟() { }

	internal string 且丐丏与东丟丏专三() { }

	internal void 丙丁丏丛上丒三一丗(GameObject 上世业且丁丝且丆丘, float 丄与丂丂丆丅七与丟, float 万丘三一丕万业丂不, float 丆丒丂上丌万丟丗丗) { }

	protected override void 丙不丒下丏七丅业世() { }

	internal void 东世万业七丂万七丆(GameObject 上世业且丁丝且丆丘) { }

}
