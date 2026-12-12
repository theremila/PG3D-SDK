//Type is in global namespace

public sealed class WeaponSounds : PGBehaviour
{
	internal enum 丄丁丗丂与丟丄七丕 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal enum 丄且丛下专丅丈业丆 : int
	{
		None = -1,
		Standart = 0,
	}

	internal enum 万世丞丐丒丛世丙不 : int
	{
		Railgun = 0,
	}

	internal enum 上丑丟丈东丆丐丟与 : int
	{
		none = -1,
		standart = 0,
		red = 1,
		for252 = 2,
		turquoise = 3,
		green = 4,
		violet = 5,
		pistol = 6,
		shotgun = 7,
		minigun = 8,
		snipe = 9,
		blue = 10,
		orange = 11,
		sniperViolet = 12,
		shotgunLonger = 13,
		sniperBlue = 14,
		voltage = 15,
		redSolid = 16,
		violetSolid = 17,
		redSolidSlim = 18,
	}

	internal enum 下业丏丗丅丁丞丁丂 : int
	{
		ragdoll = 0,
		explosion = 1,
		energyBlue = 2,
		energyRed = 3,
		energyPink = 4,
		energyCyan = 5,
		energyLight = 6,
		energyGreen = 7,
		energyOrange = 8,
		energyWhite = 9,
		like = 10,
		meltBlack = 11,
		stone = 12,
		blackGunk = 13,
		cartoon = 14,
		meltRed = 15,
		meltSouls = 16,
		explodeRed = 17,
		hypno = 18,
		flyingAngel = 19,
		bubbles = 20,
		pixelStorm = 21,
		meltRedSoft = 22,
	}

	internal enum 丑不七丐万三业七丟 : int
	{
		Automatic = 0,
		SingleShot = 1,
		Rockets = 2,
		Mortar = 3,
		Laser = 4,
		Shotgun = 5,
		Chainsaw = 6,
		Flamethrower = 7,
		ElectroThrower = 8,
		WallBreak = 9,
		AreaDamage = 10,
		Zoom = 11,
		ThroughEnemies = 12,
		Detonation = 13,
		GuidedAmmunition = 14,
		Ricochet = 15,
		SeveralMissiles = 16,
		Silent = 17,
		ForSandbox = 18,
		SlowTheTarget = 19,
		SemiAuto = 20,
		ChargingShot = 21,
		StickyMines = 22,
		DamageAbsorbtion = 23,
		ChainShot = 24,
		AutoHoming = 25,
		DamageSphere = 26,
		PoisonShots = 27,
		PoisonMines = 28,
		GravitationForce = 29,
		Healing = 30,
		Flying = 31,
		Radiation = 32,
		DamageReflection = 33,
		Invisibility = 34,
		Resurrection = 35,
		Burning = 36,
		TimeShift = 37,
		LifeSteal = 38,
		Melee = 39,
		GadgetBlocker = 40,
		AreaOfEffects = 41,
		Bleeding = 42,
		CriticalDamage = 43,
		DamageBoost = 44,
		DamageTransfer = 45,
		DisableJump = 46,
		Charm = 47,
		Random = 48,
		Ghost = 49,
		RocketControl = 50,
		SelfExplosion = 51,
		ArmorBonus = 52,
		XRayVision = 53,
		ClusterBomb = 54,
		DoubleJump = 55,
		Minigun = 56,
		TeammateHealing = 57,
		Harpoon = 58,
		Teleportation = 59,
		Spray = 60,
		EnemyDetector = 61,
		Curse = 62,
		PolymorphSheep = 63,
		PolymorphBeetle = 64,
		ReloadingDamage = 65,
		RandomRockets = 66,
		Nothing = 67,
		BurnProtection = 68,
		MarkingEnemies = 69,
		BoostDamageTeammate = 70,
		SequentialExplosions = 71,
		IncreaseHead = 72,
		SuperKick = 73,
		Shield = 74,
		Spurt = 75,
		HealingArea = 76,
		KilledTargetExplode = 77,
		PlayerHologram = 78,
		EnemyKillCancellation = 79,
		TimeDilation = 80,
		Vampirism = 81,
		StreamBeam = 82,
		Boomerang = 83,
		SeriesHits = 84,
		CoinDropChance = 85,
		Weakening = 86,
		Blind = 87,
		PlasmaRocket = 88,
		AmmoRestore = 89,
		WaterCannon = 90,
		InvisibilityReloading = 91,
		Barrier = 92,
		UnlimitedAmmo = 93,
		NoSelfDamage = 94,
		BonusPointsOnRevenge = 95,
		ShieldsPenetration = 96,
		ReloadingBlocksGadget = 97,
		ThermalVision = 98,
		TeleportationShoot = 99,
		ShieldReloading = 100,
		BonusPointsForKill = 101,
		BonusPointsForAssisits = 102,
		AmmoSteal = 103,
		SuperBurning = 104,
		InvisibilityAfterKill = 105,
		SuperRocketJump = 106,
		PolymorphMutant = 107,
		TargetFreeze = 108,
		ReloadingHealing = 109,
		SpurtIfFullCharged = 110,
		ReloadingHealingTeammate = 111,
		DamageBoostAfterKill = 112,
		ShotgunLaser = 113,
		ReloadingHologram = 114,
		ElectroShock = 115,
		FastAfterKill = 116,
		ClusterMine = 117,
		HarpoonIfFullCharged = 118,
		IncreaseHeadDamage = 119,
		InvisibilityAfterRespawn = 120,
		ReloadingArmorRestore = 121,
		GemDropChance = 122,
		PoisonProtection = 123,
		ReducedHeadDamage = 124,
		LifeAndArmorSteal = 125,
		BleedingProtection = 126,
		DotgProtection = 127,
		ReloadingHealAndArmorRestore = 128,
		ReloadingFirstCrit = 129,
		ReloadingBazooka = 130,
		AmmoRestoreTeammate = 131,
		Stun = 132,
		PolymorphError = 133,
		ReloadinGravitationForce = 134,
		SuperPoison = 135,
		PolymorphAlien = 136,
		StatTrack = 137,
		ArmorRegen = 138,
		HealingAndArmorRegen = 139,
		Marathon = 140,
		ChargeSlow = 141,
		Berserk = 142,
		Backstab = 143,
		BarrierAgression = 144,
		CleanseOnReload = 145,
		StickyAim = 146,
		PierceGrenade = 147,
		InstantReload = 148,
		DamageBoostAfterHeadshot = 149,
		TeammateShield = 150,
		CheatDeath = 151,
		ShieldArea = 152,
		OpticalChainDamage = 153,
		Cool = 154,
		AreaGadgetBlock = 155,
		StunResist = 156,
		None = 99999,
	}

	internal enum 业丟东丅丌丑丞丛下 : int
	{
		Sheep = 0,
		Beetle = 1,
		Mutant = 2,
		Cube = 3,
		AncKnow = 4,
	}

	internal enum 丛丛丅丄丄上丅丏世 : int
	{
		None = -1,
		PlayerShield = 0,
	}

	internal enum 丞丒上上不丕丗丕丘 : int
	{
		HeadMagnifier = 0,
		Polymorpher = 1,
		Dash = 2,
		Harpoon = 3,
	}

	internal const string 丟丝丘丂丑不丞丞业; //Field offset: 0x0
	private const float 丐丘丘丏丟丑不丝丑; //Field offset: 0x0
	private const float 丟下三丐东丆且与与; //Field offset: 0x0
	internal static Dictionary<Int32, Int32> 丟丌不丏上丐世世丕; //Field offset: 0x0
	internal static readonly string 三丞三下丆丒与丈万; //Field offset: 0x8
	internal static readonly string 丌丙三三世万业丟专; //Field offset: 0x10
	internal static readonly string 丟东丂丑丏丛下丝丅; //Field offset: 0x18
	internal static readonly string 丌丌丑下丞丛业丙丌; //Field offset: 0x20
	internal static readonly string 丄丙一丛丞丅丆丂丟; //Field offset: 0x28
	internal static readonly string 丟上专丟丟一业丈万; //Field offset: 0x30
	internal static readonly string 丗丟不丄丅丏丕丄丛; //Field offset: 0x38
	internal static readonly string 丂七万丁一丘上丈丘; //Field offset: 0x40
	internal static readonly string 丌东丐丕丟丙丆不与; //Field offset: 0x48
	internal static readonly string 且三世丕丝东丁三丞; //Field offset: 0x50
	internal static readonly string 下东不与专与丏丑丅; //Field offset: 0x58
	internal static readonly string 万丕专丌丈丌丌丄丁; //Field offset: 0x60
	internal static readonly string 丂丞丐丈业万且上东; //Field offset: 0x68
	internal static readonly string 丛丏丛且东三丂丙丘; //Field offset: 0x70
	internal static readonly string 一万丕七下与上丂丅; //Field offset: 0x78
	internal static readonly string 丒丐丅上丙丑与丟七; //Field offset: 0x80
	internal static readonly string 丘丘三专丆丅七丆丞; //Field offset: 0x88
	private static String[] 丄丌与丙丝丝丅业丂; //Field offset: 0x90
	public static String[] alternativeNames; //Field offset: 0x98
	internal static Vector2 三丙专世丆丗丟丏三; //Field offset: 0xA0
	internal static float 丞丑东丆丆上丌且丈; //Field offset: 0xA8
	internal static bool 丌且丈不丁丁丏丐丗; //Field offset: 0xAC
	internal static bool 不丟丝业丄业丑丐丘; //Field offset: 0xAD
	internal static bool 七丁东丘与丛丘丒丛; //Field offset: 0xAE
	internal static bool 丑且丌丘丕丄丏丅丁; //Field offset: 0xAF
	[CompilerGenerated]
	private bool <丟一丈下与下东丐三>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <丒丙丅丗丗业丗丝世>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <丁丟丏下丙七丕丘丅>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private bool <丂丑丑丒专东丑三丂>k__BackingField; //Field offset: 0x53
	[CompilerGenerated]
	private bool <丗丟且不下东万丑一>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <上专业业丛万丟丏与>k__BackingField; //Field offset: 0x55
	[CompilerGenerated]
	private bool <一丅丟三丘丕下东丘>k__BackingField; //Field offset: 0x56
	[CompilerGenerated]
	private bool <丒丌丗世万丛且七丟>k__BackingField; //Field offset: 0x57
	private 丛丂丁丈专世丗丆丛 丄丛丁三丈上万丕丘; //Field offset: 0x58
	[Tooltip("Место нахождение оружия в нижнем баре игрока (раскладке)")]
	[下丞东丗一丈丏业丈("Common")]
	public int categoryNabor; //Field offset: 0x60
	public Int32[] filterMap; //Field offset: 0x68
	public 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0x70
	public int ammoInClip; //Field offset: 0x74
	public int InitialAmmo; //Field offset: 0x78
	public int maxAmmo; //Field offset: 0x7C
	public int ammoForBonusShotMelee; //Field offset: 0x80
	public int ammoFromBonus; //Field offset: 0x84
	public string localizeWeaponKey; //Field offset: 0x88
	public CustomInvisMaterialConfig[] CustomInvisShaderConfigs; //Field offset: 0x90
	[且丏且丘七丟丟上七]
	public string alternativeName; //Field offset: 0x98
	[下丞东丗一丈丏业丈("EventAndClan")]
	public bool IsEvent; //Field offset: 0xA0
	public bool IsCraftFromSet; //Field offset: 0xA1
	public bool IsCraft; //Field offset: 0xA2
	[且丏且丘七丟丟上七]
	public bool IsClansCraft; //Field offset: 0xA3
	[下丞东丗一丈丏业丈("Scatter")]
	public float tekKoof; //Field offset: 0xA4
	public float upKoofFire; //Field offset: 0xA8
	public float downKoofFirst; //Field offset: 0xAC
	public float downKoof; //Field offset: 0xB0
	internal float 不丁且丈丌丈丞丙丝; //Field offset: 0xB4
	[SerializeField]
	private float timerForTekKoofVisual; //Field offset: 0xB8
	[SerializeField]
	private float timerForTekKoofVisualByFireRate; //Field offset: 0xBC
	public float timeForTekKoofVisual; //Field offset: 0xC0
	[SerializeField]
	private bool firstShotScatter; //Field offset: 0xC4
	internal float 七万丐东丁丗与且丏; //Field offset: 0xC8
	[SerializeField]
	private float moveScatterCoeff; //Field offset: 0xCC
	[SerializeField]
	private bool instantHorizontalMoveScatterCoeff; //Field offset: 0xD0
	[SerializeField]
	private bool instantVerticalMoveScatterCoeff; //Field offset: 0xD1
	[SerializeField]
	private bool scatterInversion; //Field offset: 0xD2
	[SerializeField]
	[且丏且丘七丟丟上七]
	private bool enableRocketScatter; //Field offset: 0xD3
	[Tooltip("Есть ли у этого оружия зум (прицел)")]
	[下丞东丗一丈丏业丈("Zoom")]
	public bool isZooming; //Field offset: 0xD4
	public bool zoomXray; //Field offset: 0xD5
	[SerializeField]
	internal 丑丐丅丒丑丁下东丑 xRayType; //Field offset: 0xD8
	public GameObject iRayEffect; //Field offset: 0xE0
	[SerializeField]
	private float fieldOfViewZomm; //Field offset: 0xE8
	public bool considerScopeValues; //Field offset: 0xEC
	public float scopeCircleRadius; //Field offset: 0xF0
	public float scopePointsSpeed; //Field offset: 0xF4
	public float scopeMovementSpeed; //Field offset: 0xF8
	public float scopeTrashHoldForDistanceToPoint; //Field offset: 0xFC
	public float scopeStartValueSpeedIncreace; //Field offset: 0x100
	public float scopeIncreaceStep; //Field offset: 0x104
	public bool useZoomSensitivityMultiplierOverride; //Field offset: 0x108
	[Range(0.01, 2)]
	[且丏且丘七丟丟上七]
	public float zoomSensitivityMultiplierOverride; //Field offset: 0x10C
	[FormerlySerializedAs("startZone")]
	[下丞东丗一丈丏业丈("ZoomScatter")]
	public Vector2 startZoneZoom; //Field offset: 0x110
	[FormerlySerializedAs("maxKoof")]
	public float maxKoofZoom; //Field offset: 0x118
	[FormerlySerializedAs("upKoofFire")]
	public float upKoofFireZoom; //Field offset: 0x11C
	[FormerlySerializedAs("downKoofFirst")]
	public float downKoofFirstZoom; //Field offset: 0x120
	[FormerlySerializedAs("downKoof")]
	public float downKoofZoom; //Field offset: 0x124
	internal float 业丛丏与不丒业丆丁; //Field offset: 0x128
	[SerializeField]
	private bool firstShotScatterZoom; //Field offset: 0x12C
	[SerializeField]
	private float moveScatterCoeffZoom; //Field offset: 0x130
	[SerializeField]
	private bool instantHorizontalMoveScatterCoeffZoom; //Field offset: 0x134
	[SerializeField]
	private bool instantVerticalMoveScatterCoeffZoom; //Field offset: 0x135
	[SerializeField]
	private bool scatterInversionZoom; //Field offset: 0x136
	[SerializeField]
	[且丏且丘七丟丟上七]
	public float recoilCoeffZoom; //Field offset: 0x138
	[下丞东丗一丈丏业丈("Shields Penetration")]
	public bool ignoreBarrier; //Field offset: 0x13C
	public bool ignoreSlyWolf; //Field offset: 0x13D
	public bool ignoreReflector; //Field offset: 0x13E
	[Tooltip("Для всех видов оружия - совмещает три настройки выше и показывает эффект")]
	public bool IsBarrierAgression; //Field offset: 0x13F
	[SerializeField]
	[且丏且丘七丟丟上七]
	internal string BarrierAgressionVFX; //Field offset: 0x140
	[下丞东丗一丈丏业丈("Bazooka")]
	public bool bazooka; //Field offset: 0x148
	public bool raycastOnRocketFire; //Field offset: 0x149
	[SerializeField]
	private bool isMomentumProjectile; //Field offset: 0x14A
	public float bazookaDelay; //Field offset: 0x14C
	public int rocketNum; //Field offset: 0x150
	public float stepTimeInSeriaBazooka; //Field offset: 0x154
	public string bazookaExplosionName; //Field offset: 0x158
	public float bazookaExplosionRadius; //Field offset: 0x160
	public float bazookaExplosionRadiusSelf; //Field offset: 0x164
	public float bazookaImpulseRadius; //Field offset: 0x168
	public bool bazookaUseGunFlashDirection; //Field offset: 0x16C
	public bool isLightning; //Field offset: 0x16D
	public bool isGhost; //Field offset: 0x16E
	public bool isGhostAdaptive; //Field offset: 0x16F
	public bool grenadeLauncher; //Field offset: 0x170
	public int countInSeriaBazooka; //Field offset: 0x174
	public bool useAmmoForEachRocketInSeriaBazooka; //Field offset: 0x178
	public float impulseForce; //Field offset: 0x17C
	public float impulseForceSelf; //Field offset: 0x180
	public bool isDifferentffectsInSeria; //Field offset: 0x184
	public bool fanRocketShoot; //Field offset: 0x185
	public float fangAngle; //Field offset: 0x188
	public Int32[] bazookaRandomRockets; //Field offset: 0x190
	[且丏且丘七丟丟上七]
	public bool bazookaUltimateShoot; //Field offset: 0x198
	[下丞东丗一丈丏业丈("Melee")]
	public bool isMelee; //Field offset: 0x199
	public bool isMeleeSlasher; //Field offset: 0x19A
	public bool isSlasherCheckToWall; //Field offset: 0x19B
	public bool isMeleeGravitationForce; //Field offset: 0x19C
	public float meleeGravitationForceStrength; //Field offset: 0x1A0
	public float meleeGravitationForceDuration; //Field offset: 0x1A4
	public float radiusRoundMelee; //Field offset: 0x1A8
	[Tooltip("Сейчас работает только с 1900 и 1819 пушкой")]
	public float meleeWallThicknessThreshold; //Field offset: 0x1AC
	public float meleeAttackTimeModifier; //Field offset: 0x1B0
	public bool gradualExplosions; //Field offset: 0x1B4
	public bool isRoundMelee; //Field offset: 0x1B5
	public bool isPiercingMelee; //Field offset: 0x1B6
	public float distancePiercingMelee; //Field offset: 0x1B8
	public bool useAngleForRoundMelee; //Field offset: 0x1BC
	public int meleePunchesCount; //Field offset: 0x1C0
	public bool IsBackstab; //Field offset: 0x1C4
	[且丏且丘七丟丟上七]
	public float BackstabMultiplier; //Field offset: 0x1C8
	[下丞东丗一丈丏业丈("Bullet")]
	public int countShots; //Field offset: 0x1CC
	public 上丑丟丈东丆丐丟与 typeTracer; //Field offset: 0x1D0
	public bool bulletBreakout; //Field offset: 0x1D4
	public bool bulletExplode; //Field offset: 0x1D5
	public bool isShotGun; //Field offset: 0x1D6
	public bool bulletSuperBreakout; //Field offset: 0x1D7
	public 丄且丛下专丅丈业丆 typeHole; //Field offset: 0x1D8
	public float bulletDelay; //Field offset: 0x1DC
	public bool bulletDelayHideTracer; //Field offset: 0x1E0
	[且丏且丘七丟丟上七]
	public float shootDelay; //Field offset: 0x1E4
	[下丞东丗一丈丏业丈("Railgun")]
	public bool freezer; //Field offset: 0x1E8
	public int countReflectionRay; //Field offset: 0x1EC
	public bool railgun; //Field offset: 0x1F0
	public string railName; //Field offset: 0x1F8
	public bool railgunStopAtWall; //Field offset: 0x200
	[且丏且丘七丟丟上七]
	public bool useSpawnPointRotationOnFreezer; //Field offset: 0x201
	[下丞东丗一丈丏业丈("Charge")]
	public float superPunchLockAfterDashDuration; //Field offset: 0x204
	public bool useSuperPunchLockAfterDashDuration; //Field offset: 0x208
	public bool unlockSuperPunchIfChargeShot; //Field offset: 0x209
	public bool isCharging; //Field offset: 0x20A
	public bool useOneAmmoOnCHarge; //Field offset: 0x20B
	public bool isChargeOrbital; //Field offset: 0x20C
	public GameObject chargeEffect; //Field offset: 0x210
	public bool chargeLoop; //Field offset: 0x218
	public bool crossfadeChargeAnim; //Field offset: 0x219
	public float crossfadeSpeed; //Field offset: 0x21C
	public int chargeMax; //Field offset: 0x220
	public float chargeTime; //Field offset: 0x224
	public bool invisWhenCharged; //Field offset: 0x228
	public bool IsSlowdownCharge; //Field offset: 0x229
	public float SlowdownChargeCoeff; //Field offset: 0x22C
	public float SlowdownChargeTime; //Field offset: 0x230
	[Range(0.1, 1)]
	[Tooltip("Во сколько раз сужается прицел при полном заряде. 1 = без изменений.")]
	public float chargeCrosshairCoef; //Field offset: 0x234
	[Tooltip("Включает VFX вспышки прицела в момент завершения зарядки для этого оружия.")]
	public bool useChargeCompleteCrosshairVfx; //Field offset: 0x238
	[Tooltip("Включает VFX свечения прицела, пока оружие полностью заряжено, для этого оружия.")]
	public bool useChargedCrosshairVfx; //Field offset: 0x239
	[且丏且丘七丟丟上七]
	public float SlowdownChargeRadius; //Field offset: 0x23C
	[下丞东丗一丈丏业丈("Effects")]
	public bool isDamageHeal; //Field offset: 0x240
	public bool isDamageAndArmorHeal; //Field offset: 0x241
	public float damageHealMultiplier; //Field offset: 0x244
	public bool isGadgetDisabler; //Field offset: 0x248
	public float gadgetDisableTime; //Field offset: 0x24C
	public bool isPoisoning; //Field offset: 0x250
	[SerializeField]
	private int poisonCount; //Field offset: 0x254
	public float poisonDamageMultiplier; //Field offset: 0x258
	[SerializeField]
	private float poisonTime; //Field offset: 0x25C
	[SerializeField]
	internal 丁不丕三丈下上丏丒 poisonType; //Field offset: 0x260
	[SerializeField]
	internal string customEffectName; //Field offset: 0x268
	[SerializeField]
	internal bool isIgnoreIgnoreDamage; //Field offset: 0x270
	public bool healer; //Field offset: 0x271
	public bool jumpDisabler; //Field offset: 0x272
	public float jumpDisableTime; //Field offset: 0x274
	public bool isCursing; //Field offset: 0x278
	public float curseTime; //Field offset: 0x27C
	public float curseDamageMultiplier; //Field offset: 0x280
	public int curseMarkId; //Field offset: 0x284
	public bool isSlowdown; //Field offset: 0x288
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0x28C
	public float slowdownTime; //Field offset: 0x290
	public bool isSlowdownStack; //Field offset: 0x294
	public int maxStack; //Field offset: 0x298
	public bool isStun; //Field offset: 0x29C
	public float stunCoeff; //Field offset: 0x2A0
	public float stunTime; //Field offset: 0x2A4
	public float stunRadius; //Field offset: 0x2A8
	public bool isStunResist; //Field offset: 0x2AC
	public int stunResistCoef; //Field offset: 0x2B0
	public bool fireImmunity; //Field offset: 0x2B4
	public bool bleedingImmunity; //Field offset: 0x2B5
	public bool toxicImmunity; //Field offset: 0x2B6
	[Range(0, 1)]
	[Tooltip("SoundFXVolume percent volume")]
	public float percentHitSoundsVolume; //Field offset: 0x2B8
	[Header("Enemy Marker Effect")]
	public bool enemyMarker; //Field offset: 0x2BC
	public bool enemyMarkerWhenAiming; //Field offset: 0x2BD
	public bool enemyMarkerWhenShot; //Field offset: 0x2BE
	public float enemyMarketChargeTime; //Field offset: 0x2C0
	public float enemyMarkerAngle; //Field offset: 0x2C4
	public float enemyMarkerTriangleCathetLength; //Field offset: 0x2C8
	public int enemyMarkId; //Field offset: 0x2CC
	[Header("Head Magnifier Effect")]
	public bool isHeadMagnifier; //Field offset: 0x2D0
	public float headMagnifierTime; //Field offset: 0x2D4
	[Header("Blind Effect")]
	public bool isBlindEffect; //Field offset: 0x2D8
	[SerializeField]
	internal 丙不丄丗丐丗东与三 blindEffect; //Field offset: 0x2DC
	public float isBlindEffectTime; //Field offset: 0x2E0
	[Header("Heal Effect")]
	public bool isCustomHealEffect; //Field offset: 0x2E4
	[SerializeField]
	internal 丙不丄丗丐丗东与三 customHealEffect; //Field offset: 0x2E8
	[Header("Charm Effect")]
	public bool isCharm; //Field offset: 0x2EC
	public float charmTime; //Field offset: 0x2F0
	public float charmMultiplier; //Field offset: 0x2F4
	[Header("Weakness Effect")]
	public bool isWeaknessEffect; //Field offset: 0x2F8
	public float weaknessEffectTime; //Field offset: 0x2FC
	public float weaknessMultiplier; //Field offset: 0x300
	[Header("Increased Headshot damage")]
	public bool isHeadshotDamageIncreased; //Field offset: 0x304
	public float increasedHeadshotDamageMultiplier; //Field offset: 0x308
	[Header("Reduced Headshot damage")]
	public bool isReducedHeadshotDamage; //Field offset: 0x30C
	public float reducedHeadshotDamageMultiplier; //Field offset: 0x310
	[Header("Berserk")]
	public bool IsBerserk; //Field offset: 0x314
	public float BerserkMultiplier; //Field offset: 0x318
	[Header("Boost Damage In Speed")]
	public bool IsBoostDamageInSpeed; //Field offset: 0x31C
	public float BoostDamageInSpeedMultiplier; //Field offset: 0x320
	public float MinSpeed; //Field offset: 0x324
	public float MaxSpeed; //Field offset: 0x328
	[Header("Instant reload")]
	public bool IsInstantReload; //Field offset: 0x32C
	[SerializeField]
	[且丏且丘七丟丟上七]
	private int _numShotsForInstantReload; //Field offset: 0x330
	[下丞东丗一丈丏业丈("DamageBoostBuff")]
	public bool teammateDamageBoostBuff; //Field offset: 0x334
	public float teammateDamageBoostRadius; //Field offset: 0x338
	public float teammateDamageBoostMultiplier; //Field offset: 0x33C
	public float teammateDamageBoostZoneTime; //Field offset: 0x340
	[且丏且丘七丟丟上七]
	public float teammateDamageBoostBuffTime; //Field offset: 0x344
	[下丞东丗一丈丏业丈("Dash")]
	public bool isDash; //Field offset: 0x348
	public float dashMaxImpulse; //Field offset: 0x34C
	public float dashDecaySpeed; //Field offset: 0x350
	[且丏且丘七丟丟上七]
	public float dashDeltaImpact; //Field offset: 0x354
	[下丞东丗一丈丏业丈("Harpoon")]
	public bool harpoon; //Field offset: 0x358
	public Transform harpoonStartPoint; //Field offset: 0x360
	public float harpoonImpulse; //Field offset: 0x368
	public float harpoonDeltaUp; //Field offset: 0x36C
	public float harpooneMaxImpulse; //Field offset: 0x370
	public float harpooneMinImpulse; //Field offset: 0x374
	public float harpoonDecaySpeed; //Field offset: 0x378
	public float harpoonMaxDelta; //Field offset: 0x37C
	public float harpoonMaxDistance; //Field offset: 0x380
	public float harpoonDeltaImpact; //Field offset: 0x384
	[且丏且丘七丟丟上七]
	public float harpoonMinDistance; //Field offset: 0x388
	[下丞东丗一丈丏业丈("Polymorph")]
	public bool polymorpher; //Field offset: 0x38C
	public float polymorphDuarationTime; //Field offset: 0x390
	public 业丟东丅丌丑丞丛下 polymorphType; //Field offset: 0x394
	[且丏且丘七丟丟上七]
	public float polymorphMaxHealth; //Field offset: 0x398
	[下丞东丗一丈丏业丈("Snow Storm")]
	public bool snowStorm; //Field offset: 0x39C
	public float snowStormBonusMultiplier; //Field offset: 0x3A0
	public float snowStormBonusRange; //Field offset: 0x3A4
	[Tooltip("true = сфера (360°), false = конус")]
	public bool snowStormSphericalAOE; //Field offset: 0x3A8
	[Tooltip("Полуугол конуса. 0 = MeleeAngle. Только для конуса")]
	public float snowStormConeAngle; //Field offset: 0x3AC
	[Tooltip("Бьёт сквозь стены (без проверки видимости)")]
	public bool snowStormPenetratesWalls; //Field offset: 0x3B0
	[Tooltip("Время притягивания (0 = отключить)")]
	[且丏且丘七丟丟上七]
	public float snowStormAttractDuration; //Field offset: 0x3B4
	[下丞东丗一丈丏业丈("Armory preview")]
	public string armoryPreviewName; //Field offset: 0x3B8
	[且丏且丘七丟丟上七]
	public bool useTextureSkinForArmoryPreview; //Field offset: 0x3C0
	[下丞东丗一丈丏业丈("Damage Reflection")]
	public bool isDamageReflection; //Field offset: 0x3C1
	public bool isDamageAbsorption; //Field offset: 0x3C2
	[Range(0, 1)]
	[且丏且丘七丟丟上七]
	public float damageReflectionValue; //Field offset: 0x3C4
	[下丞东丗一丈丏业丈("Can affect allies")]
	[且丏且丘七丟丟上七]
	public bool canAffectAllies; //Field offset: 0x3C8
	[下丞东丗一丈丏业丈("Shield Put Buff")]
	public bool isShielder; //Field offset: 0x3C9
	public int shieldPrefabID; //Field offset: 0x3CC
	public 丝世丐丑丈丌业丗丐 shieldEffectType; //Field offset: 0x3D0
	public float shieldPutValue; //Field offset: 0x3D4
	[且丏且丘七丟丟上七]
	public float shieldDuration; //Field offset: 0x3D8
	[下丞东丗一丈丏业丈("Killed target explode")]
	public bool isKilledTargetExplode; //Field offset: 0x3DC
	public float killedTargetExplosionRadiusDamage; //Field offset: 0x3E0
	public float killedTargetExplosionRadiusDamageSelf; //Field offset: 0x3E4
	public float killedTargetExplosionDamageMultiplier; //Field offset: 0x3E8
	[且丏且丘七丟丟上七]
	public string explosionNameForKilledTarget; //Field offset: 0x3F0
	[下丞东丗一丈丏业丈("Coin Drop")]
	public bool isCoinDrop; //Field offset: 0x3F8
	[且丏且丘七丟丟上七]
	public float coinDropChance; //Field offset: 0x3FC
	[下丞东丗一丈丏业丈("Ammo Restore")]
	public bool ammoRestoreShootTemplate; //Field offset: 0x400
	[Range(0, 1)]
	public float ammoRestorePercent; //Field offset: 0x404
	public bool isAmmoRestore; //Field offset: 0x408
	public int ammoRestoreNumber; //Field offset: 0x40C
	[且丏且丘七丟丟上七]
	public float ammoRestoreTime; //Field offset: 0x410
	[下丞东丗一丈丏业丈("Flamethrower")]
	public bool flamethrower; //Field offset: 0x414
	public bool isSimpleFlamethrower; //Field offset: 0x415
	internal float 丌丒丞上且丟世丈丐; //Field offset: 0x418
	public bool dotFlamethrower; //Field offset: 0x41C
	public float dotTimeFlamethrower; //Field offset: 0x420
	public bool dotFlameTimeIsDependedOnChargeTime; //Field offset: 0x424
	public bool dotFlameDamageIsDependedOnChargeTime; //Field offset: 0x425
	public GameObject flamethrowerHitParticleExample; //Field offset: 0x428
	public bool throughEnemiesFlamethrower; //Field offset: 0x430
	public bool IsFlamethrowerLightning; //Field offset: 0x431
	public float FlamethrowerLightningRadius; //Field offset: 0x434
	public uint CountJumpFlamethrowerLightning; //Field offset: 0x438
	public Single[] FlamethrowerLightningDamageMultipliers; //Field offset: 0x440
	[且丏且丘七丟丟上七]
	public float FlamethrowerLightningJumpInterval; //Field offset: 0x448
	[下丞东丗一丈丏业丈("Frost Sword")]
	public bool isFrostSword; //Field offset: 0x44C
	public float frostDamageMultiplier; //Field offset: 0x450
	public float frostRadius; //Field offset: 0x454
	public bool isFrostSwordUseAngle; //Field offset: 0x458
	public float frostSwordAngle; //Field offset: 0x45C
	[且丏且丘七丟丟上七]
	public float frostSwordnTime; //Field offset: 0x460
	[下丞东丗一丈丏业丈("Invisible")]
	public bool isInvisibleReload; //Field offset: 0x464
	public bool isInvisibleAfterKill; //Field offset: 0x465
	public float invisibleAfterKillTime; //Field offset: 0x468
	public bool firstKillCritical; //Field offset: 0x46C
	public bool isInvisibleAfterRespawn; //Field offset: 0x46D
	public float invisibleAfterRespawnTime; //Field offset: 0x470
	[SerializeField]
	[且丏且丘七丟丟上七]
	internal 丁丏丒丞丗丈丘丑世 invisibleParticlesType; //Field offset: 0x474
	[下丞东丗一丈丏业丈("Buff Points")]
	public bool isBuffPoints; //Field offset: 0x478
	public float buffPointsRevenge; //Field offset: 0x47C
	public bool buffPointsRevengeDesigner; //Field offset: 0x480
	public float buffBonusPointsForKill; //Field offset: 0x484
	public bool buffPointsKillDesigner; //Field offset: 0x488
	public float buffBonusPointsForAssist; //Field offset: 0x48C
	public bool buffPointsAssistDesigner; //Field offset: 0x490
	[且丏且丘七丟丟上七]
	public float buffPointsOther; //Field offset: 0x494
	[下丞东丗一丈丏业丈("ShotgunV2")]
	public float shotgunMinDamageCoef; //Field offset: 0x498
	public float shotgunOverDamageDistance; //Field offset: 0x49C
	[且丏且丘七丟丟上七]
	public float shotgunOverDamageCoef; //Field offset: 0x4A0
	[下丞东丗一丈丏业丈("Sectors AOE")]
	public bool isSectorsAOE; //Field offset: 0x4A4
	public float sectorsAOEAngleFront; //Field offset: 0x4A8
	public float sectorsAOEAngleBack; //Field offset: 0x4AC
	public float sectorsAOEDamageMultiplierFront; //Field offset: 0x4B0
	public float sectorsAOEDamageMultiplierSide; //Field offset: 0x4B4
	public float sectorsAOEDamageMultiplierBack; //Field offset: 0x4B8
	[且丏且丘七丟丟上七]
	public float sectorsAOERadiusSectorsAoE; //Field offset: 0x4BC
	[下丞东丗一丈丏业丈("Portal gun")]
	public bool portalGun; //Field offset: 0x4C0
	public bool isPortalExplosion; //Field offset: 0x4C1
	[SerializeField]
	[Tooltip("если тру, то не используем градиент портала, а используем цвет из префаба портала")]
	internal bool _notUsePortalGunGradient; //Field offset: 0x4C2
	public Gradient portalGunGradient; //Field offset: 0x4C8
	[SerializeField]
	[且丏且丘七丟丟上七]
	internal 丄一丅且世丅丞丙七 portalType; //Field offset: 0x4D0
	[下丞东丗一丈丏业丈("Armor regeneration")]
	public bool isArmorRegeneration; //Field offset: 0x4D4
	public float armorRegenerationPercent; //Field offset: 0x4D8
	[且丏且丘七丟丟上七]
	public float armorRegenerationTime; //Field offset: 0x4DC
	[下丞东丗一丈丏业丈("Ammo Steal")]
	public bool isAmmoSteal; //Field offset: 0x4E0
	[且丏且丘七丟丟上七]
	public float ammoStealPercent; //Field offset: 0x4E4
	[下丞东丗一丈丏业丈("IsZoom")]
	public float zoomDamageMultiplier; //Field offset: 0x4E8
	public float shootDistanceIfZoom; //Field offset: 0x4EC
	[且丏且丘七丟丟上七]
	public 万世丞丐丒丛世丙不[] ifIsZoom; //Field offset: 0x4F0
	[下丞东丗一丈丏业丈("IsFullCharged")]
	public 丞丒上上不丕丗丕丘[] ifIncompleteCharged; //Field offset: 0x4F8
	[且丏且丘七丟丟上七]
	public 丞丒上上不丕丗丕丘[] ifFullCharged; //Field offset: 0x500
	[下丞东丗一丈丏业丈("Increased Damage From Kill")]
	public bool isIncreasedDamageFromKill; //Field offset: 0x508
	public float damageMultiplier; //Field offset: 0x50C
	[且丏且丘七丟丟上七]
	public int maxStackIncreasedDamage; //Field offset: 0x510
	[下丞东丗一丈丏业丈("Increased Damage From Headshot")]
	public bool isIncreasedDamageFromHeadShot; //Field offset: 0x514
	public float damageMultiplierAfterHeadshot; //Field offset: 0x518
	[且丏且丘七丟丟上七]
	public int maxStackIncreasedDamageAfterHeadshot; //Field offset: 0x51C
	[下丞东丗一丈丏业丈("ElectricShock")]
	public bool isElectricShock; //Field offset: 0x520
	[Range(0, 1)]
	public float electricShockCoeff; //Field offset: 0x524
	[且丏且丘七丟丟上七]
	public float electricShockTime; //Field offset: 0x528
	[下丞东丗一丈丏业丈("Fast After Kill")]
	public bool isFastAfterKill; //Field offset: 0x52C
	public float fastMultiplier; //Field offset: 0x530
	public int maxStackAfterKill; //Field offset: 0x534
	[且丏且丘七丟丟上七]
	public float timeFastAfterKill; //Field offset: 0x538
	[下丞东丗一丈丏业丈("Critical Setting")]
	public bool isCriticalHitAfterReload; //Field offset: 0x53C
	public float criticalHitAfterReloadChance; //Field offset: 0x540
	[且丏且丘七丟丟上七]
	public float criticalHitAfterReloadCoef; //Field offset: 0x544
	[下丞东丗一丈丏业丈("Overlay Setting")]
	public GameObject overlayHatEndMask; //Field offset: 0x548
	[且丏且丘七丟丟上七]
	public GameObject cameraSfxPrefab; //Field offset: 0x550
	[下丞东丗一丈丏业丈("Optical Damage")]
	public bool isOpticalDamage; //Field offset: 0x558
	[且丏且丘七丟丟上七]
	public bool isOpticalChainDamage; //Field offset: 0x559
	[下丞东丗一丈丏业丈("GadgetBlockerArea")]
	public bool isGadgetBlockerArea; //Field offset: 0x55A
	public float areaGadgetBlockRadius; //Field offset: 0x55C
	public float areaGadgetBlockTickIntervalDelay; //Field offset: 0x560
	public float areaGadgetBlockEffectDuration; //Field offset: 0x564
	[且丏且丘七丟丟上七]
	public bool areaGadgetBlockCheckWall; //Field offset: 0x568
	[下丞东丗一丈丏业丈("Other")]
	public bool loseFlagWhenShoot; //Field offset: 0x569
	public bool isUnlimitedAmmo; //Field offset: 0x56A
	public bool hideLastBulletsUI; //Field offset: 0x56B
	public bool isShotMelee; //Field offset: 0x56C
	public bool isLeftArmForThrowGrenade; //Field offset: 0x56D
	public float DelayTimer; //Field offset: 0x570
	public bool isMeleeShotAndReloaded; //Field offset: 0x574
	public bool isSpleef; //Field offset: 0x575
	public bool seriesShoot; //Field offset: 0x576
	public bool isBurstShooting; //Field offset: 0x577
	public bool isDamageFromDamageCollider; //Field offset: 0x578
	public bool isDaterWeapon; //Field offset: 0x579
	public bool isDoubleShot; //Field offset: 0x57A
	public bool isDoubleSyncShot; //Field offset: 0x57B
	public bool isCameraInCenter; //Field offset: 0x57C
	public bool disableCameraCentering; //Field offset: 0x57D
	public bool isExoskelet; //Field offset: 0x57E
	public bool isGrenadeWeapon; //Field offset: 0x57F
	public bool isLoopShoot; //Field offset: 0x580
	public bool isLoopShootSound; //Field offset: 0x581
	public bool isDoubleJump; //Field offset: 0x582
	public bool isMechWeapon; //Field offset: 0x583
	public int criticalHitChance; //Field offset: 0x584
	public float criticalHitCoef; //Field offset: 0x588
	public bool shocker; //Field offset: 0x58C
	public float shockerDamageMultiplier; //Field offset: 0x590
	public float shockerRange; //Field offset: 0x594
	public bool isDoubleShoot2Rockets; //Field offset: 0x598
	public bool isAnimReloadAfterShoot; //Field offset: 0x599
	[Tooltip("Нужно ли продолжать проигрывать звук shoot если меняем оружие в этот момент (например гранаты: бросок, смена оружия, звук остановим если не стоит галочка)")]
	public bool isContinueSoundAfterChangeWeapon; //Field offset: 0x59A
	[HideInInspector]
	[SerializeField]
	internal string profileAnimationPath; //Field offset: 0x5A0
	public string groundEffectName; //Field offset: 0x5A8
	[且丏且丘七丟丟上七]
	public bool useOnGroundEffectWithoutParent; //Field offset: 0x5B0
	[下丞东丗一丈丏业丈("Weapon is not from config")]
	public bool weaponIsNotFromConfig; //Field offset: 0x5B1
	[且丏且丘七丟丟上七]
	public float lengthShootFromPrefab; //Field offset: 0x5B4
	[下丞东丗一丈丏业丈("Battle royale settings")]
	public Vector3 bonusLocalPosition; //Field offset: 0x5B8
	[且丏且丘七丟丟上七]
	public Vector3 bonusLocalScale; //Field offset: 0x5C4
	public List<丑不七丐万三业七丟> InShopEffects; //Field offset: 0x5D0
	public List<EffectSound> EffectSounds; //Field offset: 0x5D8
	[Header("Auto targeting")]
	public bool IsActiveAim; //Field offset: 0x5E0
	private float 丈丘世且东丗三丘与; //Field offset: 0x5E4
	private BearInnerWeaponPars 丕丒与丘丄与三丛东; //Field offset: 0x5E8
	private float 丕丅丒丗万丂专丙丁; //Field offset: 0x5F0
	private float 丆丅专上不丒世丛丈; //Field offset: 0x5F4
	private float 下且丕丂丂丝上丛丑; //Field offset: 0x5F8
	[SerializeField]
	private InnerWeaponPars _innerWeaponPars; //Field offset: 0x600
	private SkinnedMeshRenderer[] 不东丒不丅丌丙万丝; //Field offset: 0x608
	private Player_move_c 丒丁丆万丌丑世丂丝; //Field offset: 0x610
	private FirstPersonControlSharp 且丁丕丏三丁丂且七; //Field offset: 0x618
	[SerializeField]
	private bool forcedHideArmorArms; //Field offset: 0x620
	[CompilerGenerated]
	private MinigunController <丟丌丗丗与东丅且一>k__BackingField; //Field offset: 0x628
	[CompilerGenerated]
	private GunBonesRotatorController <世且丒丅丑专丅丄丂>k__BackingField; //Field offset: 0x630
	[Header("Пушки, которые встроены внутрь рук, вроде рук-базук(Нужна регенерация)")]
	[SerializeField]
	private bool isWeaponInsideHands; //Field offset: 0x638
	[Header("Для перчаток и прочего чтобы аватар не вылазил из пушки")]
	[SerializeField]
	internal bool useLowAvatarArms; //Field offset: 0x639
	private WeaponReloadEffect[] 丂丒下丒丞东丁丒丈; //Field offset: 0x640
	[CompilerGenerated]
	private readonly List<WeaponDeathEffect> <三丝丟丟丑丁丂丅丕>k__BackingField; //Field offset: 0x648
	[SerializeField]
	private WeaponSecondTimeFireAction _secondTimeFireAction; //Field offset: 0x650
	[SerializeField]
	private WeaponChargeShield _chargeShield; //Field offset: 0x658
	[SerializeField]
	private WeaponSkinChanger skinChanger; //Field offset: 0x660
	[SerializeField]
	public WeaponUltimateAbility weaponUltimate; //Field offset: 0x668
	[CompilerGenerated]
	private bool <丙丝丑下丟丏丏丐上>k__BackingField; //Field offset: 0x670
	[Header("Shop")]
	public string ShopId; //Field offset: 0x678
	public Vector3 positionShop; //Field offset: 0x680
	public Vector3 rotationShop; //Field offset: 0x68C
	public float scaleShop; //Field offset: 0x698
	private AnimationState 丑世丁丈丒三世丒七; //Field offset: 0x6A0
	public int armorPercent; //Field offset: 0x6A8
	internal 下丒丘丒七丗不专与 东丅丛丆丛七丒丞丌; //Field offset: 0x6B0
	internal float 丏丛丏丝丞丕丆丈三; //Field offset: 0x6B8
	public bool healingArea; //Field offset: 0x6BC
	public bool healingHimSelf; //Field offset: 0x6BD
	[SerializeField]
	internal float radiusHealing; //Field offset: 0x6C0
	private Nullable<Single> 丞丝丘丒三丈上不丆; //Field offset: 0x6C4
	[SerializeField]
	internal bool regenArmorArea; //Field offset: 0x6CC
	[SerializeField]
	internal bool regenArmorHimSelf; //Field offset: 0x6CD
	[SerializeField]
	internal float regenArmorRadius; //Field offset: 0x6D0
	private Nullable<Single> 丌三上万丐丒丈丒丈; //Field offset: 0x6D4
	private bool 丆丞丌东丕丁专业七; //Field offset: 0x6DC
	private GameObject 丏丈丟万丗丟一丝业; //Field offset: 0x6E0
	public bool Blik; //Field offset: 0x6E8
	private List<GameObject> 丘万丁丌专丐且下且; //Field offset: 0x6F0
	public bool campaignOnly; //Field offset: 0x6F8
	public bool CanBuy; //Field offset: 0x6F9
	public int countShootInBurst; //Field offset: 0x6FC
	internal float 不丑丗丗丈丐丛三丁; //Field offset: 0x700
	public Single[] damageByTier; //Field offset: 0x708
	public Vector2 damageRange; //Field offset: 0x710
	public DamageWeaponCollider damageWeaponCollider; //Field offset: 0x718
	public string daterMessage; //Field offset: 0x720
	public Single[] dpses; //Field offset: 0x728
	public float ragdollImpulse; //Field offset: 0x730
	public bool DPSRememberWhenGet; //Field offset: 0x734
	public int fireRateShop; //Field offset: 0x738
	public float grenadeThrowTime; //Field offset: 0x73C
	public float grenadeUseTime; //Field offset: 0x740
	public List<BulletSpawnPoint> bulletSpawnPoints; //Field offset: 0x748
	public Vector3 gunPosition; //Field offset: 0x750
	public int inAppExtensionModifier; //Field offset: 0x75C
	[Header("DESIGNER (used for code generation)")]
	public bool IsRoyaleWeapon; //Field offset: 0x760
	public float loudnessScale; //Field offset: 0x764
	public GameObject MechAnimationObject; //Field offset: 0x768
	public GameObject[] noFillObjects; //Field offset: 0x770
	public int Probability; //Field offset: 0x778
	public float protectionEffectValue; //Field offset: 0x77C
	public ItemRarity rarity; //Field offset: 0x780
	public int scopeNum; //Field offset: 0x784
	public String[] scopesByAspectRatio; //Field offset: 0x788
	public 丛丛丅丄丄上丅丏世 specialEffect; //Field offset: 0x790
	public float speedModifier; //Field offset: 0x794
	public string StorageId; //Field offset: 0x798
	public string Tag; //Field offset: 0x7A0
	public int tier; //Field offset: 0x7A8
	private float 丏丄丌丑丙世丄丈丑; //Field offset: 0x7AC
	private float 丆丗丙丕上丐且丁丞; //Field offset: 0x7B0
	public bool UseImagesFromFirstUpgrade; //Field offset: 0x7B4
	internal string 一丐丅世丑丑丙丞且; //Field offset: 0x7B8
	[Space(10)]
	public int zoomShop; //Field offset: 0x7C0
	public bool useLegacyIdleAnimation; //Field offset: 0x7C4
	public bool useLegacyWalkAnimation; //Field offset: 0x7C5
	public bool disableDirectionAnimation; //Field offset: 0x7C6
	private bool 七丅万丛丆丂丄不丗; //Field offset: 0x7C7
	public bool is3CatSpam; //Field offset: 0x7C8
	public bool for3CatSpam; //Field offset: 0x7C9
	private ItemRecord 下专与丐三丏丗丞一; //Field offset: 0x7D0
	private bool 丟七丘三三世丙世丘; //Field offset: 0x7D8
	private int 丒一世东上丙专丄丌; //Field offset: 0x7DC
	private int 专丞丛三丆丅丑且世; //Field offset: 0x7E0
	private Nullable<ItemRarity> 丆万丒东丘与丘丅丆; //Field offset: 0x7E4
	private float 丞丅丗世丅不丑丝丑; //Field offset: 0x7EC
	private float 丏丘丌丞丗丄丗不丝; //Field offset: 0x7F0
	private float 丅专万丕丒丒丈一丝; //Field offset: 0x7F4
	private Renderer[] 丂丄丘专丞丑丐业丕; //Field offset: 0x7F8
	private Animation 丘丈七丞东世业七不; //Field offset: 0x800
	[CompilerGenerated]
	private WeaponAnimParticleEffects <世丒下七东东丅东与>k__BackingField; //Field offset: 0x808
	private Transform 不丏丐丘丌丂不丞且; //Field offset: 0x810
	private string 丘丏丅丛上丑丁丏世; //Field offset: 0x818
	private 丌丆丕且丗丘丟丅丆 丙不丌业丟一丗丏丙; //Field offset: 0x820
	private float 丛丗丞上丐三不丈丈; //Field offset: 0x828
	private bool 丏丑丗丅丐丂丏丗丁; //Field offset: 0x82C
	private bool 一丅丆丙丟与丐丁万; //Field offset: 0x82D

	internal AudioClip 一上丗丑七且上业丌
	{
		internal get { } //Length: 287
	}

	internal float 丁七专丟业东世且丏
	{
		internal get { } //Length: 32
	}

	internal List<WeaponDeathEffect> 丁上丘万与丌丒万丟
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal GunBonesRotatorController 丁专丒丁丙丒丈丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal float 丁且丑不七三丟三与
	{
		internal get { } //Length: 162
	}

	internal float 丁丙丄丐与万丞丆下
	{
		internal get { } //Length: 162
	}

	internal bool 丁丙不丘丐丒上丛七
	{
		internal get { } //Length: 19
	}

	internal bool 丁业丏丁丗专丙丘丙
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool 丂丌丄丄丝不且东丝
	{
		 get { } //Length: 8
	}

	internal WeaponReloadEffect[] 丂丐丁七丐与丒专丙
	{
		internal get { } //Length: 8
	}

	internal bool 丂丘下不丟丗丈丏丄
	{
		internal get { } //Length: 8
	}

	internal bool 丂丛专一丘丞丟下丅
	{
		internal get { } //Length: 8
	}

	internal float 七丈丑丈上丟丒丂一
	{
		internal get { } //Length: 405
	}

	internal AudioClip 七丗丝丈丛丁丕与丆
	{
		internal get { } //Length: 143
	}

	internal bool 七丘丗七世丞与丕丅
	{
		internal get { } //Length: 178
	}

	internal float 七丛丈三业专丂丅丈
	{
		internal get { } //Length: 392
	}

	internal string 丄七七丒丌下丅东丞
	{
		internal get { } //Length: 144
	}

	internal bool 丄丄丐丘丛丁丗丄一
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Vector2 丄不丒丈丌丐丁丄三
	{
		internal get { } //Length: 944
	}

	internal AudioClip 丄丐丟丞丑丛且与业
	{
		internal get { } //Length: 287
	}

	public float 丄丗专东丏万万世丄
	{
		 get { } //Length: 189
	}

	private float 丄丘丁丘丞丂世且与
	{
		private get { } //Length: 816
	}

	private Renderer[] 丅丑丂丏丅业世且世
	{
		private get { } //Length: 99
	}

	private bool 丅东丈丝东丅丑丕不
	{
		private get { } //Length: 47
	}

	internal float 丆三上丟不丌丝丆丆
	{
		internal get { } //Length: 1410
	}

	internal Texture 丆世丈丗东下东丗丛
	{
		internal get { } //Length: 143
	}

	internal float 万丌上丗丈丁下丐丕
	{
		internal get { } //Length: 162
	}

	internal AudioClip 万专丛万丅丈丏三东
	{
		internal get { } //Length: 143
	}

	internal bool 万丕不上丘丅丏丏丂
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal float 万东且丕丑下丗丌丑
	{
		internal get { } //Length: 778
	}

	public bool 丈丂丐世一丌业丆丛
	{
		 get { } //Length: 8
	}

	public float 丈七且丘世三万丆丟
	{
		 get { } //Length: 165
	}

	public float 丈七业万丕丙丈三丈
	{
		 get { } //Length: 247
	}

	internal float 丈丅丂丌丙丐丛丕丆
	{
		internal get { } //Length: 949
	}

	private float 丈丆上丕丐与丆丕一
	{
		private get { } //Length: 680
	}

	internal float 丈世上丌丘东丞丑且
	{
		internal get { } //Length: 162
	}

	private float 丈世丗且上丗丟丏三
	{
		private get { } //Length: 162
	}

	private float 丈丝上丘东丐丆丏不
	{
		private get { } //Length: 173
	}

	private AudioClip 三上丆与东丐丈丘丛
	{
		private get { } //Length: 143
	}

	internal bool 三上丗丐丄一且丞丗
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private float 三丑丑丂丂三三丏丞
	{
		private get { } //Length: 175
	}

	internal bool 三世且丐且丈且业一
	{
		internal get { } //Length: 127
	}

	internal int 下丄世业丝三丅丞丌
	{
		internal get { } //Length: 311
	}

	internal Dictionary<Int32, Single> 丌丁丕七专丙丏丝丒
	{
		internal get { } //Length: 30
	}

	internal bool 丌丌一丅七世上丏丌
	{
		internal get { } //Length: 249
	}

	internal float 丌与丞七丕不丑丂丌
	{
		internal get { } //Length: 162
	}

	private float 丌世下世丝七丙丄丂
	{
		private get { } //Length: 79
	}

	internal Animation 丌丘丘东专世丅丌七
	{
		internal get { } //Length: 296
	}

	internal MinigunController 不一专丄不下丕三七
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal Transform 不丅万丌丒一三丛丒
	{
		internal get { } //Length: 143
	}

	internal float 不丐丅专下丄丝世丐
	{
		internal get { } //Length: 444
	}

	internal GameObject[] 不丗业丁三上丄丗丛
	{
		internal get { } //Length: 140
	}

	internal WeaponAnimParticleEffects 与丁丗且七万丕东下
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal float 与七丆业上丞丅丂丕
	{
		internal get { } //Length: 9
	}

	internal static String[] 与丄丑丄业专丘丒不
	{
		internal get { } //Length: 604
	}

	internal float 与丄且专世丕七七丞
	{
		internal get { } //Length: 686
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"icon", "name", "description"})]
	internal static Dictionary<丑不七丐万三业七丟, ValueTuple`3<String, String, String>> 丏世丘丌丘上丝丟业
	{
		internal get { } //Length: 78
	}

	internal bool 丏业丛丆丑下一丈且
	{
		internal get { } //Length: 171
	}

	public float 丏丟上业七丁丛上世
	{
		 get { } //Length: 162
	}

	internal bool 丐丐专丆丈专丈丙丒
	{
		internal get { } //Length: 232
	}

	internal ItemRecord 丐丟丁丞丑不世七丐
	{
		internal get { } //Length: 142
	}

	public int 丑万三丑丞丏一丅世
	{
		 get { } //Length: 35
	}

	internal AudioClip 丑丕丛下丐丛丄不丈
	{
		internal get { } //Length: 231
	}

	internal float 丑丛丏万万专丂丙七
	{
		internal get { } //Length: 176
	}

	private SkinnedMeshRenderer[] 丑丛丟丆丙七丘业三
	{
		private get { } //Length: 99
	}

	internal GameObject 丒丂丗丌丁丗丞且与
	{
		internal get { } //Length: 140
	}

	internal bool 丒丝丘下丆丝丙东东
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 专丈丙上上丙下丅丅
	{
		internal get { } //Length: 223
	}

	internal bool 专丗丒丑专丌丗一且
	{
		internal get { } //Length: 341
	}

	internal bool 专东丟丘东丁丛丑丟
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal AudioClip 丗丂万丅丕丌与一丗
	{
		internal get { } //Length: 143
	}

	internal bool 丗丄七丘丒丏丌不东
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int 丗丗丗丌业业丟丗丟
	{
		internal get { } //Length: 594
	}

	internal bool 且丂丙丈万七世丕上
	{
		internal get { } //Length: 97
	}

	internal string 且上丞与且丄丟丕丏
	{
		internal get { } //Length: 438
	}

	internal GameObject 且下丐下丛丛丘丂丛
	{
		internal get { } //Length: 180
	}

	private float 且丏丘三三丈丅丝丌
	{
		private get { } //Length: 289
	}

	internal AudioClip 丕三丆一丌东丝与且
	{
		internal get { } //Length: 287
	}

	internal Player_move_c 丕下世东业丒三丐世
	{
		internal get { } //Length: 439
	}

	internal AudioClip 丕丏丘三下且万丛丐
	{
		internal get { } //Length: 143
	}

	internal Transform[] 世丅上东丌丅丄丗不
	{
		internal get { } //Length: 140
	}

	private AudioClip 世丑丕丕与丛丗下丄
	{
		private get { } //Length: 287
	}

	internal bool 丘丆世三不一丞丝丗
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal AudioClip 丘万与丂丑丗丂丐丗
	{
		internal get { } //Length: 143
	}

	internal float 丘丞一丏三七丈下一
	{
		internal get { } //Length: 1233
	}

	internal WeaponChargeShield 丙丄丘七丆三丗业丂
	{
		internal get { } //Length: 8
	}

	internal GameObject 丙丌丐与专丁七丕丁
	{
		internal get { } //Length: 140
	}

	internal 丛丂丁丈专世丗丆丛 丛丂丁丈专世丗丆丛
	{
		internal get { } //Length: 194
	}

	internal float 丛丘丟三七丈万与丂
	{
		internal get { } //Length: 162
	}

	internal Transform 丛丝丟丕丁丒丂丑丅
	{
		internal get { } //Length: 143
	}

	internal AudioClip 东丈丟三丅丞丄业万
	{
		internal get { } //Length: 857
	}

	internal bool 东下不丏万业上丝丛
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private float 东丒丞丆业丗丅万丌
	{
		private get { } //Length: 278
	}

	public InnerWeaponPars 丝丁上丅丗丌丌丒丒
	{
		 get { } //Length: 153
	}

	internal Transform 丝上三丕专丒专丕丄
	{
		internal get { } //Length: 222
	}

	internal float 丝上与丘与丌丒丌丒
	{
		internal get { } //Length: 32
	}

	public float 丝丘丑丒丑丒丅丅万
	{
		 get { } //Length: 189
	}

	public int 丝丞与丒丕上丄丄丐
	{
		 get { } //Length: 263
	}

	internal AudioClip 丞丄丞万丒世上丁丙
	{
		internal get { } //Length: 143
	}

	internal WeaponSecondTimeFireAction 丞丒丗且不丌丛丂万
	{
		internal get { } //Length: 8
	}

	internal int 丞世丄丟下丂且丌下
	{
		internal get { } //Length: 144
	}

	internal AudioClip 丟丈丟与丌与丞下一
	{
		internal get { } //Length: 143
	}

	internal float 丟不且七丟世丙三上
	{
		internal get { } //Length: 162
	}

	private bool 丟专丌不丌丌丑上不
	{
		private get { } //Length: 186
	}

	private Vector2 丟丛丑丟不万上丞专
	{
		private get { } //Length: 174
	}

	private static WeaponSounds() { }

	public WeaponSounds() { }

	private void Awake() { }

	public void FlamethrowerThroughParticlesSetPositions(List<Vector3> 丕丂丄丐丙三万丕丙) { }

	public InnerWeaponPars get__innerPars() { }

	public int get_AmmoInClip() { }

	public float get_AutoAimDistance() { }

	public bool get_IsSectorsAOE() { }

	public bool get_IsWeaponInsideHands() { }

	public int get_PoisonCount() { }

	public float get_ShootDistanceBase() { }

	public float get_TeammateHealMultiplier() { }

	public float get_TeammateRegenArmorInRadiusMultiplier() { }

	public float get_ZoomFOV() { }

	public void HideFlamethrowerThroughParticles() { }

	private void LateUpdate() { }

	public bool NextHitCritAfterReloadCritical() { }

	public bool NextHitCritical() { }

	private void OnDestroy() { }

	public void OnValidate() { }

	public void SetArmRarity() { }

	public void SetNextHitCritAfterReloadCritical(bool 丛丟丆丅丆丞丟丗丁) { }

	public void SetNextHitCritical(bool 丛丟丆丅丆丞丟丗丁) { }

	private void Start() { }

	public void TrySetNextCritAfterReload() { }

	private void Update() { }

	[CompilerGenerated]
	private void 一丁丟丕且丁丘丄专(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal bool 一七丙丏丛丂丄专丞() { }

	internal float 一万丙一丕丅不三丘() { }

	internal Vector2 一丙丞丌丟丛丕丕丐() { }

	private void 一东专丁丏丌上三丟() { }

	internal Animation 一丞丅丄七且七丂丆() { }

	internal static WeaponSounds 丁丈与且专丄丐丑丁(string 丈专丘丄丈丛东丛丞) { }

	internal int 丁丏丒丒丗下丐丟丛() { }

	[CompilerGenerated]
	private void 丁丗丂专丂丝丅丌业(bool 丞丟丙丅下万丒丙七) { }

	internal bool 丁丝丛丐丑丄丂下专() { }

	[CompilerGenerated]
	internal bool 丂丁丁丄丐丟丌丆丅() { }

	internal GameObject 丂丅世七三下丕丛丑() { }

	internal bool 丂与丈万丁专与三丁() { }

	internal float 丂丐丈业丒万东丕丅() { }

	internal bool 丂丝丞专丞丘世丒丘() { }

	[CompilerGenerated]
	internal bool 七丁丑丌七上世三不() { }

	internal 丛丂丁丈专世丗丆丛 七丄丂丅丛丛丟世丆() { }

	[CompilerGenerated]
	private void 七万世丛丂东与世世(WeaponAnimParticleEffects 丞丟丙丅下万丒丙七) { }

	internal bool 七丌丆下丈丌丗上东() { }

	internal bool 七丌东下上丆丈专丛() { }

	internal static int 七且丅丛东丌专且丒(int 东三丑丗丟丟丑丘与) { }

	internal bool 七世且丑丛世业七丑() { }

	internal void 七丘丙丄丐且专丙东(bool 上东万丝专丌丂丒不) { }

	private float 丄丈丆丝丙丛丂丒不() { }

	internal AudioClip 丄丈业丐丏一下丞丝() { }

	internal string 丄上丞丌丙丒丙丕与() { }

	internal Texture 丄丌一上丈七且丑三() { }

	internal void 丄丘丅专丌三丞丒专(七丌丆一丒上一丏丕 丝丒丆丝丅一丐丞世) { }

	internal AudioClip 丅丅丅专丛与丑丌丅() { }

	internal float 丅丛三且上世丂丒丁() { }

	internal static String[] 丆一不且与丄丝丄世() { }

	internal float 丆七丘不专业万丌丗() { }

	[CompilerGenerated]
	internal bool 丆丆世专上丄三世业() { }

	internal AudioClip 丆丒丐丒丕丅丝东丈() { }

	private AudioClip 丆丗不丄丅业丒七丑() { }

	internal AudioClip 丆丕丌丕丒专专丂且() { }

	private float 丆丝丏三丄下丂丄丏() { }

	[CompilerGenerated]
	private void 万一且业丄丑丆丑丙(GunBonesRotatorController 丞丟丙丅下万丒丙七) { }

	internal AudioClip 万世下上丝丘丐丁丘() { }

	internal void 丈丕丅上丘世丗丏丄() { }

	private bool 丈丙三且丁丏丈丆丛() { }

	internal bool 丈丛丌专丂东丁丁丝() { }

	internal static void 丈丞三丅丑上专丆丑() { }

	private float 三丂丐一丄丘丑丐丁() { }

	[CompilerGenerated]
	private void 三万且与一丏三丈与(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 三不东业与业专丑万(bool 丞丟丙丅下万丒丙七) { }

	internal Player_move_c 三丙丌丂与丒三与东() { }

	internal void 三东业与丗下丒丄丏() { }

	internal bool 三丝丌三丞丒丏丕丝() { }

	internal List<GameObject> 三丟业且丝丐七丞丑() { }

	[CompilerGenerated]
	private void 上丄丟丐上丄与丈专(bool 丞丟丙丅下万丒丙七) { }

	internal bool 上丌丞业丙业丟万丆() { }

	private float 上丑丅专丞丌丕丈东() { }

	internal float 上丑丞丄丂丗下一丛() { }

	internal static bool 上丙丞且丏与丛专丟(int 且东万下上上与丐丄) { }

	internal float 上丞丏丏丆丈不丌七() { }

	[CompilerGenerated]
	private void 下丅丂一丄丞丌丘丁(bool 丞丟丙丅下万丒丙七) { }

	internal float 下专一丏专丄丙下世() { }

	internal static Dictionary<丑不七丐万三业七丟, ValueTuple`3<String, String, String>> 丌丐与丆丂丆丅丝下() { }

	internal Transform 丌且丅丗丞丝丂业上() { }

	internal GameObject[] 丌且不与丌丈不一丗() { }

	internal AudioClip 丌东不一丄丗丂三丅() { }

	internal WeaponChargeShield 不七且与七三丑三丌() { }

	internal float 不三丅丝丛丄丞丘七() { }

	internal float 不丘三丅丁丟三丄且() { }

	internal Transform 不丟丈世丒丟与世丏() { }

	[CompilerGenerated]
	internal GunBonesRotatorController 与下一丙一丏一不丒() { }

	internal float 与丘丅丅下丅一丂丝() { }

	private float 丏丈丞上丂丁丈丂七() { }

	internal void 丏三不丐丝丂业丘不() { }

	internal int 丏不专丏丗丟丘丁业() { }

	internal Transform[] 丏不丛且三且不丝丅() { }

	[CompilerGenerated]
	private void 丏丗丙丄三丐万丟丗(MinigunController 丞丟丙丅下万丒丙七) { }

	internal int 丏且丕丗专丅下七东() { }

	internal void 丐一下三万三丗丂丆() { }

	private Vector2 丐七丐丌七上下丙一() { }

	private GameObject 丐丆丈丅丄丄丙丟七(int 东三丑丗丟丟丑丘与) { }

	internal AudioClip 丐上丏世且不三三丆() { }

	internal AudioClip 丐业丙丕丑三万丁丆() { }

	internal GameObject 丑丑不丟不且三与丞() { }

	private bool 丑业一丑丄丐丁丞专() { }

	private void 丑丝丟丂丘丕一专丈() { }

	[CompilerGenerated]
	internal WeaponAnimParticleEffects 丒一不不一与一丁丑() { }

	internal bool 丒丈业丑世三丞丛丁(bool 丑世丝世丏丟丐一一) { }

	internal AudioClip 丒且丆丞丛丝丙上丒() { }

	internal float 丒丟丈上一且上专世() { }

	internal Dictionary<Int32, Single> 专丄下下丘万丐三丁() { }

	[CompilerGenerated]
	internal bool 专丆丄丘世上丘丝上() { }

	private float 专丒与丟丐世丆丘与() { }

	private AudioClip 丗丁一丅丅丗丞丙万() { }

	internal GameObject 丗丄丐丏丘三世丈丘() { }

	internal AudioClip 丗丄丐丗丒丄一丙丆() { }

	internal float 丗上与世东丒丘东与() { }

	[CompilerGenerated]
	private void 丗丕世丗丝丕不丕上(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal List<WeaponDeathEffect> 且丏且一丅丗丂丗丙() { }

	internal void 丕一业三万下丈丄丈() { }

	internal static void 丕丆丘丟上丈下丕丏(int 不丒下丕丑七丈丘下) { }

	internal ItemRecord 丕丈七丁丆万丒丁丌() { }

	internal WeaponDeathEffectCheatDeath 丕不业业业丏专丗丂() { }

	internal float 丕丐丘丐丄丏丌不不() { }

	internal float 丕丗业丈丈丛丆业丝() { }

	internal float 丕丕丈丐专丕丁丐丞() { }

	internal float 丕业上与一世丙一丕() { }

	internal float 丕丝万丙丈丘丞丏丈(float 上丕丂上万三世一万 = 1, float 丛丝丙丈丄一丘上丈 = 0, bool 专丌丌万丂世丕丕上 = false) { }

	internal float 丕丝丛丙丁下丒上丐() { }

	private Renderer[] 世丂七丒丄不丄丛三() { }

	internal bool 世丞东丙丁丐丗丐丌() { }

	[CompilerGenerated]
	internal bool 丘七下丘丈丟丘专丆() { }

	internal AudioClip 丘与业丕丌丑丑一丑() { }

	private float 丘丑东丐一丟丌丙三() { }

	internal bool 丘丕丌世丙丗丅丗业() { }

	internal string 丙一世丒丟且丁一丅() { }

	internal bool 丙丅下七丛且丕上丂() { }

	internal WeaponReloadEffect[] 丙不丒业七丆世专丏() { }

	[CompilerGenerated]
	internal bool 丙不世丝东一上上丘() { }

	internal void 丙丏丗丂丕丒丐不丄() { }

	[CompilerGenerated]
	internal bool 业丅丈专丏丄丗丄丄() { }

	internal float 业不且三丂与世专世() { }

	internal bool 业丒万万与丗丈一丞() { }

	internal float 丛丁丄丆丛丕且不丄() { }

	internal static void 丛丘东业万上丕丝丑(int 且东万下上上与丐丄) { }

	internal bool 丛丙丘丗万丙与丆丑() { }

	internal float 东丁丘丟丟丒七丐丙() { }

	internal bool 东丂东丑七丑丆丒丒() { }

	[CompilerGenerated]
	internal MinigunController 东丄丛丂丑上业丙上() { }

	[CompilerGenerated]
	internal bool 丝丈丞丌丕与丐三业() { }

	private float 丝专东丗丆丁专万丁() { }

	internal AudioClip 丝丕丈丏丆丅一丄丕() { }

	internal void 丞丆丐丐不丌丏丆与() { }

	internal WeaponSecondTimeFireAction 丞丌丐业丗丂三业丈() { }

	internal Transform 丞与丌丅三下业丙丁() { }

	[CompilerGenerated]
	private void 丞丝丁丐专与且丅丅(bool 丞丟丙丅下万丒丙七) { }

	private SkinnedMeshRenderer[] 丟丂七丒丘丛丅三三() { }

	internal bool 丟业世丑三丗丈丁东() { }

	[CompilerGenerated]
	private void 丟丛丒上丒一一丄七(bool 丞丟丙丅下万丒丙七) { }

	internal void 丟丝丄一丄且丅不丝(bool 专丙丏丒不三三三与) { }

}
