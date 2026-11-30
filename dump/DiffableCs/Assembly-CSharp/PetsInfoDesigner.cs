//Type is in global namespace

public class PetsInfoDesigner : MonoBehaviour
{
	[Header("Common settings")]
	public 万丈丑丟万世上丘与 Behaviour; //Field offset: 0x20
	public ItemRarity Rarity; //Field offset: 0x24
	public string Lkey; //Field offset: 0x28
	[Header("Shop settings")]
	public Vector3 positionInBanners; //Field offset: 0x30
	public Vector3 rotationInBanners; //Field offset: 0x3C
	public List<丛上一丛世丅与业一> parameters; //Field offset: 0x48
	public List<不上丗丞七丟丛万丄> effects; //Field offset: 0x50
	[Header("AI settings")]
	public float AttackDistance; //Field offset: 0x58
	public float AttackStopDistance; //Field offset: 0x5C
	public float MinToOwnerDistance; //Field offset: 0x60
	public float MaxToOwnerDistance; //Field offset: 0x64
	public float TargetDetectRange; //Field offset: 0x68
	public float OffenderDetectRange; //Field offset: 0x6C
	public float ToTargetTeleportDistance; //Field offset: 0x70
	[Header("Poison settings")]
	public bool poisonEnabled; //Field offset: 0x74
	public 丒世丐丟丄且丝丙丛 poisonType; //Field offset: 0x78
	public int poisonCount; //Field offset: 0x7C
	public float poisonTime; //Field offset: 0x80
	public float poisonDamagePercent; //Field offset: 0x84
	[Header("Critical hit settings")]
	public int criticalHitChance; //Field offset: 0x88
	public float criticalHitCoef; //Field offset: 0x8C
	[Header("Heal settings")]
	public float HealDelaySecs; //Field offset: 0x90
	public float HealPowerSelf; //Field offset: 0x94
	public float HealPowerOwner; //Field offset: 0x98
	[Header("Vampiric settings")]
	public float VampiricDamageMultiplier; //Field offset: 0x9C
	[Header("Pet explosion settings")]
	public bool petExplode; //Field offset: 0xA0
	public bool petDisablerExplode; //Field offset: 0xA1
	public float disablerDuration; //Field offset: 0xA4
	public float explosionRadius; //Field offset: 0xA8
	public float explosionImpulse; //Field offset: 0xAC
	public float explosionDamageMultiplier; //Field offset: 0xB0
	public string explosionPrefabName; //Field offset: 0xB8
	[Header("Common attack settings")]
	public bool UsePartialDamage; //Field offset: 0xC0
	public int DamagePartsCount; //Field offset: 0xC4
	public bool DoNotDropFromEgg; //Field offset: 0xC8
	public string AlternativeId; //Field offset: 0xD0
	public float AnimationAttackMoment; //Field offset: 0xD8
	public float ragdollImpulse; //Field offset: 0xDC
	[Header("Slowdown settings")]
	public bool slowdownTargets; //Field offset: 0xE0
	[Range(0.01, 10)]
	public float slowdownCoef; //Field offset: 0xE4
	public float slowdownTime; //Field offset: 0xE8
	[Header("Damage settings")]
	public bool radiusDamage; //Field offset: 0xEC
	public float radiusDamageRadius; //Field offset: 0xF0
	[Header("Damage boost buff settings")]
	public bool damageBoostBuff; //Field offset: 0xF4
	public float damageBoostRadius; //Field offset: 0xF8
	public float damageBoostMultiplier; //Field offset: 0xFC
	public float damageBoostBuffTime; //Field offset: 0x100

	public PetsInfoDesigner() { }

}
