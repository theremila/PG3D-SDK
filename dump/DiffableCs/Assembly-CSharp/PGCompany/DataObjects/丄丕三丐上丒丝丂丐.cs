namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::BattleRoyal (149), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丄丕三丐上丒丝丂丐
{
	public enum 丅丂丈丟丙丛世丄丟 : int
	{
		Default = 0,
		Courier = 1,
		Average = 2,
		Trickster = 3,
	}

	public enum 丅丙不一与丐丗丈丕 : byte
	{
		Weapon = 0,
		Medkit = 1,
		ArmorPlate = 2,
		Ammo = 3,
		Gadget = 4,
	}

	public enum 丅丛丗且丙一丆丐丒 : byte
	{
		Rare = 0,
		Epic = 1,
		Legendary = 2,
		Mythic = 3,
	}

	public class 上丄一不丗东丙丟专
	{
		[JsonProperty("id")]
		internal int ID; //Field offset: 0x10
		[JsonProperty("lcl")]
		internal 丞丘丑与专下业东三[] ChestsContentLoadout; //Field offset: 0x18
		[JsonProperty("rw")]
		internal 丝丛三七专与丈丕丗[] RarityWeight; //Field offset: 0x20

		public 上丄一不丗东丙丟专() { }

	}

	public class 上下丞与且且丑丗一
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
		internal List<专丏东丗丝丌丑不且> ZoneBotSpawnTime; //Field offset: 0x30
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

		public 上下丞与且且丑丗一() { }

	}

	public class 专丏东丗丝丌丑不且
	{
		[JsonProperty("i")]
		internal int zoneIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal int zoneTime; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 专丏东丗丝丌丑不且() { }

		internal 专丏东丗丝丌丑不且(int 丏丛七专三丕丆世一, int 与丒丘一丌不万万丘) { }

	}

	public class 东丁丕东三丞丁丏专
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

		public 东丁丕东三丞丁丏专() { }

	}

	public class 丝丛三七专与丈丕丗
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("r")]
		internal readonly int rarity; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 丝丛三七专与丈丕丗() { }

		internal 丝丛三七专与丈丕丗(int 丐丗丑一丘丈丐三丛, int 丟不世丕丗七丟丘丕) { }

	}

	public class 丞丘丑与专下业东三
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("lc")]
		internal readonly Int32[] contents; //Field offset: 0x18

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 丞丘丑与专下业东三() { }

		internal 丞丘丑与专下业东三(int 丐丗丑一丘丈丐三丛, Int32[] 一丘丛与不一丗上丅) { }

	}

	[JsonIgnore]
	internal static readonly Dictionary<String, 丆丝世一丈丐万丏丗> 丐丙丘丁丈丙世丗东; //Field offset: 0x0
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
	internal Dictionary<Int32, 上丄一不丗东丙丟专> ChestsContentLoadout; //Field offset: 0x30
	[JsonProperty("wr")]
	internal Dictionary<Int32, String[]> WeaponsRarity; //Field offset: 0x38
	[JsonProperty("gr")]
	internal Dictionary<Int32, Int32[]> GadgetsRarity; //Field offset: 0x40
	[JsonProperty("cbl")]
	internal List<东丁丕东三丞丁丏专> ConsumablesBalanceLoadout; //Field offset: 0x48
	[JsonProperty("b")]
	internal Dictionary<Int32, 上下丞与且且丑丗一> IntBotsLoadout; //Field offset: 0x50

	[JsonIgnore]
	internal Dictionary<丅丂丈丟丙丛世丄丟, 上下丞与且且丑丗一> 丄世万七丑丏东丗丅
	{
		internal get { } //Length: 423
	}

	private static 丄丕三丐上丒丝丂丐() { }

	public 丄丕三丐上丒丝丂丐() { }

	internal String[] 丈且丏不丆丕丘丟且(丅丛丗且丙一丆丐丒 丟不世丕丗七丟丘丕) { }

	internal String[] 丈且丏不丆丕丘丟且(int 丟不世丕丗七丟丘丕) { }

	internal 丝丛三七专与丈丕丗[] 丌世丛丗万上丈丏三(丆丝世一丈丐万丏丗 丅丄东且丈丗专业丗) { }

	internal 丝丛三七专与丈丕丗[] 丌世丛丗万上丈丏三(int 丅丄东且丈丗专业丗) { }

	internal Int32[] 与下丞不专丟丏丆东() { }

	internal Dictionary<丅丂丈丟丙丛世丄丟, 上下丞与且且丑丗一> 丘万丂且业丏七丛丐() { }

	internal 丞丘丑与专下业东三[] 丞丂不丁丕丐丈丆丐(丆丝世一丈丐万丏丗 丅丄东且丈丗专业丗) { }

}
