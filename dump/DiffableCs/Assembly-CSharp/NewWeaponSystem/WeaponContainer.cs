namespace NewWeaponSystem;

[DisallowMultipleComponent]
public class WeaponContainer : PGBehaviour
{
	[Header("Identity")]
	[SerializeField]
	[Tooltip("Stable name used as a key in dictionaries like Player_move_c.lastShootTimes.")]
	private string weaponName; //Field offset: 0x50
	[Header("Timing")]
	[SerializeField]
	private float lengthShot; //Field offset: 0x58
	[SerializeField]
	private float bulletDelay; //Field offset: 0x5C
	[Header("Ammo Settings")]
	[SerializeField]
	private int ammoInClip; //Field offset: 0x60
	[SerializeField]
	private int initialAmmo; //Field offset: 0x64
	[SerializeField]
	private int maxAmmo; //Field offset: 0x68
	public int AmmoFromBonus; //Field offset: 0x6C
	[Header("Behaviour flags")]
	[SerializeField]
	private bool isDoubleShot; //Field offset: 0x70
	[SerializeField]
	private bool isMelee; //Field offset: 0x71
	[SerializeField]
	private bool loseFlagWhenShoot; //Field offset: 0x72
	[SerializeField]
	private bool loopShootSound; //Field offset: 0x73
	private List<WeaponComponent> 丑上丈专七丝丑丆丗; //Field offset: 0x78
	[SerializeField]
	private WeaponSounds legacyWeaponSounds; //Field offset: 0x80
	private InstantReloadComponent 丙不丌业丟一丗丏丙; //Field offset: 0x88
	public bool isZooming; //Field offset: 0x90
	public 下业丏丗丅丁丞丁丂 TypeDead; //Field offset: 0x94

	public bool 一丑万万不业丕一丑
	{
		 get { } //Length: 106
	}

	internal StunResistWeaponComponent 一丑丑丞与且不丗丗
	{
		internal get { } //Length: 57
	}

	public bool 一东与丘丐一丛丆丏
	{
		 get { } //Length: 33
	}

	public bool 丁丁且丁不七丆丕丗
	{
		 get { } //Length: 33
	}

	private ItemRecord 丁丑丙丘丐丁丆丟不
	{
		private get { } //Length: 145
	}

	public float 丁且丑不七三丟三与
	{
		 get { } //Length: 35
	}

	public bool 丁且业七丏三业丗丒
	{
		 get { } //Length: 33
	}

	public int 丁丘丏且丑丗丄丗丒
	{
		 get { } //Length: 32
	}

	public bool 丁丙不丘丐丒上丛七
	{
		 get { } //Length: 35
	}

	public bool 丁丛上丙专丒丄丐专
	{
		 get { } //Length: 33
	}

	public WeaponReloadEffect[] 丂丐丁七丐与丒专丙
	{
		 get { } //Length: 33
	}

	public float 七丕一七丒丕丛与东
	{
		 get { } //Length: 6
	}

	public string 丄七七丒丌下丅东丞
	{
		 get { } //Length: 35
	}

	public bool 丄丄丈丕丞丗专专万
	{
		 get { } //Length: 33
	}

	public float 丄丌业世丅专丐与丆
	{
		 get { } //Length: 34
	}

	public Vector2 丄不丒丈丌丐丁丄三
	{
		 get { } //Length: 35
	}

	public 丄且丛下专丅丈业丆 丄且丛下专丅丈业丆
	{
		 get { } //Length: 32
	}

	public ItemRecord 丅丄丄业丞丌丛万丝
	{
		 get { } //Length: 35
	}

	public bool 丆下世三七丑丅丒与
	{
		 get { } //Length: 33
	}

	public SlowdownWeaponComponent 丆且专与丅丑丄丑丁
	{
		 get { } //Length: 57
	}

	public CharmingWeaponComponent 丆丕丌专丕一业专丙
	{
		 get { } //Length: 57
	}

	public float 万丗丄且七丐丌丑丛
	{
		 get { } //Length: 34
	}

	public bool 万丘世丈丏七丒丆丕
	{
		 get { } //Length: 33
	}

	public float 万东且丕丑下丗丌丑
	{
		 get { } //Length: 35
	}

	public bool 万丟丅不丁一丕丘万
	{
		 get { } //Length: 33
	}

	public bool 丈丂丐世一丌业丆丛
	{
		 get { } //Length: 33
	}

	public AudioClip 丈丅丌丑丏与世丈东
	{
		 get { } //Length: 35
	}

	public bool 丈丏东丈丛业东丈上
	{
		 get { } //Length: 44
	}

	public int 丈丏丝丙下丛丘世丂
	{
		 get { } //Length: 32
	}

	public bool 丈丗丗下业丞三业不
	{
		 get { } //Length: 33
	}

	public MinigunController 丈且丐丒不丞丐丕丏
	{
		 get { } //Length: 33
	}

	public bool 三一丅世丝丗三丆丑
	{
		 get { } //Length: 33
	}

	public bool 三上丗丐丄一且丞丗
	{
		 get { } //Length: 33
	}

	public bool 上丆一丕丟丆上丅丗
	{
		 get { } //Length: 33
	}

	public WeaponUltimateAbility 上丌一丗丞上丅七一
	{
		 get { } //Length: 33
	}

	internal PoisonShotEffectWeaponComponent 上不三世丅丛丞丕丟
	{
		internal get { } //Length: 57
	}

	public bool 下三丅下丏丑丁丕丟
	{
		 get { } //Length: 33
	}

	public float 下上专丕丆丝丏丗与
	{
		 get { } //Length: 34
	}

	public StunWeaponComponent 不一专下东且丗丌丛
	{
		 get { } //Length: 57
	}

	public AudioClip 不与丝业丏丙丂丄丕
	{
		 get { } //Length: 35
	}

	public bool 不丒丕不业丒三丁丁
	{
		 get { } //Length: 33
	}

	public bool 不丒丘丗丘丆丌丘东
	{
		 get { } //Length: 5
	}

	public bool 不丒丛业丝且丅下丆
	{
		 get { } //Length: 33
	}

	private WeaponSounds 与丅上三丒万丛丘三
	{
		private get { } //Length: 153
	}

	public BlindWeaponComponent 与丝三丈丕丛上七丑
	{
		 get { } //Length: 57
	}

	public bool 丏且与丛专丌一丐万
	{
		 get { } //Length: 33
	}

	public bool 丏丕丅专丞丏不七丂
	{
		 get { } //Length: 33
	}

	public bool 丐三丞丟丅与一一下
	{
		 get { } //Length: 33
	}

	public int 丑万三丑丞丏一丅世
	{
		 get { } //Length: 4
	}

	public bool 丒与丑一丕丁世丗七
	{
		 get { } //Length: 84
	}

	public AbsorptionWeaponComponent 专下世世丞丐丞丛丄
	{
		 get { } //Length: 57
	}

	public bool 专丗丒丑专丌丗一且
	{
		 get { } //Length: 35
	}

	public bool 专世丄丘丛下丞丅丁
	{
		 get { } //Length: 33
	}

	public bool 专丝业丈丒丙上万上
	{
		 get { } //Length: 33
	}

	public bool 丗丆丞丌丌丏且丈丗
	{
		 get { } //Length: 33
	}

	public bool 丗丌不丙且丕世丟且
	{
		 get { } //Length: 33
	}

	public string 丗丐一丛三一不丒下
	{
		 get { } //Length: 5
	}

	public float 丗丘丛三丄上世丑与
	{
		 get { } //Length: 44
	}

	public float 丗丝上丗专丌上丟丏
	{
		 get { } //Length: 34
	}

	public bool 且丂丙丈万七世丕上
	{
		 get { } //Length: 35
	}

	public GameObject 且七丁丐丅丒不丕且
	{
		 get { } //Length: 35
	}

	public BreakoutWeaponComponent 且丅世专丈一世丁丆
	{
		 get { } //Length: 57
	}

	internal int 且万丑丕丁与丏丟丒
	{
		internal get { } //Length: 4
	}

	public int 且且一业丈七万七一
	{
		 get { } //Length: 4
	}

	public bool 且东不业丆丛丙丅万
	{
		 get { } //Length: 5
	}

	public bool 且丟专七丘三丙丙一
	{
		 get { } //Length: 33
	}

	public int 丕丘丞丗七丅三与丙
	{
		 get { } //Length: 32
	}

	public bool 世一世丞丞丌下世专
	{
		 get { } //Length: 33
	}

	public bool 世丂东与丟七丂七丑
	{
		 get { } //Length: 33
	}

	public int 世专与东业业丗七丄
	{
		 get { } //Length: 32
	}

	public List<BulletSpawnPoint> 世丗丐上上丏丄不丑
	{
		 get { } //Length: 33
	}

	public bool 丘与丂世丌丘丗三丑
	{
		 get { } //Length: 5
	}

	public float 丘丞一丏三七丈下一
	{
		 get { } //Length: 6
	}

	public bool 丙一不丄丂丅丌丝丛
	{
		 get { } //Length: 33
	}

	public float 丙丌丆七丙丝且上丛
	{
		 get { } //Length: 34
	}

	public AudioClip 丛业三丒丁丞万与专
	{
		 get { } //Length: 35
	}

	public bool 东一专丄七世丑丝丈
	{
		 get { } //Length: 25
	}

	public int 东丐上丐丗与丑七丛
	{
		 get { } //Length: 29
	}

	public CurseWeaponComponent 东丗东下下丂丙与丈
	{
		 get { } //Length: 57
	}

	public bool 东丟三丁七丄丂一七
	{
		 get { } //Length: 33
	}

	public bool 丝丛东丙丟世七丕七
	{
		 get { } //Length: 5
	}

	public bool 丞丄上与丙丞东丂与
	{
		 get { } //Length: 33
	}

	public float 丞丆丑丆丝专丙丏一
	{
		 get { } //Length: 35
	}

	public bool 丞丈丕下丙丁不专业
	{
		 get { } //Length: 33
	}

	public bool 丟与不丐一丗东专业
	{
		 get { } //Length: 33
	}

	public float 丟丐一丗丏世且丒丁
	{
		 get { } //Length: 34
	}

	public float 丟专丁业丛下丒丝丝
	{
		 get { } //Length: 2976
	}

	public bool 丟业世万三上一丝丏
	{
		 get { } //Length: 33
	}

	public WeaponContainer() { }

	public void ApplyFeedbackShotImpulse() { }

	private void Awake() { }

	public bool CheckRailgunAvailable(bool 且东丌丟丈东业一丘) { }

	public void Fire() { }

	public AbsorptionWeaponComponent get_AbsorptionModule() { }

	public int get_AmmoInClip() { }

	public GameObject get_AnimationObject() { }

	public bool get_Bazooka() { }

	public bool get_BazookaUltimateShoot() { }

	public BlindWeaponComponent get_BlindModule() { }

	public BreakoutWeaponComponent get_BreakoutModule() { }

	public float get_BulletDelay() { }

	public bool get_BulletExplode() { }

	public List<BulletSpawnPoint> get_BulletSpawnPoints() { }

	public bool get_CanAffectAllies() { }

	public int get_CategoryNabor() { }

	public AudioClip get_ChargedShootClip() { }

	public CharmingWeaponComponent get_CharmingModule() { }

	public int get_CountShots() { }

	public CurseWeaponComponent get_CurseModule() { }

	public float get_DamageMultiplier() { }

	public float get_DamageMultiplierAfterHeadshot() { }

	public bool get_Flamethrower() { }

	public bool get_Freezer() { }

	public bool get_Harpoon() { }

	public bool get_HasIfIsZoom() { }

	public bool get_HasStockModule() { }

	public bool get_HaveUltimate() { }

	public bool get_Healer() { }

	public bool get_IgnoreBarrier() { }

	public int get_InitialAmmoWithEffectsApplied() { }

	public bool get_Is3CatSpam() { }

	public bool get_IsBerserk() { }

	public bool get_IsBoostDamageInSpeed() { }

	public bool get_IsChargeOrbital() { }

	public bool get_IsDash() { }

	public bool get_IsDoubleShot() { }

	public bool get_IsDoubleSyncShot() { }

	public bool get_IsIgnoreIgnoreDamage() { }

	public bool get_IsIncreasedDamageFromHeadShot() { }

	public bool get_IsIncreasedDamageFromKill() { }

	public bool get_IsLoopShoot() { }

	public bool get_IsLoopShootSound() { }

	public bool get_IsMechWeapon() { }

	public bool get_IsMelee() { }

	public bool get_IsMeleeShotAndReloaded() { }

	public bool get_IsOpticalChainDamage() { }

	public bool get_IsOpticalDamage() { }

	public bool get_IsPoisoning() { }

	public bool get_IsRoundMelee() { }

	public bool get_IsSectorsAOE() { }

	public bool get_IsShotGun() { }

	public bool get_IsShotMelee() { }

	public bool get_IsStun() { }

	public ItemRecord get_ItemRecord() { }

	public float get_LengthShot() { }

	public bool get_LoopShootSound() { }

	public bool get_LoseFlagWhenShoot() { }

	public int get_MaxStackIncreasedDamage() { }

	public int get_MaxStackIncreasedDamageAfterHeadshot() { }

	public int get_MeleePunchesCount() { }

	public MinigunController get_MinigunController() { }

	public float get_ModuleRangeMultiplier() { }

	public string get_PrefabName() { }

	public float get_RadiusRoundMelee() { }

	public float get_Range() { }

	public WeaponReloadEffect[] get_ReloadEffects() { }

	public Vector2 get_ScopeStartZone() { }

	public float get_SectorsAOERadiusSectorsAoE() { }

	public bool get_SeriesShoot() { }

	public bool get_Shocker() { }

	public AudioClip get_ShootClip() { }

	public float get_ShootDistance() { }

	public AudioClip get_ShootSecondClip() { }

	public SlowdownWeaponComponent get_SlowdownModule() { }

	public bool get_SnowStorm() { }

	public float get_SnowStormBonusMultiplier() { }

	public float get_SnowStormBonusRange() { }

	public float get_StockModifier() { }

	public StunWeaponComponent get_StunModule() { }

	public 丄且丛下专丅丈业丆 get_TypeHole() { }

	public bool get_UnlockSuperPunchIfChargeShot() { }

	public bool get_UseShotgunV2() { }

	public bool get_UseSuperPunchLockAfterDashDuration() { }

	public string get_WeaponName() { }

	public WeaponUltimateAbility get_WeaponUltimate() { }

	public float get_ZoomDamageMultiplier() { }

	public float GetDamage(float 上丕丂上万三世一万 = 1, float 丛丝丙丈丄一丘上丈 = 0, bool 专丌丌万丂世丕丕上 = false) { }

	public T GetModule() { }

	public bool HasFullCharge(丞丒上上不丕丗丕丘 丙专丕丙丘丙丙世丝) { }

	public bool HasIncompleteCharge(丞丒上上不丕丗丕丘 丙专丕丙丘丙丙世丝) { }

	public bool HasModule() { }

	public bool IsSimpleFlameThrower() { }

	public string NameNoClone() { }

	public bool TryGetModule(out T 下三丄丐丁与业丝丐) { }

	private static bool 丂丝业丁丝丞丌上丗(丞丒上上不丕丗丕丘[] 丅丌与丞丅丏丝丄不, 丞丒上上不丕丗丕丘 丙专丕丙丘丙丙世丝) { }

	internal void 丈丕丅上丘世丗丏丄(三东不丁丟丛专一丝 丗丒丄一万丐与丁丗, 丛专世七且丕丄丐丂 丙万丏丛丟一丈丗丟) { }

	internal PoisonShotEffectWeaponComponent 丒丅不丌丈丛丘世东() { }

	internal StunResistWeaponComponent 丕不万丂丒东丆丌与() { }

	private WeaponSounds 世丄业丙丘丑丟世丌() { }

	private ItemRecord 业丏且丘丕万丒七丁() { }

	internal int 东丗七丐丟丟不不丆() { }

	internal WeaponSounds 东丗丘丗丝三东三丒() { }

	internal 与丁万专丄丐丞丛万 丝下下七丘丗且三专(Player_move_c 万丙丕下丏三丐七丘, Vector3 七东世专丗三世丏三, Vector3 东丐丙丌七丄丝世丄, float 丛丗丏业且丈丌业丅) { }

}
