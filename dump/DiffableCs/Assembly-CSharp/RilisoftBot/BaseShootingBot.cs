namespace RilisoftBot;

internal class BaseShootingBot : BaseBot, 丆一丗丁与不丝世丟, 上三丆且丅丌丏丒专
{
	protected const int 丟世丘丝世丞丝丟丙; //Field offset: 0x0
	private bool 丌丐丕业上业丅丄丌; //Field offset: 0x328
	private int 丟三且丘丏专丙不七; //Field offset: 0x32C
	private int 丛丕东一丑丛一丆一; //Field offset: 0x330
	private int 丁丄丗丘丞丄丏丘东; //Field offset: 0x334
	public bool isBossScaller; //Field offset: 0x338
	[Header("Shooting damage settings")]
	public GameObject bulletPrefab; //Field offset: 0x340
	protected GameObject[] 丗丙丂丐丞丈丒丒且; //Field offset: 0x348
	protected GameObject[] 丙丗丆丟丕丛万丘万; //Field offset: 0x350
	protected float 丑与丏三丈东丐丞丝; //Field offset: 0x358
	public Transform[] firePoints; //Field offset: 0x360
	public Transform headPoint; //Field offset: 0x368
	public bool isFriendlyFire; //Field offset: 0x370
	public bool isSequentialShooting; //Field offset: 0x371
	[Header("Detect shot settings")]
	public float rangeShootingDistance; //Field offset: 0x374

	public override bool 丅丞万丁丒丝丟丅丙
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public override float 世丛丁丕丏丕丂丈丁
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public BaseShootingBot() { }

	public virtual bool CheckEnemyInAttackZone(float 世丒丑丗丐三世丐丞) { }

	public override bool get_p_isFriendlyFire() { }

	public override float get_p_rangeShootingDistance() { }

	public virtual Vector3 GetHeadPoint() { }

	public virtual float GetMaxAttackDistance() { }

	public override void set_p_isFriendlyFire(bool 丞丟丟上七丗不下丐) { }

	public override void set_p_rangeShootingDistance(float 丞丟丟上七丗不下丐) { }

	internal void 丄丙丟丌七丏丅丗东(GameObject 下丑丞丛丛丏世丐丆, float 丐丂丞丈上丂世丄不, float 丂丘丟丂丁丐三不丕, float 上丆丗丙丐丘丅丄丈) { }

	protected override void 丆丂丑丙丒丙丌不丅(GameObject 下丑丞丛丛丏世丐丆, bool 丑丑业下专丌世丐丞 = false, float 丘丐丂丂与与丆不上 = 0, float 丆丗丅丅三专东丅丒 = 2, float 丈上七丗丕下丙丗上 = 10) { }

	protected override Transform 丆丒丞三丝丙丛丛丆() { }

	protected virtual void 丈丂丗丙丆丘万下三() { }

	protected GameObject 三下丒下一丕丝丗丘() { }

	protected override void 丏下丄万丑丌丂丆一() { }

	protected override void 丏丞丁东且丈丆丐丛(int 丘丞下丌丏丝丞丞丙) { }

	protected override void 丑业七专丂丕丐丒业() { }

	protected virtual void 丑东丆不丅丆丙丛丙() { }

	internal void 丗丑下一丄丕一丄专(GameObject 下丑丞丛丛丏世丐丆) { }

	internal virtual void 世丗丞三下不丑东丑() { }

	protected override void 业万丙丛丆丂上下专(Transform 丙东上丐丞丝丐业丟, GameObject 下丑丞丛丛丏世丐丆, bool 丑丑业下专丌世丐丞 = false, float 丘丐丂丂与与丆不上 = 0, float 丆丗丅丅三专东丅丒 = 2, float 丈上七丗丕下丙丗上 = 10) { }

	protected GameObject 丛丁一丗丝万不业丄() { }

	internal virtual void 丛丝丞丗丅丟丝下且() { }

	internal string 东丙丘丑丅丛七业丁() { }

}
