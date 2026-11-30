//Type is in global namespace

public class AlternativeAttackSettings
{
	public 世下丞丏万业丆东丟 typeAlternativeAttack; //Field offset: 0x10
	public float damage; //Field offset: 0x14
	public float radiusDamageable; //Field offset: 0x18
	public List<Transform> pointForShoot; //Field offset: 0x20
	public float bulletSpeed; //Field offset: 0x28
	public float lifeTimeProjectile; //Field offset: 0x2C
	public bool isProjectileExplosion; //Field offset: 0x30
	public GameObject effectExplosion; //Field offset: 0x38
	public bool isFriendlyFire; //Field offset: 0x40
	[SerializeField]
	private BulletForBot _projectile; //Field offset: 0x48
	public bool isMoveByPhysics; //Field offset: 0x50
	public float angle; //Field offset: 0x54
	public float force; //Field offset: 0x58
	private int countPoolProjectile; //Field offset: 0x5C
	public float heathRegenPercent; //Field offset: 0x60
	public float disableAfterDelay; //Field offset: 0x64
	[SerializeField]
	private DisableWithDelay particleObject; //Field offset: 0x68
	public string nameAnimation; //Field offset: 0x70
	public bool subscribeOnActionAnimation; //Field offset: 0x78
	public float damageAfterDelay; //Field offset: 0x7C

	public int CountPoolProjectile
	{
		 get { } //Length: 4
	}

	internal DisableWithDelay ParticleObject
	{
		internal get { } //Length: 5
	}

	internal BulletForBot Projectile
	{
		internal get { } //Length: 5
	}

	public AlternativeAttackSettings() { }

	public int get_CountPoolProjectile() { }

	internal DisableWithDelay get_ParticleObject() { }

	internal BulletForBot get_Projectile() { }

}
