namespace PGCompany;

[丑丗丐丈下丂丑丕与(ConfigId::PluginPhoton (128), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丄丅丐东专丄上丞丗
{
	public sealed class 下丒下丅丑丄丂丂下
	{
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x10
		[JsonProperty("d")]
		internal int Duration; //Field offset: 0x14

		public 下丒下丅丑丄丂丂下() { }

	}

	public sealed class 专三七东世不丛丏丄
	{
		[JsonProperty("sm")]
		internal float SpeedModiff; //Field offset: 0x10
		[JsonProperty("ls")]
		internal float LengthShot; //Field offset: 0x14
		[JsonProperty("ss")]
		internal float SpeedShot; //Field offset: 0x18
		[JsonProperty("fr")]
		internal float FireRate; //Field offset: 0x1C
		[JsonProperty("ac")]
		internal int AmmoInClip; //Field offset: 0x20
		[JsonProperty("ma")]
		internal int MaxAmmo; //Field offset: 0x24
		[JsonProperty("im")]
		internal bool IsMeele; //Field offset: 0x28
		[JsonProperty("ism")]
		internal bool IsShootMeele; //Field offset: 0x29
		[JsonProperty("md")]
		internal float MaxDps; //Field offset: 0x2C

		public 专三七东世不丛丏丄() { }

	}

	[JsonProperty("bv")]
	internal int balanceVersion; //Field offset: 0x10
	[JsonProperty("w")]
	internal Dictionary<Int32, 专三七东世不丛丏丄> weapons; //Field offset: 0x18
	[JsonProperty("g")]
	internal Dictionary<String, 下丒下丅丑丄丂丂下> gadgets; //Field offset: 0x20
	[JsonProperty("mh")]
	internal float maxHealth; //Field offset: 0x28
	[JsonProperty("mhb")]
	internal float maxHealthBattleRoyale; //Field offset: 0x2C
	[JsonProperty("mhs")]
	internal float maxHealthSiege; //Field offset: 0x30
	[JsonProperty("ma")]
	internal float maxArmor; //Field offset: 0x34
	[JsonProperty("mab")]
	internal float maxArmorBattleRoyale; //Field offset: 0x38
	[JsonProperty("d")]
	internal float maxDPS; //Field offset: 0x3C
	[JsonProperty("db")]
	internal float maxDpsBR; //Field offset: 0x40
	[JsonProperty("hm")]
	internal float damageHeadshotMultiplier; //Field offset: 0x44
	[JsonProperty("mv")]
	internal int maxVersionPlugin; //Field offset: 0x48
	[JsonProperty("th")]
	internal int timeToHidePlugin; //Field offset: 0x4C
	[JsonProperty("tcl")]
	internal int minTimeToCloseRoom; //Field offset: 0x50
	[JsonProperty("tcm")]
	internal int maxTimeToCloseRoom; //Field offset: 0x54

	public 丄丅丐东专丄上丞丗() { }

}
