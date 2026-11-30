//Type is in global namespace

public sealed class WeaponSounds : PGBehaviour
{
	internal enum 丆七丞专丒下丟丅丛 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal enum 不上丗丞七丟丛万丄 : int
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

	internal enum 丏业丑丒丝丝丟与与 : int
	{
		Sheep = 0,
		Beetle = 1,
		Mutant = 2,
		Cube = 3,
		AncKnow = 4,
	}

	internal enum 丗三万丂丘丘东丟专 : int
	{
		Railgun = 0,
	}

	internal enum 世丝丏丝上东万不丅 : int
	{
		None = -1,
		PlayerShield = 0,
	}

	internal enum 丝专七丌丟丞丗世万 : int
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

	internal enum 丞丗丄丛七丘世世丕 : int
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

	internal enum 丟且丗丞丝丕丘丆世 : int
	{
		None = -1,
		Standart = 0,
	}

	internal enum 丟业丂不丗丁丁一丟 : int
	{
		HeadMagnifier = 0,
		Polymorpher = 1,
		Dash = 2,
		Harpoon = 3,
	}

	internal const string 上三丏丄业丙万丑丟; //Field offset: 0x0
	private const float 丄不丒丗丐三丌三丁; //Field offset: 0x0
	private const float 世丛丛专七七丘丆丙; //Field offset: 0x0
	internal static Dictionary<Int32, Int32> 世丆丟东丝丆丙丒且; //Field offset: 0x0
	internal static readonly string 丁丛丂一丈丆丌下丑; //Field offset: 0x8
	internal static readonly string 丒丗且丟丞丈丆专业; //Field offset: 0x10
	internal static readonly string 丂一下上丅丑丌丞丑; //Field offset: 0x18
	internal static readonly string 专丙一丘丟丐专七与; //Field offset: 0x20
	internal static readonly string 上丐丛丕一丁丐丒上; //Field offset: 0x28
	internal static readonly string 丌丝七丁丒丝丏丝丛; //Field offset: 0x30
	internal static readonly string 丛一丅丑丝丈丑丂丑; //Field offset: 0x38
	internal static readonly string 丛丝与丏丄丆与世丒; //Field offset: 0x40
	internal static readonly string 丐丂东丆丒丟丅上丒; //Field offset: 0x48
	internal static readonly string 专丁丙专东丆丆且一; //Field offset: 0x50
	internal static readonly string 且世丅一东丐三丑万; //Field offset: 0x58
	internal static readonly string 丘下丘丟丗三丅丗与; //Field offset: 0x60
	internal static readonly string 丒丒丈丒业丒丆丞丆; //Field offset: 0x68
	internal static readonly string 世与丝丆业下丌丗丁; //Field offset: 0x70
	internal static readonly string 丄丏世丌世丁一丁业; //Field offset: 0x78
	internal static readonly string 东丝七丁一丏不丑丐; //Field offset: 0x80
	internal static readonly string 与丂丗上丌丝丞丁丙; //Field offset: 0x88
	private static String[] 丕丛万丝丁丑丕下专; //Field offset: 0x90
	public static String[] alternativeNames; //Field offset: 0x98
	internal static Vector2 丐七丏丌且丗丏丙下; //Field offset: 0xA0
	internal static float 丅丆丐丕丁丘丏上世; //Field offset: 0xA8
	internal static bool 丆丂一专与上万且丝; //Field offset: 0xAC
	internal static bool 丑丑世丒丂三丛丘丏; //Field offset: 0xAD
	internal static bool 丟丛丟丑丅丈东丅丐; //Field offset: 0xAE
	internal static bool 丄世丞世丂丕下世与; //Field offset: 0xAF
	[CompilerGenerated]
	private bool <业丑下丐东丏东丐与>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <不丄丏丌丑丕与丟东>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <且丝丏丛丞业丒东丁>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private bool <且且三丕上丆不业丈>k__BackingField; //Field offset: 0x53
	[CompilerGenerated]
	private bool <丌丆万丟三丞与万丗>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <丒丈且丆丛丌与丈世>k__BackingField; //Field offset: 0x55
	[CompilerGenerated]
	private bool <丟万万丆且丏丑丘上>k__BackingField; //Field offset: 0x56
	[CompilerGenerated]
	private bool <一上上丝丞丐一丁丌>k__BackingField; //Field offset: 0x57
	private 丙世万世丐丅丆丞丗 丑不万丅丆丗业丆上; //Field offset: 0x58
	[Tooltip("Место нахождение оружия в нижнем баре игрока (раскладке)")]
	[不丏丈丂丘丌不丒三("Common")]
	public int categoryNabor; //Field offset: 0x60
	public Int32[] filterMap; //Field offset: 0x68
	public 丞丗丄丛七丘世世丕 typeDead; //Field offset: 0x70
	public int ammoInClip; //Field offset: 0x74
	public int InitialAmmo; //Field offset: 0x78
	public int maxAmmo; //Field offset: 0x7C
	public int ammoForBonusShotMelee; //Field offset: 0x80
	public int ammoFromBonus; //Field offset: 0x84
	public string localizeWeaponKey; //Field offset: 0x88
	public CustomInvisMaterialConfig[] CustomInvisShaderConfigs; //Field offset: 0x90
	[世万业丒丝丌丑一世]
	public string alternativeName; //Field offset: 0x98
	[不丏丈丂丘丌不丒三("EventAndClan")]
	public bool IsEvent; //Field offset: 0xA0
	public bool IsCraftFromSet; //Field offset: 0xA1
	public bool IsCraft; //Field offset: 0xA2
	[世万业丒丝丌丑一世]
	public bool IsClansCraft; //Field offset: 0xA3
	[不丏丈丂丘丌不丒三("Scatter")]
	public float tekKoof; //Field offset: 0xA4
	public float upKoofFire; //Field offset: 0xA8
	public float downKoofFirst; //Field offset: 0xAC
	public float downKoof; //Field offset: 0xB0
	internal float 不丁丗丐丂下业丆丄; //Field offset: 0xB4
	[SerializeField]
	private float timerForTekKoofVisual; //Field offset: 0xB8
	[SerializeField]
	private float timerForTekKoofVisualByFireRate; //Field offset: 0xBC
	public float timeForTekKoofVisual; //Field offset: 0xC0
	[SerializeField]
	private bool firstShotScatter; //Field offset: 0xC4
	internal float 丑丂丝丌东世丈专丁; //Field offset: 0xC8
	[SerializeField]
	private float moveScatterCoeff; //Field offset: 0xCC
	[SerializeField]
	private bool instantHorizontalMoveScatterCoeff; //Field offset: 0xD0
	[SerializeField]
	private bool instantVerticalMoveScatterCoeff; //Field offset: 0xD1
	[SerializeField]
	private bool scatterInversion; //Field offset: 0xD2
	[SerializeField]
	[世万业丒丝丌丑一世]
	private bool enableRocketScatter; //Field offset: 0xD3
	[Tooltip("Есть ли у этого оружия зум (прицел)")]
	[不丏丈丂丘丌不丒三("Zoom")]
	public bool isZooming; //Field offset: 0xD4
	public bool zoomXray; //Field offset: 0xD5
	[SerializeField]
	internal 丘业不丗丗丙且丂丄 xRayType; //Field offset: 0xD8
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
	[世万业丒丝丌丑一世]
	public float zoomSensitivityMultiplierOverride; //Field offset: 0x10C
	[FormerlySerializedAs("startZone")]
	[不丏丈丂丘丌不丒三("ZoomScatter")]
	public Vector2 startZoneZoom; //Field offset: 0x110
	[FormerlySerializedAs("maxKoof")]
	public float maxKoofZoom; //Field offset: 0x118
	[FormerlySerializedAs("upKoofFire")]
	public float upKoofFireZoom; //Field offset: 0x11C
	[FormerlySerializedAs("downKoofFirst")]
	public float downKoofFirstZoom; //Field offset: 0x120
	[FormerlySerializedAs("downKoof")]
	public float downKoofZoom; //Field offset: 0x124
	internal float 丝万丛丏业丗丒丕万; //Field offset: 0x128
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
	[世万业丒丝丌丑一世]
	public float recoilCoeffZoom; //Field offset: 0x138
	[不丏丈丂丘丌不丒三("Shields Penetration")]
	public bool ignoreBarrier; //Field offset: 0x13C
	public bool ignoreSlyWolf; //Field offset: 0x13D
	public bool ignoreReflector; //Field offset: 0x13E
	[Tooltip("Для всех видов оружия - совмещает три настройки выше и показывает эффект")]
	public bool IsBarrierAgression; //Field offset: 0x13F
	[SerializeField]
	[世万业丒丝丌丑一世]
	internal string BarrierAgressionVFX; //Field offset: 0x140
	[不丏丈丂丘丌不丒三("Bazooka")]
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
	[世万业丒丝丌丑一世]
	public bool bazookaUltimateShoot; //Field offset: 0x198
	[不丏丈丂丘丌不丒三("Melee")]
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
	[世万业丒丝丌丑一世]
	public float BackstabMultiplier; //Field offset: 0x1C8
	[不丏丈丂丘丌不丒三("Bullet")]
	public int countShots; //Field offset: 0x1CC
	public 丝专七丌丟丞丗世万 typeTracer; //Field offset: 0x1D0
	public bool bulletBreakout; //Field offset: 0x1D4
	public bool bulletExplode; //Field offset: 0x1D5
	public bool isShotGun; //Field offset: 0x1D6
	public bool bulletSuperBreakout; //Field offset: 0x1D7
	public 丟且丗丞丝丕丘丆世 typeHole; //Field offset: 0x1D8
	public float bulletDelay; //Field offset: 0x1DC
	public bool bulletDelayHideTracer; //Field offset: 0x1E0
	[世万业丒丝丌丑一世]
	public float shootDelay; //Field offset: 0x1E4
	[不丏丈丂丘丌不丒三("Railgun")]
	public bool freezer; //Field offset: 0x1E8
	public int countReflectionRay; //Field offset: 0x1EC
	public bool railgun; //Field offset: 0x1F0
	public string railName; //Field offset: 0x1F8
	public bool railgunStopAtWall; //Field offset: 0x200
	[世万业丒丝丌丑一世]
	public bool useSpawnPointRotationOnFreezer; //Field offset: 0x201
	[不丏丈丂丘丌不丒三("Charge")]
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
	[世万业丒丝丌丑一世]
	public float SlowdownChargeRadius; //Field offset: 0x23C
	[不丏丈丂丘丌不丒三("Effects")]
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
	internal 丒世丐丟丄且丝丙丛 poisonType; //Field offset: 0x260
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
	internal 丄与下丞下下丄丏丟 blindEffect; //Field offset: 0x2DC
	public float isBlindEffectTime; //Field offset: 0x2E0
	[Header("Heal Effect")]
	public bool isCustomHealEffect; //Field offset: 0x2E4
	[SerializeField]
	internal 丄与下丞下下丄丏丟 customHealEffect; //Field offset: 0x2E8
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
	[世万业丒丝丌丑一世]
	private int _numShotsForInstantReload; //Field offset: 0x330
	[不丏丈丂丘丌不丒三("DamageBoostBuff")]
	public bool teammateDamageBoostBuff; //Field offset: 0x334
	public float teammateDamageBoostRadius; //Field offset: 0x338
	public float teammateDamageBoostMultiplier; //Field offset: 0x33C
	public float teammateDamageBoostZoneTime; //Field offset: 0x340
	[世万业丒丝丌丑一世]
	public float teammateDamageBoostBuffTime; //Field offset: 0x344
	[不丏丈丂丘丌不丒三("Dash")]
	public bool isDash; //Field offset: 0x348
	public float dashMaxImpulse; //Field offset: 0x34C
	public float dashDecaySpeed; //Field offset: 0x350
	[世万业丒丝丌丑一世]
	public float dashDeltaImpact; //Field offset: 0x354
	[不丏丈丂丘丌不丒三("Harpoon")]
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
	[世万业丒丝丌丑一世]
	public float harpoonMinDistance; //Field offset: 0x388
	[不丏丈丂丘丌不丒三("Polymorph")]
	public bool polymorpher; //Field offset: 0x38C
	public float polymorphDuarationTime; //Field offset: 0x390
	public 丏业丑丒丝丝丟与与 polymorphType; //Field offset: 0x394
	[世万业丒丝丌丑一世]
	public float polymorphMaxHealth; //Field offset: 0x398
	[不丏丈丂丘丌不丒三("Snow Storm")]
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
	[世万业丒丝丌丑一世]
	public float snowStormAttractDuration; //Field offset: 0x3B4
	[不丏丈丂丘丌不丒三("Armory preview")]
	public string armoryPreviewName; //Field offset: 0x3B8
	[世万业丒丝丌丑一世]
	public bool useTextureSkinForArmoryPreview; //Field offset: 0x3C0
	[不丏丈丂丘丌不丒三("Damage Reflection")]
	public bool isDamageReflection; //Field offset: 0x3C1
	public bool isDamageAbsorption; //Field offset: 0x3C2
	[Range(0, 1)]
	[世万业丒丝丌丑一世]
	public float damageReflectionValue; //Field offset: 0x3C4
	[不丏丈丂丘丌不丒三("Can affect allies")]
	[世万业丒丝丌丑一世]
	public bool canAffectAllies; //Field offset: 0x3C8
	[不丏丈丂丘丌不丒三("Shield Put Buff")]
	public bool isShielder; //Field offset: 0x3C9
	public int shieldPrefabID; //Field offset: 0x3CC
	public 丛业丙丐与且万丒万 shieldEffectType; //Field offset: 0x3D0
	public float shieldPutValue; //Field offset: 0x3D4
	[世万业丒丝丌丑一世]
	public float shieldDuration; //Field offset: 0x3D8
	[不丏丈丂丘丌不丒三("Killed target explode")]
	public bool isKilledTargetExplode; //Field offset: 0x3DC
	public float killedTargetExplosionRadiusDamage; //Field offset: 0x3E0
	public float killedTargetExplosionRadiusDamageSelf; //Field offset: 0x3E4
	public float killedTargetExplosionDamageMultiplier; //Field offset: 0x3E8
	[世万业丒丝丌丑一世]
	public string explosionNameForKilledTarget; //Field offset: 0x3F0
	[不丏丈丂丘丌不丒三("Coin Drop")]
	public bool isCoinDrop; //Field offset: 0x3F8
	[世万业丒丝丌丑一世]
	public float coinDropChance; //Field offset: 0x3FC
	[不丏丈丂丘丌不丒三("Ammo Restore")]
	public bool ammoRestoreShootTemplate; //Field offset: 0x400
	[Range(0, 1)]
	public float ammoRestorePercent; //Field offset: 0x404
	public bool isAmmoRestore; //Field offset: 0x408
	public int ammoRestoreNumber; //Field offset: 0x40C
	[世万业丒丝丌丑一世]
	public float ammoRestoreTime; //Field offset: 0x410
	[不丏丈丂丘丌不丒三("Flamethrower")]
	public bool flamethrower; //Field offset: 0x414
	public bool isSimpleFlamethrower; //Field offset: 0x415
	internal float 万丞东一丅丈丝三丗; //Field offset: 0x418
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
	[世万业丒丝丌丑一世]
	public float FlamethrowerLightningJumpInterval; //Field offset: 0x448
	[不丏丈丂丘丌不丒三("Frost Sword")]
	public bool isFrostSword; //Field offset: 0x44C
	public float frostDamageMultiplier; //Field offset: 0x450
	public float frostRadius; //Field offset: 0x454
	public bool isFrostSwordUseAngle; //Field offset: 0x458
	public float frostSwordAngle; //Field offset: 0x45C
	[世万业丒丝丌丑一世]
	public float frostSwordnTime; //Field offset: 0x460
	[不丏丈丂丘丌不丒三("Invisible")]
	public bool isInvisibleReload; //Field offset: 0x464
	public bool isInvisibleAfterKill; //Field offset: 0x465
	public float invisibleAfterKillTime; //Field offset: 0x468
	public bool firstKillCritical; //Field offset: 0x46C
	public bool isInvisibleAfterRespawn; //Field offset: 0x46D
	public float invisibleAfterRespawnTime; //Field offset: 0x470
	[SerializeField]
	[世万业丒丝丌丑一世]
	internal 丘丄七且丗且丞丄丝 invisibleParticlesType; //Field offset: 0x474
	[不丏丈丂丘丌不丒三("Buff Points")]
	public bool isBuffPoints; //Field offset: 0x478
	public float buffPointsRevenge; //Field offset: 0x47C
	public bool buffPointsRevengeDesigner; //Field offset: 0x480
	public float buffBonusPointsForKill; //Field offset: 0x484
	public bool buffPointsKillDesigner; //Field offset: 0x488
	public float buffBonusPointsForAssist; //Field offset: 0x48C
	public bool buffPointsAssistDesigner; //Field offset: 0x490
	[世万业丒丝丌丑一世]
	public float buffPointsOther; //Field offset: 0x494
	[不丏丈丂丘丌不丒三("ShotgunV2")]
	public float shotgunMinDamageCoef; //Field offset: 0x498
	public float shotgunOverDamageDistance; //Field offset: 0x49C
	[世万业丒丝丌丑一世]
	public float shotgunOverDamageCoef; //Field offset: 0x4A0
	[不丏丈丂丘丌不丒三("Sectors AOE")]
	public bool isSectorsAOE; //Field offset: 0x4A4
	public float sectorsAOEAngleFront; //Field offset: 0x4A8
	public float sectorsAOEAngleBack; //Field offset: 0x4AC
	public float sectorsAOEDamageMultiplierFront; //Field offset: 0x4B0
	public float sectorsAOEDamageMultiplierSide; //Field offset: 0x4B4
	public float sectorsAOEDamageMultiplierBack; //Field offset: 0x4B8
	[世万业丒丝丌丑一世]
	public float sectorsAOERadiusSectorsAoE; //Field offset: 0x4BC
	[不丏丈丂丘丌不丒三("Portal gun")]
	public bool portalGun; //Field offset: 0x4C0
	public bool isPortalExplosion; //Field offset: 0x4C1
	[SerializeField]
	[Tooltip("если тру, то не используем градиент портала, а используем цвет из префаба портала")]
	internal bool _notUsePortalGunGradient; //Field offset: 0x4C2
	public Gradient portalGunGradient; //Field offset: 0x4C8
	[SerializeField]
	[世万业丒丝丌丑一世]
	internal 上丄丏世丅丗丞丆丞 portalType; //Field offset: 0x4D0
	[不丏丈丂丘丌不丒三("Armor regeneration")]
	public bool isArmorRegeneration; //Field offset: 0x4D4
	public float armorRegenerationPercent; //Field offset: 0x4D8
	[世万业丒丝丌丑一世]
	public float armorRegenerationTime; //Field offset: 0x4DC
	[不丏丈丂丘丌不丒三("Ammo Steal")]
	public bool isAmmoSteal; //Field offset: 0x4E0
	[世万业丒丝丌丑一世]
	public float ammoStealPercent; //Field offset: 0x4E4
	[不丏丈丂丘丌不丒三("IsZoom")]
	public float zoomDamageMultiplier; //Field offset: 0x4E8
	public float shootDistanceIfZoom; //Field offset: 0x4EC
	[世万业丒丝丌丑一世]
	public 丗三万丂丘丘东丟专[] ifIsZoom; //Field offset: 0x4F0
	[不丏丈丂丘丌不丒三("IsFullCharged")]
	public 丟业丂不丗丁丁一丟[] ifIncompleteCharged; //Field offset: 0x4F8
	[世万业丒丝丌丑一世]
	public 丟业丂不丗丁丁一丟[] ifFullCharged; //Field offset: 0x500
	[不丏丈丂丘丌不丒三("Increased Damage From Kill")]
	public bool isIncreasedDamageFromKill; //Field offset: 0x508
	public float damageMultiplier; //Field offset: 0x50C
	[世万业丒丝丌丑一世]
	public int maxStackIncreasedDamage; //Field offset: 0x510
	[不丏丈丂丘丌不丒三("Increased Damage From Headshot")]
	public bool isIncreasedDamageFromHeadShot; //Field offset: 0x514
	public float damageMultiplierAfterHeadshot; //Field offset: 0x518
	[世万业丒丝丌丑一世]
	public int maxStackIncreasedDamageAfterHeadshot; //Field offset: 0x51C
	[不丏丈丂丘丌不丒三("ElectricShock")]
	public bool isElectricShock; //Field offset: 0x520
	[Range(0, 1)]
	public float electricShockCoeff; //Field offset: 0x524
	[世万业丒丝丌丑一世]
	public float electricShockTime; //Field offset: 0x528
	[不丏丈丂丘丌不丒三("Fast After Kill")]
	public bool isFastAfterKill; //Field offset: 0x52C
	public float fastMultiplier; //Field offset: 0x530
	public int maxStackAfterKill; //Field offset: 0x534
	[世万业丒丝丌丑一世]
	public float timeFastAfterKill; //Field offset: 0x538
	[不丏丈丂丘丌不丒三("Critical Setting")]
	public bool isCriticalHitAfterReload; //Field offset: 0x53C
	public float criticalHitAfterReloadChance; //Field offset: 0x540
	[世万业丒丝丌丑一世]
	public float criticalHitAfterReloadCoef; //Field offset: 0x544
	[不丏丈丂丘丌不丒三("Overlay Setting")]
	public GameObject overlayHatEndMask; //Field offset: 0x548
	[世万业丒丝丌丑一世]
	public GameObject cameraSfxPrefab; //Field offset: 0x550
	[不丏丈丂丘丌不丒三("Optical Damage")]
	public bool isOpticalDamage; //Field offset: 0x558
	[世万业丒丝丌丑一世]
	public bool isOpticalChainDamage; //Field offset: 0x559
	[不丏丈丂丘丌不丒三("GadgetBlockerArea")]
	public bool isGadgetBlockerArea; //Field offset: 0x55A
	public float areaGadgetBlockRadius; //Field offset: 0x55C
	public float areaGadgetBlockTickIntervalDelay; //Field offset: 0x560
	public float areaGadgetBlockEffectDuration; //Field offset: 0x564
	[世万业丒丝丌丑一世]
	public bool areaGadgetBlockCheckWall; //Field offset: 0x568
	[不丏丈丂丘丌不丒三("Other")]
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
	[世万业丒丝丌丑一世]
	public bool useOnGroundEffectWithoutParent; //Field offset: 0x5B0
	[不丏丈丂丘丌不丒三("Weapon is not from config")]
	public bool weaponIsNotFromConfig; //Field offset: 0x5B1
	[世万业丒丝丌丑一世]
	public float lengthShootFromPrefab; //Field offset: 0x5B4
	[不丏丈丂丘丌不丒三("Battle royale settings")]
	public Vector3 bonusLocalPosition; //Field offset: 0x5B8
	[世万业丒丝丌丑一世]
	public Vector3 bonusLocalScale; //Field offset: 0x5C4
	public List<不上丗丞七丟丛万丄> InShopEffects; //Field offset: 0x5D0
	public List<EffectSound> EffectSounds; //Field offset: 0x5D8
	[Header("Auto targeting")]
	public bool IsActiveAim; //Field offset: 0x5E0
	private float 七丟丟且丙万丗且丆; //Field offset: 0x5E4
	private BearInnerWeaponPars 世专丏丐丞丄丑丙丂; //Field offset: 0x5E8
	private float 丘丘七丈上丁丅万丘; //Field offset: 0x5F0
	private float 丝丈丞丂丐丆且业丗; //Field offset: 0x5F4
	private float 丐与业丛七不丞丙丕; //Field offset: 0x5F8
	[SerializeField]
	private InnerWeaponPars _innerWeaponPars; //Field offset: 0x600
	private SkinnedMeshRenderer[] 一上丄丕丌三丏丝世; //Field offset: 0x608
	private Player_move_c 与万丙丛丗丙丆丌且; //Field offset: 0x610
	private FirstPersonControlSharp 丝一且万上丙丘丂不; //Field offset: 0x618
	[SerializeField]
	private bool forcedHideArmorArms; //Field offset: 0x620
	[CompilerGenerated]
	private MinigunController <丘一丘丌上丅三不丈>k__BackingField; //Field offset: 0x628
	[CompilerGenerated]
	private GunBonesRotatorController <丁丁丂丈丆丙丒世丟>k__BackingField; //Field offset: 0x630
	[Header("Пушки, которые встроены внутрь рук, вроде рук-базук(Нужна регенерация)")]
	[SerializeField]
	private bool isWeaponInsideHands; //Field offset: 0x638
	[Header("Для перчаток и прочего чтобы аватар не вылазил из пушки")]
	[SerializeField]
	internal bool useLowAvatarArms; //Field offset: 0x639
	private WeaponReloadEffect[] 东丌丕丆丑上专不丙; //Field offset: 0x640
	[CompilerGenerated]
	private readonly List<WeaponDeathEffect> <七世一丞与不上丛丅>k__BackingField; //Field offset: 0x648
	[SerializeField]
	private WeaponSecondTimeFireAction _secondTimeFireAction; //Field offset: 0x650
	[SerializeField]
	private WeaponChargeShield _chargeShield; //Field offset: 0x658
	[SerializeField]
	private WeaponSkinChanger skinChanger; //Field offset: 0x660
	[SerializeField]
	public WeaponUltimateAbility weaponUltimate; //Field offset: 0x668
	[CompilerGenerated]
	private bool <丆丟与丗且万专上丞>k__BackingField; //Field offset: 0x670
	[Header("Shop")]
	public string ShopId; //Field offset: 0x678
	public Vector3 positionShop; //Field offset: 0x680
	public Vector3 rotationShop; //Field offset: 0x68C
	public float scaleShop; //Field offset: 0x698
	private AnimationState 三丈丈东丝三丁丟且; //Field offset: 0x6A0
	public int armorPercent; //Field offset: 0x6A8
	internal 下丞世一不丆丞丘丗 丂丙丐丙丁东丛业丞; //Field offset: 0x6B0
	internal float 丘上丘丟万不不丐丌; //Field offset: 0x6B8
	public bool healingArea; //Field offset: 0x6BC
	public bool healingHimSelf; //Field offset: 0x6BD
	[SerializeField]
	internal float radiusHealing; //Field offset: 0x6C0
	private Nullable<Single> 万世丅丂丟丟东业丟; //Field offset: 0x6C4
	[SerializeField]
	internal bool regenArmorArea; //Field offset: 0x6CC
	[SerializeField]
	internal bool regenArmorHimSelf; //Field offset: 0x6CD
	[SerializeField]
	internal float regenArmorRadius; //Field offset: 0x6D0
	private Nullable<Single> 且丛丆与丛世世一丏; //Field offset: 0x6D4
	private bool 丐三丛丙世丄丈业丄; //Field offset: 0x6DC
	private GameObject 业丄三专丅丗丒业丟; //Field offset: 0x6E0
	public bool Blik; //Field offset: 0x6E8
	private List<GameObject> 丈丌丝丌万丙丟丄七; //Field offset: 0x6F0
	public bool campaignOnly; //Field offset: 0x6F8
	public bool CanBuy; //Field offset: 0x6F9
	public int countShootInBurst; //Field offset: 0x6FC
	internal float 下且下世丈不万业丏; //Field offset: 0x700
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
	public 世丝丏丝上东万不丅 specialEffect; //Field offset: 0x790
	public float speedModifier; //Field offset: 0x794
	public string StorageId; //Field offset: 0x798
	public string Tag; //Field offset: 0x7A0
	public int tier; //Field offset: 0x7A8
	private float 丑丙丆丅且丆丞丅且; //Field offset: 0x7AC
	private float 丑丅丛上丘专丁丕丒; //Field offset: 0x7B0
	public bool UseImagesFromFirstUpgrade; //Field offset: 0x7B4
	internal string 丄万上丆与丘且一丆; //Field offset: 0x7B8
	[Space(10)]
	public int zoomShop; //Field offset: 0x7C0
	public bool useLegacyIdleAnimation; //Field offset: 0x7C4
	public bool useLegacyWalkAnimation; //Field offset: 0x7C5
	public bool disableDirectionAnimation; //Field offset: 0x7C6
	private bool 与万丙专丂丆不三丅; //Field offset: 0x7C7
	public bool is3CatSpam; //Field offset: 0x7C8
	public bool for3CatSpam; //Field offset: 0x7C9
	private ItemRecord 丏丅一丙丌业丆丁丝; //Field offset: 0x7D0
	private bool 世丛且下专丘丅丟丞; //Field offset: 0x7D8
	private int 丆丕三丘丑丗丗丅丗; //Field offset: 0x7DC
	private int 且东丂丄丟丕万丈丕; //Field offset: 0x7E0
	private Nullable<ItemRarity> 丄丆丑丁业丗不世丒; //Field offset: 0x7E4
	private float 丅丕丙丘丘丟丑世丐; //Field offset: 0x7EC
	private float 丂七一丆三丄丕丕丞; //Field offset: 0x7F0
	private float 丞丛与世丅三丌业丏; //Field offset: 0x7F4
	private Renderer[] 丄丌七丘丟丄丅三万; //Field offset: 0x7F8
	private Animation 世丆丙丑丛丅丏丈丌; //Field offset: 0x800
	[CompilerGenerated]
	private WeaponAnimParticleEffects <一丌丈丆三丛丁七七>k__BackingField; //Field offset: 0x808
	private Transform 业一不与丈丈下丝丆; //Field offset: 0x810
	private string 一上上下万与丅丏丝; //Field offset: 0x818
	private 世专丟丘不下业东丟 万丑丐丗与与丏与专; //Field offset: 0x820
	private float 上丞丒丈丂丏上专与; //Field offset: 0x828
	private bool 三丟丘且丁丞上与丒; //Field offset: 0x82C
	private bool 丑下丛丘丕上业丝丑; //Field offset: 0x82D

	private Vector2 一丅丒丙万丛丘丑丟
	{
		private get { } //Length: 174
	}

	internal AudioClip 一上丅世丟一世七专
	{
		internal get { } //Length: 143
	}

	public float 一丑丙万丟业丘丂丑
	{
		 get { } //Length: 189
	}

	internal GameObject 一丗不下丏丆三上东
	{
		internal get { } //Length: 140
	}

	internal float 丁上不业丟与不世丙
	{
		internal get { } //Length: 162
	}

	internal float 丁与世丐一上丐丝与
	{
		internal get { } //Length: 444
	}

	internal float 丁与丞丁下万且不丞
	{
		internal get { } //Length: 405
	}

	public float 丁丑丌丘世丁丘七丕
	{
		 get { } //Length: 165
	}

	internal float 丁专丟丄上丄丞丏业
	{
		internal get { } //Length: 686
	}

	public bool 丂丑专且不丄丂一丝
	{
		 get { } //Length: 8
	}

	internal bool 丂丒丏丞丂与下丌丛
	{
		internal get { } //Length: 171
	}

	internal AudioClip 七丅七丆丙不丄丞下
	{
		internal get { } //Length: 143
	}

	internal float 七丆丟世丝丝且三丏
	{
		internal get { } //Length: 392
	}

	internal GameObject 七丑丄丕丟丙丁丄与
	{
		internal get { } //Length: 180
	}

	internal float 七东世丕丛东丏且不
	{
		internal get { } //Length: 32
	}

	internal float 丄下丞丄丝一下万上
	{
		internal get { } //Length: 176
	}

	internal WeaponAnimParticleEffects 丄丏丈三丄万与上七
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal ItemRecord 丄丐丛一丅丏业丑上
	{
		internal get { } //Length: 142
	}

	internal bool 丅丘丗丑业上丘万三
	{
		internal get { } //Length: 19
	}

	internal AudioClip 丆丌丒万业世丁丘一
	{
		internal get { } //Length: 287
	}

	public bool 丆丗专东下丅三丁丁
	{
		 get { } //Length: 8
	}

	internal bool 丆丞丗丟世上七世丙
	{
		internal get { } //Length: 127
	}

	internal float 万一丏丞一丗丏丕不
	{
		internal get { } //Length: 778
	}

	internal bool 万丄一七东丄丛万丝
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal float 万丆业丂丆丘丆丁丘
	{
		internal get { } //Length: 162
	}

	internal int 万万丘丄丗丏丕万丕
	{
		internal get { } //Length: 311
	}

	private float 万丏七丘丒三七东上
	{
		private get { } //Length: 680
	}

	internal Transform[] 丈不不丄业且丘丅丏
	{
		internal get { } //Length: 140
	}

	private AudioClip 丈丐三丄丂一丝丛丏
	{
		private get { } //Length: 287
	}

	internal Animation 丈丒丗丐业业丒丙丛
	{
		internal get { } //Length: 296
	}

	internal WeaponReloadEffect[] 丈丗下上下丏业丞万
	{
		internal get { } //Length: 8
	}

	internal AudioClip 丈世丗业丆与丟丐不
	{
		internal get { } //Length: 143
	}

	private float 三丁丄一丒业专专丗
	{
		private get { } //Length: 173
	}

	private AudioClip 三丄丗丒丏丅万万丌
	{
		private get { } //Length: 143
	}

	private bool 三丌丁三丙下万下丆
	{
		private get { } //Length: 186
	}

	internal Transform 上丈东丅上丄下世丅
	{
		internal get { } //Length: 143
	}

	internal float 下七万丐丒世丅丌专
	{
		internal get { } //Length: 162
	}

	private bool 下七且不丈丟万专专
	{
		private get { } //Length: 47
	}

	private Renderer[] 下世丄七丐丆丏专丙
	{
		private get { } //Length: 99
	}

	internal float 丌丈丅丟丏丅专下丝
	{
		internal get { } //Length: 162
	}

	internal float 丌上丒丁专世丐一不
	{
		internal get { } //Length: 162
	}

	internal bool 丌丛三世不七丘且丟
	{
		internal get { } //Length: 249
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"icon", "name", "description"})]
	internal static Dictionary<不上丗丞七丟丛万丄, ValueTuple`3<String, String, String>> 丌东丕七不丂且丙丗
	{
		internal get { } //Length: 78
	}

	private float 不一丆与丛世丗下丐
	{
		private get { } //Length: 289
	}

	internal AudioClip 不丅丘丕上一丆丒三
	{
		internal get { } //Length: 143
	}

	private float 不丈丟丟专丐东丝丐
	{
		private get { } //Length: 278
	}

	private SkinnedMeshRenderer[] 与丑丙业丘丟丌丁丌
	{
		private get { } //Length: 99
	}

	private float 与且一丛丐三丞业丆
	{
		private get { } //Length: 816
	}

	internal bool 与丙丒上丌丛东业丙
	{
		internal get { } //Length: 232
	}

	internal bool 丏下丗业丛丞丝丘丄
	{
		internal get { } //Length: 178
	}

	internal bool 丏与丙丑丏万丒丏下
	{
		internal get { } //Length: 341
	}

	internal WeaponChargeShield 丏丗丝丄丕上不丙下
	{
		internal get { } //Length: 8
	}

	internal MinigunController 丐丌专下丘丝丌丙丏
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public InnerWeaponPars 丐不东且一丟丘丗丅
	{
		 get { } //Length: 399
	}

	public float 丑且丗万丟丙丁丄三
	{
		 get { } //Length: 189
	}

	internal float 丑世丑丛丛丐上丂丂
	{
		internal get { } //Length: 9
	}

	internal Vector2 丑丝丄上下丞丟世丕
	{
		internal get { } //Length: 944
	}

	internal float 丒万丏丞专丞万丛丒
	{
		internal get { } //Length: 32
	}

	public float 丒丏下丘万七丗丒丈
	{
		 get { } //Length: 162
	}

	internal bool 丒丙丆不丒丂专丁丐
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int 丒业丅世东业丈丘专
	{
		internal get { } //Length: 594
	}

	internal List<WeaponDeathEffect> 专丅丛丅业一丕不丗
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public int 专丝丑丞下世丈丄丒
	{
		 get { } //Length: 263
	}

	internal AudioClip 丗万丐丌丙丏丗下东
	{
		internal get { } //Length: 143
	}

	internal bool 丗丐不丛丆丝三上下
	{
		internal get { } //Length: 8
	}

	private float 丗丙丅丗业丘与丛东
	{
		private get { } //Length: 162
	}

	internal bool 丗丙丑丐丁业丈且业
	{
		internal get { } //Length: 223
	}

	internal bool 丗丝丏丄丈丘丆丟专
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal float 且丈一业业丗丑与下
	{
		internal get { } //Length: 1233
	}

	internal GunBonesRotatorController 且丌丘丘一且一七丏
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal GameObject[] 且专丝丐丝丕业丄丆
	{
		internal get { } //Length: 140
	}

	internal float 且且一丙丐万业丐丌
	{
		internal get { } //Length: 162
	}

	internal bool 丕世丛丘丙世丛丗与
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private float 世丂丕丗丅上下且且
	{
		private get { } //Length: 79
	}

	internal bool 丘三丐丂丐丙丘且与
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 丘与上丂丂不万丛丈
	{
		internal get { } //Length: 8
	}

	internal float 丘丐上上丁丞丕专丅
	{
		internal get { } //Length: 162
	}

	internal string 丘丞丐下丅丏丞上东
	{
		internal get { } //Length: 439
	}

	internal Transform 丙丄丆与丘且丙七丗
	{
		internal get { } //Length: 143
	}

	internal int 丙丄丌丙世丙万专丂
	{
		internal get { } //Length: 144
	}

	internal 丙世万世丐丅丆丞丗 丙世万世丐丅丆丞丗
	{
		internal get { } //Length: 194
	}

	internal float 丙丛丝丆丄丆丏丒下
	{
		internal get { } //Length: 949
	}

	internal bool 丙丝丂丛丌丐丏专世
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal AudioClip 业丂丗七丌丙丏丂丟
	{
		internal get { } //Length: 231
	}

	internal bool 业专丅与东丗丝丁专
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Texture 业丗丈上丒丛三丈丗
	{
		internal get { } //Length: 143
	}

	internal Player_move_c 业丕丛丕丛丛专专丁
	{
		internal get { } //Length: 439
	}

	internal bool 丛一丘丁专丐丆丞丆
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal string 丛不丒丘丗一丝丘万
	{
		internal get { } //Length: 144
	}

	internal WeaponSecondTimeFireAction 丛不丞丗丘一丐丐万
	{
		internal get { } //Length: 8
	}

	internal bool 丛丒七丝丁丌不丟丙
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal AudioClip 丛丞丌东三丝丘七不
	{
		internal get { } //Length: 287
	}

	public int 东三丈丟丕丂丕世且
	{
		 get { } //Length: 35
	}

	internal AudioClip 东与上丅丂丐丈丑且
	{
		internal get { } //Length: 287
	}

	public float 东东与与世丂丞丙丈
	{
		 get { } //Length: 247
	}

	private float 丝丁与东七丒七专丈
	{
		private get { } //Length: 175
	}

	internal GameObject 丝丆丕丝不丒丙七丗
	{
		internal get { } //Length: 140
	}

	internal Dictionary<Int32, Single> 丝专东丂丟丕丞丂丆
	{
		internal get { } //Length: 30
	}

	internal AudioClip 丝丗下丄且丂下丆万
	{
		internal get { } //Length: 858
	}

	internal bool 丝丕且丅上与东且丂
	{
		internal get { } //Length: 97
	}

	internal AudioClip 丞万丄丞且丙不丟上
	{
		internal get { } //Length: 143
	}

	internal float 丞丛且不专不下丁下
	{
		internal get { } //Length: 1410
	}

	internal Transform 丟丅且七不丄丈专丞
	{
		internal get { } //Length: 222
	}

	internal static String[] 丟丒丗业丛上丙上业
	{
		internal get { } //Length: 604
	}

	internal AudioClip 丟丛丛丝丆世下丁丆
	{
		internal get { } //Length: 143
	}

	private static WeaponSounds() { }

	public WeaponSounds() { }

	private void Awake() { }

	public void FlamethrowerThroughParticlesSetPositions(List<Vector3> 丕丘丑三丄上一丑东) { }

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

	public void SetNextHitCritAfterReloadCritical(bool 丈丞丗丞丞丂世丆丒) { }

	public void SetNextHitCritical(bool 丈丞丗丞丞丂世丆丒) { }

	private void Start() { }

	public void TrySetNextCritAfterReload() { }

	private void Update() { }

	private Vector2 一丄丒丏丆且丅世七() { }

	internal bool 一上上丑丟丌业东专() { }

	internal Texture 丁万一丂且丒万一丏() { }

	internal static bool 丁丌丕且丄与丑丂丟(int 丄丆业丒丑丘丛业七) { }

	internal float 丁丙丘三丐丏上且丏() { }

	internal AudioClip 丁丞三丒丞丄丈丞丐() { }

	private float 丂丈丞丐丏丄业万万() { }

	private float 丂三一丝丗丑丝世丏() { }

	internal WeaponChargeShield 丂不业丞且丄丞丙丂() { }

	[CompilerGenerated]
	internal MinigunController 丂丑丌专丞丆丌丁丝() { }

	internal float 丂业业三且丐丒且专() { }

	internal void 七一七专世下不与丄() { }

	internal string 七丁丐丈丐业下丆丗() { }

	internal float 七丐东丙丕丁丈丒丐() { }

	[CompilerGenerated]
	internal bool 七丑丈丑且且丕下丂() { }

	private void 七丛三且丝且丂上丞() { }

	[CompilerGenerated]
	private void 丄丆丟丘且且业丘丛(bool 丞丟丟上七丗不下丐) { }

	private Renderer[] 丄丏丄丕且不丅丄一() { }

	internal WeaponReloadEffect[] 丄丏丐丆丟丗与丆丅() { }

	internal AudioClip 丄世丐丗世丕丁丗丈() { }

	internal float 丄丘不丕业专丁一一() { }

	internal AudioClip 丄丘丙丈不丘丝下丄() { }

	internal static void 丆丈专丆丟下丕丗不() { }

	internal float 丆三七万丞丐三丂丂() { }

	internal void 丆丐与丄东丄丗东丄() { }

	internal Transform 丆丙丑丒专下丒下世() { }

	[CompilerGenerated]
	private void 万丄不与丆业丛丝丁(bool 丞丟丟上七丗不下丐) { }

	internal float 丈丅东一丗丂业专丏() { }

	[CompilerGenerated]
	private void 丈丑东丞且丌专丙丘(bool 丞丟丟上七丗不下丐) { }

	internal AudioClip 丈丟不丌且世丟丈世() { }

	internal bool 三三丅世丝三丐丏丙() { }

	internal bool 三丙三丁上东丐业丟() { }

	internal bool 三丞业上三三丕丝丐() { }

	internal static void 上丄丐七丒世丆丘丐(int 丄丆业丒丑丘丛业七) { }

	internal bool 上三丈七丝丁东丘丘() { }

	internal bool 上丌丅丞一万丝丟丟() { }

	internal bool 上与丄丂丐丝丐丗丝() { }

	internal GameObject 上丘丕业下丆丝丏丘() { }

	internal int 上业七万业七丈三丑() { }

	[CompilerGenerated]
	internal bool 下一丝丄不三且丏七() { }

	internal Animation 下丄丕万万上下丁且() { }

	private SkinnedMeshRenderer[] 下与一三上丗丏三丝() { }

	internal WeaponDeathEffectCheatDeath 下丏丙丌丟丟丝东世() { }

	internal AudioClip 下且丈业三上三丏丙() { }

	internal bool 下业丄丕丄业丝上与() { }

	internal AudioClip 下丛东丒业丄丁丏丆() { }

	[CompilerGenerated]
	private void 下丞丕三丘与丒丁丂(GunBonesRotatorController 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丌丏丙丛丈丈丅万丂(bool 丞丟丟上七丗不下丐) { }

	internal bool 不丁丅丕与丄丏与专() { }

	[CompilerGenerated]
	internal bool 不与丈丅丙专丏丗丗() { }

	internal bool 不丗丆业丗丆丂丏业() { }

	[CompilerGenerated]
	private void 与上丙丕且丟一丏丈(MinigunController 丞丟丟上七丗不下丐) { }

	internal int 与丌丈丐且丑丌下丆() { }

	internal static WeaponSounds 与与丑丂专丞万丟丐(string 丟丅上丕丟丌世丛丐) { }

	internal static int 丏丆一丕丈世丞丞丆(int 丏丛七专三丕丆世一) { }

	private void 丏丈丑丅丑丑七丑丅() { }

	internal static void 丏上下东丅万丙丙业(int 东业丒丌丐上东丝丅) { }

	internal float 丑一丘丁丝丟且丒东() { }

	[CompilerGenerated]
	internal List<WeaponDeathEffect> 丑不丗丏丐丁丌丟一() { }

	[CompilerGenerated]
	internal bool 丑丛丗万丄丂丞一七() { }

	internal void 丒一不丛且与丁专丈() { }

	internal AudioClip 丒七丄丈三丙丒丛丘() { }

	internal void 丒丅上丑丝丌丝丆世(丕丙丏丏下丘不丝丆 丕东丅丕丛丅丁东七) { }

	private GameObject 丒与专丒丌丗且丕丏(int 丏丛七专三丕丆世一) { }

	internal float 丒丒丑丗丒世丅万丈() { }

	[CompilerGenerated]
	internal bool 丒丘丄丂七三丟三东() { }

	internal float 丒丛丈丑与东与丙丑() { }

	internal float 专一一丅丗丈丈丆专() { }

	internal GameObject[] 专万丏专七丐丞丆七() { }

	internal bool 专丏丒东世与与专下() { }

	internal GameObject 专丕丛上七丒丕丝专() { }

	private float 丗一专丙丐丌丈丌与() { }

	private AudioClip 丗丙下丌丆东丙不丙() { }

	private AudioClip 丗丟业业七业且丝三() { }

	internal bool 且丁丆丈丛丂一与专() { }

	internal List<GameObject> 且七丘丒丂东丞丁丑() { }

	internal float 且万且丙七世丆丙丄() { }

	[CompilerGenerated]
	private void 且业丄丒一且丝上丐(bool 丞丟丟上七丗不下丐) { }

	internal bool 丕上与且丁丑丒世丈() { }

	[CompilerGenerated]
	internal bool 丕丌世上世世世业上() { }

	[CompilerGenerated]
	private void 丕丏与丄世且下世一(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丕丒丞丝下丈丏三丕(WeaponAnimParticleEffects 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丕丕丅丞丁丗万下丄(bool 丞丟丟上七丗不下丐) { }

	internal float 丕丛丏丏七三上丝丕() { }

	internal void 世丆东万丝丁丐下丅() { }

	internal Transform[] 世丌且丌世与丄丌与() { }

	internal AudioClip 世世丆丞丈丟一下丘() { }

	private bool 世世丈丄一七且专上() { }

	internal Transform 世丘丐丝丛丈丅丘不() { }

	private float 世丟且丞丐丞丘与丑() { }

	internal int 丘丅丗三丕专丝丌万() { }

	internal float 丘丒丏丒丄不丒一丞() { }

	internal WeaponSecondTimeFireAction 丘丗且上丞上专三下() { }

	[CompilerGenerated]
	internal bool 丙一丝专丄丙万不丂() { }

	[CompilerGenerated]
	private void 丙丂丞丌丂丏丕丟一(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal GunBonesRotatorController 丙丅丘丒丞丂丗且一() { }

	internal bool 丙万万专丏与业丛七() { }

	internal Player_move_c 丙上东与丟一丈丏三() { }

	internal GameObject 丙丒与丑丘丙三丄世() { }

	internal Dictionary<Int32, Single> 丙专丞与丅丅上一万() { }

	internal void 业丁专丂丈丈丂专万() { }

	private float 业丄丑且下与业丙丟() { }

	[CompilerGenerated]
	internal bool 业丆丒与丏上七丏丒() { }

	internal AudioClip 业上下丝万丌不丂上() { }

	internal float 业下下世丈丑丈丙丐() { }

	internal AudioClip 业丙丕上与专丅丐丝() { }

	internal void 业业丟专丌丟丐万专(bool 丛丝七不丌七丙丟一) { }

	internal static Dictionary<不上丗丞七丟丛万丄, ValueTuple`3<String, String, String>> 业丟丂世丟丁丗不丈() { }

	internal float 业丟丂丛丄丙上七专() { }

	internal float 业丟丝丝丟丙丒下丗() { }

	[CompilerGenerated]
	internal bool 丛丂丅丂不不丆丛丏() { }

	internal float 丛七丏丝且丗下丅不() { }

	private float 丛三丘业丘与丝丞丁() { }

	private float 丛业七上且丟丌丘丘() { }

	internal string 丛丛上且丈东丘三三() { }

	internal float 东丂东丗丟丝丈与专(float 丟丞与丗丁万万丌丝 = 1, float 丘业丐丈丕丞三且丏 = 0, bool 丏丁丆丂东丏丞下丌 = false) { }

	internal float 东丄丘下丁丟不丄丐() { }

	internal Transform 东丄东丗丁丞丒丂且() { }

	internal 丙世万世丐丅丆丞丗 东万丕丒丄丏且丑世() { }

	internal void 东丌丒专与丏一丕丆() { }

	internal float 东丐丈专一丂上世专() { }

	internal static String[] 东丑丌万丕丁丑丅不() { }

	private bool 东丒丄且万丁丏七丑() { }

	private float 东东三七丐丗一丌丅() { }

	[CompilerGenerated]
	internal WeaponAnimParticleEffects 丝丂丐丗且丄业丌业() { }

	internal void 丝丄丏丒丅万丛一丁() { }

	internal AudioClip 丝丒丈且丝丒三万世() { }

	internal bool 丝丗丆丕丂丈丒丘丏() { }

	internal void 丝丗丝东与丏丘上世(bool 且三丆丈丙丏东丏业) { }

	internal ItemRecord 丝丟上丛下丂丞下且() { }

	internal float 丞七与东丟丏丟丗丂() { }

	internal bool 丞上丁丁丅丙东丞丆(bool 丈丁一一下东丕丕丟) { }

	internal Vector2 丞上万丛丘东丛丟丕() { }

	internal AudioClip 丞上丟丘丝丂丙专丝() { }

	[CompilerGenerated]
	private void 丟丑业一丑专丄业上(bool 丞丟丟上七丗不下丐) { }

	internal bool 丟丞丙不丒丑丆丏与() { }

}
