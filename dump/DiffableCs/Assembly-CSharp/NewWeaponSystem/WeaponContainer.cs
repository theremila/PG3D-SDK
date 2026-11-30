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
	private List<WeaponComponent> 丈丌丟丙丈七丈七丏; //Field offset: 0x78
	[SerializeField]
	private WeaponSounds legacyWeaponSounds; //Field offset: 0x80
	private InstantReloadComponent 万丑丐丗与与丏与专; //Field offset: 0x88
	public bool isZooming; //Field offset: 0x90
	public 丞丗丄丛七丘世世丕 TypeDead; //Field offset: 0x94

	public bool 一七七丅丂丙且丝丄
	{
		 get { } //Length: 33
	}

	public float 一丅丏世丂不丐丑丘
	{
		 get { } //Length: 34
	}

	public GameObject 一与丅七世丝不丆丄
	{
		 get { } //Length: 35
	}

	public bool 一丒且丐丒丏世万丗
	{
		 get { } //Length: 33
	}

	public AudioClip 丁丕丛一丒七丙丛丛
	{
		 get { } //Length: 35
	}

	public int 丁丞丟下丟世业三万
	{
		 get { } //Length: 32
	}

	public bool 丂七丂丕三丑下专不
	{
		 get { } //Length: 33
	}

	public ItemRecord 丂丕丐丂丁丄丏丘丁
	{
		 get { } //Length: 35
	}

	public float 七丂与上丁下丞上专
	{
		 get { } //Length: 34
	}

	public bool 七丂丝下丑丂专丑丟
	{
		 get { } //Length: 33
	}

	public bool 七上丑丝专万丏丛丂
	{
		 get { } //Length: 33
	}

	public bool 七世业丟丂世丈丄丞
	{
		 get { } //Length: 33
	}

	public bool 七世丛丞丄不丗丐万
	{
		 get { } //Length: 33
	}

	public bool 七业万丂丙专且且东
	{
		 get { } //Length: 33
	}

	public bool 七业丌丑丟丟丑下不
	{
		 get { } //Length: 33
	}

	internal PoisonShotEffectWeaponComponent 丄七丏丐东丗丏万丟
	{
		internal get { } //Length: 57
	}

	public bool 丄丒丟万东丛万丗丛
	{
		 get { } //Length: 25
	}

	public bool 丄丗专丅七丙丆丕丛
	{
		 get { } //Length: 33
	}

	public StunWeaponComponent 丄世下丒万丟丌丐丅
	{
		 get { } //Length: 57
	}

	public bool 丅丘丗丑业上丘万三
	{
		 get { } //Length: 35
	}

	public int 丅丘丟丌丌不丝七丟
	{
		 get { } //Length: 32
	}

	public bool 丆丗专东下丅三丁丁
	{
		 get { } //Length: 33
	}

	public bool 丆丛丄下七丈且丌万
	{
		 get { } //Length: 33
	}

	public float 万一丏丞一丗丏丕不
	{
		 get { } //Length: 35
	}

	internal StunResistWeaponComponent 万丅丁丆丈七丝万丙
	{
		internal get { } //Length: 57
	}

	public float 万丆业丂丆丘丆丁丘
	{
		 get { } //Length: 35
	}

	public WeaponUltimateAbility 万丑丝三丆丒丅世丑
	{
		 get { } //Length: 33
	}

	public List<BulletSpawnPoint> 万丟丘东丑上三丙下
	{
		 get { } //Length: 33
	}

	public float 丈丈世丘丌下三丄丗
	{
		 get { } //Length: 34
	}

	public BlindWeaponComponent 丈丌专丅万丐专业丝
	{
		 get { } //Length: 57
	}

	public WeaponReloadEffect[] 丈丗下上下丏业丞万
	{
		 get { } //Length: 33
	}

	public bool 三丂下丘不下丅上丘
	{
		 get { } //Length: 5
	}

	public bool 三与丗三七丙一丏不
	{
		 get { } //Length: 33
	}

	public bool 三与丙丄与东丕丈丟
	{
		 get { } //Length: 33
	}

	public MinigunController 上丈丗一丈丁世世丑
	{
		 get { } //Length: 33
	}

	public bool 上丗三与丒丄丂丌东
	{
		 get { } //Length: 33
	}

	public CurseWeaponComponent 上丙丂一丑丞丌丅丂
	{
		 get { } //Length: 57
	}

	private ItemRecord 下丆万上丙与专丄丂
	{
		private get { } //Length: 145
	}

	public bool 下下丄专万丘不专丄
	{
		 get { } //Length: 33
	}

	public bool 下丒丌丂丌丈丝丈丈
	{
		 get { } //Length: 33
	}

	public bool 丌丄下不丏七丌万丕
	{
		 get { } //Length: 33
	}

	public int 丌丅丕丘不且上三世
	{
		 get { } //Length: 32
	}

	private WeaponSounds 不三世丆万丂且丏一
	{
		private get { } //Length: 153
	}

	public bool 与丂上一上三业东七
	{
		 get { } //Length: 33
	}

	public int 与上东丝三专与丘业
	{
		 get { } //Length: 29
	}

	public float 与且七丄丆东丂丟上
	{
		 get { } //Length: 35
	}

	public bool 丏与丙丑丏万丒丏下
	{
		 get { } //Length: 35
	}

	public float 丏丐丑下且丄丏丝一
	{
		 get { } //Length: 44
	}

	public bool 丏丙丂丗丕东丑一下
	{
		 get { } //Length: 33
	}

	public bool 丐不丐丗丌丂万丕丝
	{
		 get { } //Length: 33
	}

	public AudioClip 丑丕丐东丒丐世且七
	{
		 get { } //Length: 35
	}

	public float 丑丘世专丒丞丏丒丒
	{
		 get { } //Length: 2975
	}

	public SlowdownWeaponComponent 丑业丈专且且丂丅丞
	{
		 get { } //Length: 57
	}

	public Vector2 丑丝丄上下丞丟世丕
	{
		 get { } //Length: 35
	}

	public float 丒丁丅丏丛三丂丁且
	{
		 get { } //Length: 34
	}

	public bool 丒上丌丟丄丈丅丁丑
	{
		 get { } //Length: 33
	}

	public float 丒与丂丟七丞业丛丄
	{
		 get { } //Length: 6
	}

	public bool 专上丆丒丙丈世丈三
	{
		 get { } //Length: 84
	}

	public bool 专且丏丅丛万丗东丞
	{
		 get { } //Length: 33
	}

	public bool 丗丛下与专丞丐且丁
	{
		 get { } //Length: 106
	}

	public bool 且丆丞丒丌下世一三
	{
		 get { } //Length: 33
	}

	public float 且丈一业业丗丑与下
	{
		 get { } //Length: 6
	}

	public AudioClip 且丈丏业丆丗三丘东
	{
		 get { } //Length: 35
	}

	public bool 丕丂丗丝丕万丕丈丆
	{
		 get { } //Length: 5
	}

	public bool 丕三丑下且丕且丂不
	{
		 get { } //Length: 5
	}

	public bool 丕丘丂丑三与丘不丑
	{
		 get { } //Length: 33
	}

	public bool 丕丙丁丗丆丐丒丟专
	{
		 get { } //Length: 33
	}

	public float 世丄丝丙世丙丕世且
	{
		 get { } //Length: 34
	}

	public bool 世丅上与万丁丑业丐
	{
		 get { } //Length: 33
	}

	public bool 世丈丘且专丐丞丛丕
	{
		 get { } //Length: 44
	}

	public bool 世丒丙东丙丒丑东七
	{
		 get { } //Length: 33
	}

	public int 丘不一丟丂丞世丌世
	{
		 get { } //Length: 32
	}

	public string 丘世丈一三丂丐丕一
	{
		 get { } //Length: 5
	}

	public int 业七一世丁丒专丁丛
	{
		 get { } //Length: 4
	}

	public bool 丛一丘丁专丐丆丞丆
	{
		 get { } //Length: 33
	}

	public string 丛不丒丘丗一丝丘万
	{
		 get { } //Length: 35
	}

	public CharmingWeaponComponent 丛丏丐丟七丐丙上业
	{
		 get { } //Length: 57
	}

	public bool 丛丐且上丈三业丈业
	{
		 get { } //Length: 5
	}

	public BreakoutWeaponComponent 东一丘万专丑丌丐业
	{
		 get { } //Length: 57
	}

	public int 东三丈丟丕丂丕世且
	{
		 get { } //Length: 4
	}

	public bool 东上丕丑丝丅丘丑七
	{
		 get { } //Length: 33
	}

	public float 东丙丆丙丐一丂丞七
	{
		 get { } //Length: 34
	}

	public bool 东丝七丈丂七丟丒一
	{
		 get { } //Length: 33
	}

	internal int 东丝专丕丈一丛丈专
	{
		internal get { } //Length: 4
	}

	public bool 丝丕且丅上与东且丂
	{
		 get { } //Length: 35
	}

	public bool 丝丛东丂丗丟丁丞丂
	{
		 get { } //Length: 33
	}

	public AbsorptionWeaponComponent 丞丒丈七丅丏丂丙不
	{
		 get { } //Length: 57
	}

	public 丟且丗丞丝丕丘丆世 丟且丗丞丝丕丘丆世
	{
		 get { } //Length: 32
	}

	public WeaponContainer() { }

	public void ApplyFeedbackShotImpulse() { }

	private void Awake() { }

	public bool CheckRailgunAvailable(bool 丞丈世上丂丈上丈万) { }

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

	public 丟且丗丞丝丕丘丆世 get_TypeHole() { }

	public bool get_UnlockSuperPunchIfChargeShot() { }

	public bool get_UseShotgunV2() { }

	public bool get_UseSuperPunchLockAfterDashDuration() { }

	public string get_WeaponName() { }

	public WeaponUltimateAbility get_WeaponUltimate() { }

	public float get_ZoomDamageMultiplier() { }

	public float GetDamage(float 丟丞与丗丁万万丌丝 = 1, float 丘业丐丈丕丞三且丏 = 0, bool 丏丁丆丂东丏丞下丌 = false) { }

	public T GetModule() { }

	public bool HasFullCharge(丟业丂不丗丁丁一丟 丛丒万丌丝不丟丅上) { }

	public bool HasIncompleteCharge(丟业丂不丗丁丁一丟 丛丒万丌丝不丟丅上) { }

	public bool HasModule() { }

	public bool IsSimpleFlameThrower() { }

	public string NameNoClone() { }

	public bool TryGetModule(out T 世丂丛丂世上丂丂丂) { }

	private static bool 一丗且丟丗且丁丌丕(丟业丂不丗丁丁一丟[] 丄七丆与万丛丐丅万, 丟业丂不丗丁丁一丟 丛丒万丌丝不丟丅上) { }

	internal WeaponSounds 丅上丝且东丆上上万() { }

	private ItemRecord 丅丛一业丆丆丄一丅() { }

	private WeaponSounds 丈丞七上东丏丅业与() { }

	internal 丞上三专七丐丛不丛 下东丅丆三丘丟丗丟(Player_move_c 丛上上丕万丐三丘且, Vector3 丛丒丈丑丌且且丄业, Vector3 丐万三东丄丞丑丅专, float 业业三七丆下丟丂丄) { }

	internal int 丏七丐且丞丕丂丝三() { }

	internal StunResistWeaponComponent 专不下丛上且丞上专() { }

	internal void 世丆东万丝丁丐下丅(丁不上丒丝丏东丈丅 丙丞与丐丟丐三不三, 丙丝上专业专下丛丁 丒丟丘丐丛丈一下丝) { }

	internal PoisonShotEffectWeaponComponent 丘丕丆丅丁丝丑丏万() { }

}
