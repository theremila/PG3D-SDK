//Type is in global namespace

internal class RocketSettings : PGBehaviour
{
	internal enum 丆且丑丘丗丆丘丈东 : int
	{
		Rocket = 0,
		Grenade = 1,
		Bullet = 2,
		MegaBullet = 3,
		Autoaim = 4,
		Bomb = 5,
		AutoaimBullet = 6,
		Ball = 7,
		GravityRocket = 8,
		Lightning = 9,
		AutoTarget = 10,
		StickyBomb = 11,
		Ghost = 12,
		ChargeRocket = 13,
		ToxicBomb = 14,
		GrenadeBouncing = 15,
		SingularityGrenade = 16,
		NuclearGrenade = 17,
		StickyMine = 18,
		Molotov = 19,
		Drone = 20,
		FakeBonus = 21,
		BlackMark = 22,
		Firework = 23,
		HomingGrenade = 24,
		SlowdownGrenade = 25,
		ControlledByJoystick = 26,
		ChargeSingularity = 27,
		ClusterBomb = 28,
		Spinner = 29,
		BionicShield = 30,
		Boomerang = 31,
		Plague = 32,
		PortalGrenade = 33,
		ClusterGrenadeBouncing = 34,
		SingularityHolePositiveBuff = 35,
		PierceGrenade = 36,
		BarrierAggressionBullet = 37,
	}

	[Header("General settings")]
	public 丆且丑丘丗丆丘丈东 typeFly; //Field offset: 0x50
	public 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0x54
	[SerializeField]
	internal 丆七丂不万万丆与下 typeKilsIconChat; //Field offset: 0x58
	public float lifeTime; //Field offset: 0x5C
	[SerializeField]
	internal bool rayToTarget; //Field offset: 0x60
	[SerializeField]
	private float startForce; //Field offset: 0x64
	[SerializeField]
	internal string explosionName; //Field offset: 0x68
	[SerializeField]
	internal string explosionWallName; //Field offset: 0x70
	internal float 丟丅丞丂丁丂丕世丁; //Field offset: 0x78
	[SerializeField]
	public float ghostNextTartgetDamageMultipler; //Field offset: 0x7C
	public bool useGravity; //Field offset: 0x80
	public bool velocityBasedRotation; //Field offset: 0x81
	public bool spiralTrajectory; //Field offset: 0x82
	public bool isHarpoonProjectile; //Field offset: 0x83
	public bool isAreaDamage; //Field offset: 0x84
	public float areaSelfDamageMultiplier; //Field offset: 0x88
	public bool areaInstantFirstHit; //Field offset: 0x8C
	public bool isPoisonAreaDamage; //Field offset: 0x8D
	public bool dontDoSelfDamage; //Field offset: 0x8E
	public bool throughWalls; //Field offset: 0x8F
	[Header("Particles")]
	public GameObject flyParticle; //Field offset: 0x90
	public TrailRenderer trail; //Field offset: 0x98
	public Rotator droneRotator; //Field offset: 0xA0
	public GameObject droneParticle; //Field offset: 0xA8
	public GameObject[] smokeEffects; //Field offset: 0xB0
	public ParticleSystem[] throughEnemiesParticle; //Field offset: 0xB8
	[Header("Size detect collider")]
	[Tooltip("Зона детекта. При включённом useSeparateTargetsCollider — только статичное окружение (стены, элементы карты), иначе — всё")]
	public Vector3 sizeBoxCollider; //Field offset: 0xC0
	public Vector3 centerBoxCollider; //Field offset: 0xCC
	[Tooltip("Раздельный детект: цели (игроки, боты, петы, турели, разрушаемое) — по Targets-боксу, статичное окружение — по sizeBoxCollider")]
	public bool useSeparateTargetsCollider; //Field offset: 0xD8
	[Tooltip("Зона детекта целей. (-1,-1,-1) = не инициализировано, при включении флага заполняется значениями sizeBoxCollider")]
	public Vector3 sizeBoxColliderTargets; //Field offset: 0xDC
	public Vector3 centerBoxColliderTargets; //Field offset: 0xE8
	[SerializeField]
	private bool dynamicCollisionCollider; //Field offset: 0xF4
	[Header("For Chainlight mine")]
	public bool isChainLightMine; //Field offset: 0xF5
	public float chainlightMineDamage; //Field offset: 0xF8
	public float chainlightMineRadius; //Field offset: 0xFC
	[Header("For AutoTarget, Autoaim")]
	public float autoRocketForce; //Field offset: 0x100
	[Header("For AutoTarget, ToxicBomb")]
	public float raduisDetectTarget; //Field offset: 0x104
	[Header("For AutoTarget, StickyBomb, ToxicBomb")]
	public float toxicHitTime; //Field offset: 0x108
	public float toxicDamageMultiplier; //Field offset: 0x10C
	[Header("For StickyBomb, ToxicBomb")]
	public bool isDamageExplosionToxicBomb; //Field offset: 0x110
	public 丆七丂不万万丆与下 tickDamageTypeForToxicBomb; //Field offset: 0x114
	public GameObject stickedParticle; //Field offset: 0x118
	public float stickyDetectRadiusMultiplier; //Field offset: 0x120
	[Header("For Lightning")]
	public int countJumpLightning; //Field offset: 0x124
	public float raduisDetectTargetLightning; //Field offset: 0x128
	public Single[] lightningDamageMultipliers; //Field offset: 0x130
	public string explosionNameLightning; //Field offset: 0x138
	public bool sequentialLightningChain; //Field offset: 0x140
	[Header("For charge weapon")]
	public float chargeScaleMin; //Field offset: 0x144
	public float chargeScaleMax; //Field offset: 0x148
	[Range(0.01, 1)]
	[SerializeField]
	internal float chargeMinSartForceModifire; //Field offset: 0x14C
	[Header("For controlled by joystick")]
	public Transform cameraPoint; //Field offset: 0x150
	[Header("For charge singularity weapon")]
	public string singularityName; //Field offset: 0x158
	[Header("For cluster bomb")]
	public int clustersCount; //Field offset: 0x160
	public int clustersRocketNum; //Field offset: 0x164
	public float clusterBombsRadiusAppearance; //Field offset: 0x168
	public float clustersDamageMultipier; //Field offset: 0x16C
	public float clustersRadiusDamage; //Field offset: 0x170
	public float minYScatter; //Field offset: 0x174
	public float maxYScatter; //Field offset: 0x178
	[Header("For spiral trajectory")]
	public bool spiralRandomStartAngle; //Field offset: 0x17C
	public float spiralLateralSpeed; //Field offset: 0x180
	public float spiralAngularSpeed; //Field offset: 0x184
	[Header("Ricochet")]
	public bool isRickochet; //Field offset: 0x188
	public int rickochetsCount; //Field offset: 0x18C
	public AudioSource ricochetAudio; //Field offset: 0x190
	public ParticleSystem ricochetParticles; //Field offset: 0x198
	[Header("Time Damage")]
	public bool timeDamage; //Field offset: 0x1A0
	public float timeDamageDuration; //Field offset: 0x1A4
	public float timeDamageMultiplier; //Field offset: 0x1A8
	public int timeDamageTicks; //Field offset: 0x1AC
	public float timeDamageRadius; //Field offset: 0x1B0
	public float timeDamageRadiusToOwnerMultiplier; //Field offset: 0x1B4
	public bool noStraightDamage; //Field offset: 0x1B8
	[Header("GradualExplosions")]
	public bool GradualExplosions; //Field offset: 0x1B9
	public float gradualFlyDistance; //Field offset: 0x1BC
	public int gradualExplosionsCount; //Field offset: 0x1C0
	[Header("Auto Homing")]
	public float autoHomingAngle; //Field offset: 0x1C4
	[Header("Dot Effects")]
	public bool isPoisoning; //Field offset: 0x1C8
	public int poisonCount; //Field offset: 0x1CC
	public float poisonDamageMultiplier; //Field offset: 0x1D0
	public float poisonTime; //Field offset: 0x1D4
	[SerializeField]
	internal 丁不丕三丈下上丏丒 poisonType; //Field offset: 0x1D8
	[SerializeField]
	internal bool isIgnoreIgnoreDamage; //Field offset: 0x1DC
	[Header("Plague")]
	public float plagueMineTime; //Field offset: 0x1E0
	public float plagueMineDamageRadiusDetect; //Field offset: 0x1E4
	public float plagueMineDamageRadius; //Field offset: 0x1E8
	public float plagueMineDamageMultiplier; //Field offset: 0x1EC
	public int plagueRocketNum; //Field offset: 0x1F0
	public float plagueRocketDamageRadius; //Field offset: 0x1F4
	public float plagueRocketDamageMultiplier; //Field offset: 0x1F8
	[Header("Boomerang")]
	public float boomerangDistance; //Field offset: 0x1FC
	public bool rotateRocketAfterReturn; //Field offset: 0x200
	public bool boomerangUseTrail; //Field offset: 0x201
	public bool useShootReturn; //Field offset: 0x202
	[Header("Random Start Life")]
	public bool useRandomLifeTime; //Field offset: 0x203
	public float minLifeTime; //Field offset: 0x204
	public float maxLifeTime; //Field offset: 0x208
	public float stepRandomLifeTime; //Field offset: 0x20C
	[Header("BFG settings")]
	public bool isBFG; //Field offset: 0x210
	public float bfgRadius; //Field offset: 0x214
	public float bfgPlayerDamageMultiplier; //Field offset: 0x218
	public float bfgMobDamageMultiplier; //Field offset: 0x21C
	public float bfgLightningTimeLife; //Field offset: 0x220
	public AudioSource bfgLightningAudio; //Field offset: 0x228
	public BFGLightning[] bfgLightnings; //Field offset: 0x230
	[Header("Portal Grenade")]
	public bool IsPortalGrenadeDamage; //Field offset: 0x238
	private float 丘丏丞丐丆且丙业七; //Field offset: 0x23C
	private Vector3 丛丈丕丅业丐丏世万; //Field offset: 0x240
	private Vector3 丝丅丄丄上丝丝丘丟; //Field offset: 0x24C
	private Vector3 丐不专专七不丆不丛; //Field offset: 0x258
	private Vector3 丏万下与丄丁丝丄专; //Field offset: 0x264
	private Vector3 丅世丛万下业下万七; //Field offset: 0x270
	private Vector3 万东丛业且丐业丘丒; //Field offset: 0x27C
	private Vector3 丁丘丁丁丝丑上丝丗; //Field offset: 0x288
	private Vector3 丏万且一世一丈丗且; //Field offset: 0x294
	private float 且丞丘丒丏丙丝一丝; //Field offset: 0x2A0
	[SerializeField]
	[Tooltip("Взрыв с точки телепортации")]
	internal string explosionPortalGrenadeName; //Field offset: 0x2A8
	[Header("Change direction to aim point after hit")]
	public bool changeDirectionAfterHit; //Field offset: 0x2B0
	private GrenadeTrigger 与丑一一且上丆丙丏; //Field offset: 0x2B8
	[Header("Pierce Greanade")]
	[SerializeField]
	internal float MaxWallPenetrationThickness; //Field offset: 0x2C0
	[SerializeField]
	internal string ThroughWallStartExplosionName; //Field offset: 0x2C8
	[SerializeField]
	internal string ThroughWallEndExplosionName; //Field offset: 0x2D0
	private Rocket 丅专丟与丗丛丏与丑; //Field offset: 0x2D8

	internal Vector3 七丈丞与丄丑三丒丑
	{
		internal get { } //Length: 101
	}

	private Rocket 七业三丅丕下丛丄万
	{
		private get { } //Length: 266
	}

	public bool 丅丘万丘丈丟丒丈丄
	{
		 get { } //Length: 234
	}

	internal Vector3 丆专三丕东丅丁丂丝
	{
		internal get { } //Length: 25
	}

	internal bool 上丗丄丂与一丐下一
	{
		internal get { } //Length: 56
	}

	internal Vector3 丌三丏不万万丆丝丘
	{
		internal get { } //Length: 81
	}

	internal Vector3 不丗丛丙万丁且丏丑
	{
		internal get { } //Length: 148
	}

	internal Vector3 丏丈万业万丌丛丆一
	{
		internal get { } //Length: 101
	}

	internal Vector3 专且丕丒丕丅丑丆丞
	{
		internal get { } //Length: 25
	}

	internal Vector3 丗丆东丈业丅东丝丏
	{
		internal get { } //Length: 81
	}

	internal Vector3 丗丞丞专一下一丑丙
	{
		internal get { } //Length: 148
	}

	internal float 丛丄丕丕一丞丂万丙
	{
		internal get { } //Length: 465
	}

	internal float 丛丝东上丕丏丁丑丑
	{
		internal get { } //Length: 174
	}

	private bool 丞丄丅专丆与丂七丌
	{
		private get { } //Length: 168
	}

	public RocketSettings() { }

	private void Awake() { }

	public static float CalcVelocity(float 丛丝丄丄丅万一不与, float 专丑丐不丕丟丕上丘, float 丙上三丂上丌丕丌一) { }

	private void FixedUpdate() { }

	public bool get_DynamicCollisionCollider() { }

	internal float 丁上丒丑丞专丙丙万() { }

	private bool 丁东三万丌业七专业() { }

	internal Vector3 三七丝上丌七上七一() { }

	internal float 不丌丝丌专丏三一丐() { }

	internal Vector3 与丕万丄丅三七丒万() { }

	internal Vector3 丏不丝丞下丞丂丈丕() { }

	internal Vector3 丑一丞万丝丞不丕丂() { }

	internal void 丑专丝丏专东丛丘丗() { }

	internal void 丗专三丄丗丁丒一丑() { }

	internal Vector3 丗专丟丒上丝丈万且() { }

	private Rocket 世丒丄丘丛万丘世业() { }

	internal Vector3 丘一万丈七丐丌丄不() { }

	internal bool 丘丛丒七丐丕七丅下() { }

	internal void 丙丐专丑丟丌丙丈丐(GrenadeTrigger 与丑一一且上丆丙丏) { }

	internal Vector3 业丐丑丐丄丂丅丁丑() { }

	internal void 丛上上丕下丆世丕专(Vector3 专丅下上丙丂丗七丁, Vector3 丁丂且世丘丐丆专丘) { }

	internal Vector3 丞一丕上丅业丂丒业() { }

	private void 丞与丟丕丆丑万丆丆() { }

}
