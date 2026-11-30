//Type is in global namespace

public class PetInfo
{
	internal enum 丁业三丅丕丆丁丑世 : int
	{
		Durability = 0,
		Attack = 1,
		Cooldown = 2,
	}

	internal enum 万丈丑丟万世上丘与 : int
	{
		Ground = 0,
		Flying = 1,
	}

	internal enum 丒丙与东丞丄一且专 : int
	{
		Healing = 0,
		Flamethrower = 1,
		Poison = 2,
	}

	private 丁丕三丟业丟七专不 _indexContainer; //Field offset: 0x10
	public string AlternativeId; //Field offset: 0x18
	public float AnimationAttackMoment; //Field offset: 0x20
	public float AttackDistance; //Field offset: 0x24
	public float AttackStopDistance; //Field offset: 0x28
	public 万丈丑丟万世上丘与 Behaviour; //Field offset: 0x2C
	public int criticalHitChance; //Field offset: 0x30
	public float criticalHitCoef; //Field offset: 0x34
	public int DamagePartsCount; //Field offset: 0x38
	public float disablerDuration; //Field offset: 0x3C
	public bool DoNotDropFromEgg; //Field offset: 0x40
	public List<不上丗丞七丟丛万丄> Effects; //Field offset: 0x48
	public float explosionDamageMultiplier; //Field offset: 0x50
	public float explosionDelay; //Field offset: 0x54
	public float explosionImpulse; //Field offset: 0x58
	public string explosionPrefabName; //Field offset: 0x60
	public float explosionRadius; //Field offset: 0x68
	public float HealDelaySecs; //Field offset: 0x6C
	public float HealPowerOwner; //Field offset: 0x70
	public float HealPowerSelf; //Field offset: 0x74
	public string Id; //Field offset: 0x78
	public string Lkey; //Field offset: 0x80
	private Vector3 m_positionInBanners; //Field offset: 0x88
	private Vector3 m_rotationInBanners; //Field offset: 0x94
	public float MaxToOwnerDistance; //Field offset: 0xA0
	public float MinToOwnerDistance; //Field offset: 0xA4
	public float OffenderDetectRange; //Field offset: 0xA8
	public List<丛上一丛世丅与业一> Parameters; //Field offset: 0xB0
	public bool petDisablerExplode; //Field offset: 0xB8
	public bool petExplode; //Field offset: 0xB9
	public int poisonCount; //Field offset: 0xBC
	public float poisonDamagePercent; //Field offset: 0xC0
	public bool poisonEnabled; //Field offset: 0xC4
	public float poisonTime; //Field offset: 0xC8
	[SerializeField]
	public 丒世丐丟丄且丝丙丛 poisonType; //Field offset: 0xCC
	[SerializeField]
	public ItemRarity Rarity; //Field offset: 0xD0
	public float TargetDetectRange; //Field offset: 0xD4
	public float ragdollImpulse; //Field offset: 0xD8
	public float VampiricDamageMultiplier; //Field offset: 0xDC
	public bool slowdownTargets; //Field offset: 0xE0
	public float slowdownCoef; //Field offset: 0xE4
	public float slowdownTime; //Field offset: 0xE8
	public float ToTargetTeleportDistance; //Field offset: 0xEC
	public bool UsePartialDamage; //Field offset: 0xF0
	public bool radiusDamage; //Field offset: 0xF1
	public float radiusDamageRadius; //Field offset: 0xF4
	public Vector3 PositionInBanners; //Field offset: 0xF8
	public Vector3 RotationInBanners; //Field offset: 0x104
	public bool damageBoostBuff; //Field offset: 0x110
	public float damageBoostRadius; //Field offset: 0x114
	public float damageBoostMultiplier; //Field offset: 0x118
	public float damageBoostBuffTime; //Field offset: 0x11C

	internal float Attack
	{
		internal get { } //Length: 294
	}

	internal float Cashback
	{
		internal get { } //Length: 85
	}

	public int CurrentLevel
	{
		 get { } //Length: 413
	}

	internal float HP
	{
		internal get { } //Length: 294
	}

	public int Index
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	internal float RespawnTime
	{
		internal get { } //Length: 77
	}

	internal float SpeedModif
	{
		internal get { } //Length: 77
	}

	public PetInfo() { }

	internal float get_Attack() { }

	internal float get_Cashback() { }

	public int get_CurrentLevel() { }

	internal float get_HP() { }

	public int get_Index() { }

	internal float get_RespawnTime() { }

	internal float get_SpeedModif() { }

	public void set_Index(int 丞丟丟上七丗不下丐) { }

	internal static string 万丒丒丆丘一七丐丞(string 丘且万东丕丏丑三丁) { }

	internal string 东丌业丆丝且丘丁不() { }

	internal static ValueTuple<Vector3, Vector3> 丝万丟一丑丝不丂一(PetInfo 业下七丕上上一业上, Vector3 丂丛丁丆丏丑东丛业) { }

}
