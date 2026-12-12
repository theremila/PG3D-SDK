namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::BattleRoyal (149), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 一丁丘丑丈七丕七丈
{
	public class 一东与专一三丝与丄
	{
		[JsonProperty("id")]
		internal int ID; //Field offset: 0x10
		[JsonProperty("lcl")]
		internal 丟丘七且丕丞丁丆丌[] ChestsContentLoadout; //Field offset: 0x18
		[JsonProperty("rw")]
		internal 丞丞丂且与与万且丐[] RarityWeight; //Field offset: 0x20

		public 一东与专一三丝与丄() { }

	}

	public class 丂不丛丑丞业丄丈丅
	{
		[JsonProperty("be")]
		internal bool BotIsEnable; //Field offset: 0x10
		[JsonProperty("mnn")]
		internal int MinBotsNumber; //Field offset: 0x14
		[JsonProperty("mxn")]
		internal int MaxBotsNumber; //Field offset: 0x18
		[JsonProperty("wd")]
		internal float WeaponDamage; //Field offset: 0x1C
		[JsonProperty("s")]
		internal float Speed; //Field offset: 0x20
		[JsonProperty("h")]
		internal int Health; //Field offset: 0x24
		[JsonProperty("a")]
		internal int Armor; //Field offset: 0x28
		[JsonProperty("zst")]
		internal List<下丛世世丘丑东丈丑> ZoneBotSpawnTime; //Field offset: 0x30
		[JsonProperty("pq")]
		internal int PlayerEquip; //Field offset: 0x38
		[JsonProperty("misr")]
		internal int MinSpawnRadius; //Field offset: 0x3C
		[JsonProperty("masr")]
		internal int MaxSpawnRadius; //Field offset: 0x40
		[JsonProperty("se")]
		internal int PlayerBotSpawnEquip; //Field offset: 0x44
		[JsonProperty("e")]
		internal List<String> Equip; //Field offset: 0x48
		[JsonProperty("gu")]
		internal int GadgetBotUsage; //Field offset: 0x50
		[JsonProperty("fs")]
		internal int FakeShot; //Field offset: 0x54
		[JsonProperty("pc")]
		internal int PlayerBotChaising; //Field offset: 0x58
		[JsonProperty("st")]
		internal int ChanceToChoosePlayer; //Field offset: 0x5C
		[JsonProperty("dim")]
		internal int DodgeInMelee; //Field offset: 0x60
		[JsonProperty("dir")]
		internal int DodgeInRange; //Field offset: 0x64
		[JsonProperty("jim")]
		internal int JumpInMelee; //Field offset: 0x68
		[JsonProperty("jod")]
		internal int JumpInRange; //Field offset: 0x6C
		[JsonProperty("mnfa")]
		internal int MinRandomValueForAim; //Field offset: 0x70
		[JsonProperty("mxfa")]
		internal int MaxRandomValueForAim; //Field offset: 0x74
		[JsonProperty("pbs")]
		internal int PauseBetweenShots; //Field offset: 0x78
		[JsonProperty("ctw")]
		internal int SwitchTarget; //Field offset: 0x7C
		[JsonProperty("cta")]
		internal int SwitchTargetWhenBeenAttacked; //Field offset: 0x80
		[JsonProperty("cwo")]
		internal int ChangeWeaponWhenOutOfAmmo; //Field offset: 0x84
		[JsonProperty("cwc")]
		internal int ChangeWeaponToMeleeInCloseRange; //Field offset: 0x88
		[JsonProperty("tr")]
		internal int MinTurnRate; //Field offset: 0x8C
		[JsonProperty("mxtr")]
		internal int MaxTurnRate; //Field offset: 0x90
		[JsonProperty("rws")]
		internal int RotateWhenStand; //Field offset: 0x94
		[JsonProperty("ard")]
		internal int AggroRadius; //Field offset: 0x98
		[JsonProperty("ct")]
		internal int ChaisingTime; //Field offset: 0x9C

		public 丂不丛丑丞业丄丈丅() { }

	}

	public class 下丛世世丘丑东丈丑
	{
		[JsonProperty("i")]
		internal int zoneIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal int zoneTime; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 下丛世世丘丑东丈丑() { }

		internal 下丛世世丘丑东丈丑(int 东三丑丗丟丟丑丘与, int 丏一丒上丛丝丏三丌) { }

	}

	public class 丑丂丟丄丏业丙一专
	{
		[JsonProperty("id")]
		internal string ID; //Field offset: 0x10
		[JsonProperty("ut")]
		internal int UsingTime; //Field offset: 0x18
		[JsonProperty("h")]
		internal Nullable<Int32> Heal; //Field offset: 0x1C
		[JsonProperty("a")]
		internal Nullable<Int32> Armor; //Field offset: 0x24
		[JsonProperty("q")]
		internal int Quantity; //Field offset: 0x2C
		[JsonProperty("mc")]
		internal int MaxCount; //Field offset: 0x30

		public 丑丂丟丄丏业丙一专() { }

	}

	public enum 丑世丟不七丗丈不丛 : byte
	{
		Rare = 0,
		Epic = 1,
		Legendary = 2,
		Mythic = 3,
	}

	public enum 丙业丆不世业一不丏 : int
	{
		Default = 0,
		Courier = 1,
		Average = 2,
		Trickster = 3,
	}

	public enum 业业三且不且丞丌丟 : byte
	{
		Weapon = 0,
		Medkit = 1,
		ArmorPlate = 2,
		Ammo = 3,
		Gadget = 4,
	}

	public class 丞丞丂且与与万且丐
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("r")]
		internal readonly int rarity; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 丞丞丂且与与万且丐() { }

		internal 丞丞丂且与与万且丐(int 丈丂万丑丄丂丂丝专, int 下丐丆且丆与丝丁上) { }

	}

	public class 丟丘七且丕丞丁丆丌
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("lc")]
		internal readonly Int32[] contents; //Field offset: 0x18

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 丟丘七且丕丞丁丆丌() { }

		internal 丟丘七且丕丞丁丆丌(int 丈丂万丑丄丂丂丝专, Int32[] 七世丝下丌业三丆且) { }

	}

	[JsonIgnore]
	internal static readonly Dictionary<String, 丙与丟下丏丈丈丕七> 丟丑且三丄丗丗与业; //Field offset: 0x0
	[JsonProperty("dcl")]
	internal int defaultChestLoadout; //Field offset: 0x10
	[JsonProperty("dwr")]
	internal int defaultWeaponRarity; //Field offset: 0x14
	[JsonProperty("dgr")]
	internal int defaultGadgetRarity; //Field offset: 0x18
	[JsonProperty("dnn")]
	internal string defaultConsumableId; //Field offset: 0x20
	[JsonProperty("dbl")]
	internal int defaultBotClass; //Field offset: 0x28
	[JsonProperty("ccl")]
	internal Dictionary<Int32, 一东与专一三丝与丄> ChestsContentLoadout; //Field offset: 0x30
	[JsonProperty("wr")]
	internal Dictionary<Int32, String[]> WeaponsRarity; //Field offset: 0x38
	[JsonProperty("gr")]
	internal Dictionary<Int32, Int32[]> GadgetsRarity; //Field offset: 0x40
	[JsonProperty("cbl")]
	internal List<丑丂丟丄丏业丙一专> ConsumablesBalanceLoadout; //Field offset: 0x48
	[JsonProperty("b")]
	internal Dictionary<Int32, 丂不丛丑丞业丄丈丅> IntBotsLoadout; //Field offset: 0x50

	[JsonIgnore]
	internal Dictionary<丙业丆不世业一不丏, 丂不丛丑丞业丄丈丅> 不不丂万丅丗丙丏丘
	{
		internal get { } //Length: 423
	}

	private static 一丁丘丑丈七丕七丈() { }

	public 一丁丘丑丈七丕七丈() { }

	internal Int32[] 下丘丐丈东丂且丌丂() { }

	internal 丟丘七且丕丞丁丆丌[] 丏丟七丌丂丆丝丟丂(丙与丟下丏丈丈丕七 上三三丝丘丅丈上丙) { }

	internal String[] 丒丟丑专丂丌丗下丅(丑世丟不七丗丈不丛 下丐丆且丆与丝丁上) { }

	internal String[] 丒丟丑专丂丌丗下丅(int 下丐丆且丆与丝丁上) { }

	internal 丞丞丂且与与万且丐[] 且丅丁丂丕七业丝丕(丙与丟下丏丈丈丕七 上三三丝丘丅丈上丙) { }

	internal 丞丞丂且与与万且丐[] 且丅丁丂丕七业丝丕(int 上三三丝丘丅丈上丙) { }

	internal Dictionary<丙业丆不世业一不丏, 丂不丛丑丞业丄丈丅> 丟且且丞丅丙丅丘丈() { }

}
